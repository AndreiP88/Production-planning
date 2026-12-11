using data;
using Dapper;
using MySqlConnector;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace database
{
    public class ReportEquipShift
    {
        private readonly string _connectionString;

        public ReportEquipShift(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<EquipmentShiftCard> GetEquipmentShiftCardAsync(DateTime targetDate, ulong shiftId, ulong equipmentId)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                // 1. Вызываем процедуру с обновленными именами параметров
                var rows = await connection.QueryAsync<EquipmentShiftCardRow>(
                    "GetEquipmentShiftCard",
                    new
                    {
                        p_target_date = targetDate,
                        p_target_shift_id = shiftId,
                        p_target_equipment_id = equipmentId
                    },
                    commandType: CommandType.StoredProcedure
                );

                if (!rows.Any()) return null;

                var firstRow = rows.First();

                // Формируем заголовочную информацию карточки
                var card = new EquipmentShiftCard
                {
                    EquipmentName = firstRow.Equipment_name,
                    ShiftID = firstRow.Shift_id,
                    ShiftName = firstRow.Shift_name,
                    TimeStart = firstRow.Time_start,
                    TimeEnd = firstRow.Time_end,
                    EdpId = firstRow.Edp_id,
                    IsEquipmentCancelled = firstRow.Is_equipment_cancelled == 1,
                    StaffingRequirement = firstRow.Staffing_requirement,
                    IsWorkingByPlan = firstRow.Is_equipment_working_by_plan == 1,
                    ActiveStaffingMode = firstRow.Active_staffing_mode,
                    StaffingRequirementCode = firstRow.Staffing_requirement_code,
                    ActiveStaffCount = firstRow.Active_staff_count
                };

                // 2. Группируем списки сотрудников по категориям
                foreach (var r in rows)
                {
                    // Плановый персонал
                    if (r.Plan_employee_id.HasValue)
                    {
                        card.PlannedStaff.Add(new PlannedEmployeeInfo
                        {
                            EmployeeId = r.Plan_employee_id.Value,
                            EmployeeName = r.Plan_employee_name,
                            PlanStatus = r.Plan_status,
                            FinalFactStatus = r.Final_fact_status,
                            PlanOverrideId = r.Plan_override_id,
                            PlanStatusCode = r.Plan_status_code
                        });
                    }

                    // Черновики ручных назначений
                    if (r.Draft_override_id.HasValue)
                    {
                        card.DraftStaff.Add(new DraftEmployeeInfo
                        {
                            OverrideId = r.Draft_override_id.Value,
                            EmployeeName = r.Draft_employee_name
                        });
                    }

                    // Утвержденные ручные назначения
                    if (r.Approved_override_id.HasValue)
                    {
                        card.ApprovedStaff.Add(new AssignedEmployeeInfo
                        {
                            OverrideId = r.Approved_override_id.Value,
                            EmployeeName = r.Approved_employee_name,
                            FinalFactStatus = r.Final_fact_status
                        });
                    }
                }

                return card;
            }
        }
        // Действие: Создание оверрайда (Активация смены с 0 или Остановка с 1)
        public async Task SaveEquipmentOverrideAsync(DateTime date, ulong shiftId, ulong equipmentId, bool isCancelled)
        {
            const string sql = @"
                INSERT INTO equipment_daily_plan (plan_date, shift_id, equipment_id, is_cancelled)
                VALUES (@PlanDate, @ShiftId, @EquipmentId, @IsCancelled)
                ON DUPLICATE KEY UPDATE is_cancelled = @IsCancelled;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                await conn.ExecuteAsync(sql, new
                {
                    PlanDate = date.Date,
                    ShiftId = shiftId,
                    EquipmentId = equipmentId,
                    IsCancelled = isCancelled ? 1 : 0
                });
            }
        }

        // Действие: Полное удаление оверрайда (Возврат станка к стандартному базовому циклу шаблона)
        public async Task RemoveEquipmentOverrideAsync(DateTime date, ulong shiftId, ulong equipmentId)
        {
            const string sql = @"
                DELETE FROM equipment_daily_plan 
                WHERE plan_date = @PlanDate AND shift_id = @ShiftId AND equipment_id = @EquipmentId;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                await conn.ExecuteAsync(sql, new
                {
                    PlanDate = date.Date,
                    ShiftId = shiftId,
                    EquipmentId = equipmentId
                });
            }
        }
        /// <summary>
        /// Проверяет, работает ли станок в указанную дату и смену
        /// </summary>
        public async Task<EquipmentShiftStatusResult> ValidateEquipmentShiftAsync(
            ulong equipmentId, DateTime targetDate, ulong targetShiftId)
        {
            const string sql = @"
                SELECT 
                    -- 1. Проверка ввода/вывода из эксплуатации
                    CASE 
                        WHEN (e.commissioned_at IS NOT NULL AND @TargetDate < e.commissioned_at)
                          OR (e.decommissioned_at IS NOT NULL AND @TargetDate > e.decommissioned_at)
                        THEN 1 ELSE 0 
                    END AS IsOutOfService,

                    -- 2. Актуальный режим работы станка на дату
                    COALESCE(
                        (SELECT staffing_mode FROM equipment_staffing_history 
                         WHERE equipment_id = e.id AND valid_from <= @TargetDate 
                         ORDER BY valid_from DESC LIMIT 1),
                        e.staffing_mode
                    ) AS StaffingMode,

                    -- 3. Работает ли станок по штатному графику в эту смену
                    (SELECT COUNT(1) 
                     FROM schedule_templates st
                     JOIN schedule_cycles sc ON st.cycle_id = sc.id
                     JOIN schedule_cycle_items sci ON sci.cycle_id = sc.id
                     JOIN shift_definitions sd_plan ON sci.shift_id = sd_plan.id
                     JOIN shift_definitions sd_target ON sd_target.id = @TargetShiftId
                     WHERE st.id = COALESCE(
                         (SELECT template_id FROM equipment_schedule_history 
                          WHERE equipment_id = e.id AND valid_from <= @TargetDate 
                          ORDER BY valid_from DESC LIMIT 1),
                         e.template_id)
                       AND sd_plan.shift_number = sd_target.shift_number
                       AND sd_target.shift_number != 0
                       AND sci.day_number = (((DATEDIFF(@TargetDate, st.base_date) % sc.cycle_length) + sc.cycle_length) % sc.cycle_length + 1)
                    ) > 0 AS IsWorkingByPlan,

                    -- 4. Наличие оперативного плана / отмены в equipment_daily_plan
                    edp.id AS EdpId,
                    COALESCE(edp.is_cancelled, 0) AS IsCancelled

                FROM equipment e
                LEFT JOIN equipment_daily_plan edp ON edp.equipment_id = e.id 
                    AND edp.plan_date = @TargetDate 
                    AND edp.shift_id = @TargetShiftId
                WHERE e.id = @EquipmentId;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                return await conn.QueryFirstOrDefaultAsync<EquipmentShiftStatusResult>(sql, new
                {
                    EquipmentId = equipmentId,
                    TargetDate = targetDate.ToString("yyyy-MM-dd"),
                    TargetShiftId = targetShiftId
                });
            }
        }

        /// <summary>
        /// Активирует смену на станке (создаёт запись в equipment_daily_plan или снимает отмену)
        /// </summary>
        public async Task<bool> ActivateEquipmentShiftAsync(ulong equipmentId, DateTime targetDate, ulong targetShiftId, ulong? existingEdpId)
        {
            string sql = existingEdpId.HasValue
                ? "UPDATE equipment_daily_plan SET is_cancelled = 0 WHERE id = @EdpId;"
                : "INSERT INTO equipment_daily_plan (equipment_id, plan_date, shift_id, is_cancelled) VALUES (@EquipmentId, @TargetDate, @ShiftId, 0);";

            using (var conn = new MySqlConnection(_connectionString))
            {
                int rows = await conn.ExecuteAsync(sql, new
                {
                    EdpId = existingEdpId,
                    EquipmentId = equipmentId,
                    TargetDate = targetDate.ToString("yyyy-MM-dd"),
                    ShiftId = targetShiftId
                });
                return rows > 0;
            }
        }
    }
}
