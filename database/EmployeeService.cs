using Dapper;
using data;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace Production_planning
{
    public class EmployeeManagementService
    {
        private readonly string _connectionString;

        public EmployeeManagementService(string connectionString)
        {
            _connectionString = connectionString;
        }

        // =========================================================================
        // РАЗДЕЛ 1: ПОЛУЧЕНИЕ СПИСКОВ И КАРТОЧЕК С ОТСЕЧКОЙ НА ТЕКУЩУЮ ДАТУ
        // =========================================================================

        public async Task<List<ActiveEmployeeRow>> GetCurrentActiveEmployeesAsync()
        {
            const string sql = @"
                SELECT 
                    e.id AS Id,
                    CONCAT_WS(' ', e.last_name, e.first_name, e.patronymic) AS FullName,
                    e.full_name AS ShortName
                FROM employees e
                INNER JOIN employment_periods ep ON ep.employee_id = e.id
                WHERE ep.hire_date <= CURDATE() 
                  AND (ep.fire_date IS NULL OR ep.fire_date >= CURDATE())
                ORDER BY e.last_name ASC, e.first_name ASC;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                var res = await conn.QueryAsync<ActiveEmployeeRow>(sql);
                return res.ToList();
            }
        }

        public async Task<List<AvailableEmployeeRow>> GetAvailableEmployeesForShiftAsync(DateTime targetDate, ulong shiftId, ulong equipId)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("p_target_date", targetDate.Date);
                parameters.Add("p_target_shift_id", shiftId);
                parameters.Add("p_target_equipment_id", equipId);

                var res = await conn.QueryAsync<AvailableEmployeeRow>(
                    "GetAvailableEmployeesForShift",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                return res.ToList();
            }
        }



        /// <summary>
        /// Возвращает краткий список сотрудников со срезом данных на текущую дату
        /// </summary>
        /// 

        public async Task<List<EmployeeShortRow>> GetEmployeeShortListAsync()
        {
            string sql = @"
                SELECT 
                    e.id AS Id,
                    e.full_name AS FullName,
                    e.last_name AS LastName, 
                    e.first_name AS FirstName, 
                    e.patronymic AS Patronymic,
            
                    -- Возвращаем 1 (работает) или 0 (уволен)
                    CASE WHEN active_periods.employee_id IS NOT NULL THEN 1 ELSE 0 END AS IsActive,
            
                    p.id AS CurrentPositionID,
                    p.name AS CurrentPosition,
                    st.name AS CurrentSchedule,
                    eq.name AS CurrentEquipment,
                    wa.name AS CurrentWorkArea,
                    ec.contact_value AS PrimaryPhone,

                    -- Новое поле: текущее отсутствие (если есть на сегодня)
                    CASE 
                        WHEN active_abs.id IS NOT NULL THEN 
                            CONCAT(
                                abt.name, 
                                ' (с ', DATE_FORMAT(active_abs.start_date, '%d.%m.%Y'),
                                CASE 
                                    WHEN active_abs.end_date IS NOT NULL THEN CONCAT(' по ', DATE_FORMAT(active_abs.end_date, '%d.%m.%Y'), ')')
                                    ELSE ')'
                                END
                            )
                        ELSE NULL 
                    END AS CurrentAbsence,
                    abt.status_color AS AbsenceColor -- Опционально: можно подкрасить поле статуса цветом из справочника

                FROM employees e
        
                LEFT JOIN (
                    SELECT employee_id 
                    FROM employment_periods 
                    WHERE hire_date <= CURDATE() AND (fire_date IS NULL OR fire_date >= CURDATE())
                ) active_periods ON active_periods.employee_id = e.id

                -- Присоединяем активное на сегодня отсутствие (больничный, отпуск и т.д.)
                LEFT JOIN absences active_abs ON active_abs.id = (
                    SELECT id FROM absences 
                    WHERE employee_id = e.id 
                      AND start_date <= CURDATE() 
                      AND (end_date IS NULL OR end_date >= CURDATE())
                    ORDER BY start_date DESC, id DESC LIMIT 1
                )
                LEFT JOIN absence_types abt ON active_abs.type_id = abt.id
        
                LEFT JOIN employee_position_assignments epa ON epa.id = (
                    SELECT id FROM employee_position_assignments 
                    WHERE employee_id = e.id AND valid_from <= CURDATE() 
                    ORDER BY valid_from DESC, id DESC LIMIT 1
                )
                LEFT JOIN positions p ON epa.position_id = p.id
        
                LEFT JOIN employee_schedule_assignments esa ON esa.id = (
                    SELECT id FROM employee_schedule_assignments 
                    WHERE employee_id = e.id AND valid_from <= CURDATE() 
                    ORDER BY valid_from DESC, id DESC LIMIT 1
                )
                LEFT JOIN schedule_templates st ON esa.template_id = st.id
        
                LEFT JOIN employee_equipment_assignments eea ON eea.id = (
                    SELECT id FROM employee_equipment_assignments 
                    WHERE employee_id = e.id AND valid_from <= CURDATE() 
                    ORDER BY valid_from DESC, id DESC LIMIT 1
                )
                LEFT JOIN equipment eq ON eea.equipment_id = eq.id
                LEFT JOIN work_areas wa ON eq.work_area_id = wa.id
        
                LEFT JOIN employee_contacts ec ON ec.id = (
                    SELECT ec_inner.id FROM employee_contacts ec_inner
                    JOIN contact_types ct ON ec_inner.contact_type_id = ct.id
                    WHERE ec_inner.employee_id = e.id AND ct.code = 'phone'
                    LIMIT 1
                )
        
                ORDER BY IsActive DESC, e.full_name ASC;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                var res = await conn.QueryAsync<EmployeeShortRow>(sql);
                return res.ToList();
            }
        }


        /// <summary>
        /// Собирает максимально подробную карточку сотрудника на текущий момент
        /// </summary>
        public async Task<EmployeeFullCard> GetEmployeeFullCardAsync(ulong employeeId)
        {
            const string mainSql = @"
                SELECT 
                    e.id AS Id, e.last_name AS LastName, e.first_name AS FirstName, e.patronymic AS Patronymic, e.full_name AS FullName,
                    emp.id AS CurrentPeriodId, emp.hire_date AS HireDate, emp.fire_date AS FireDate,
                    epa.id AS CurrentPositionAssignmentId, epa.position_id AS PositionId, pos.name AS PositionName, pos.system_role AS SystemRole, epa.valid_from AS PositionValidFrom,
                    esa.id AS CurrentScheduleAssignmentId, esa.template_id AS ScheduleTemplateId, st.name AS ScheduleName, esa.valid_from AS ScheduleValidFrom,
                    eea.id AS CurrentEquipmentAssignmentId, eea.equipment_id AS EquipmentId, eq.name AS EquipmentName, eea.valid_from AS EquipmentValidFrom
                FROM employees e
                LEFT JOIN employment_periods emp ON emp.id = (
                    SELECT id FROM employment_periods WHERE employee_id = e.id ORDER BY hire_date DESC LIMIT 1
                )
                LEFT JOIN employee_position_assignments epa ON epa.id = (
                    SELECT id FROM employee_position_assignments WHERE employee_id = e.id AND valid_from <= CURDATE() ORDER BY valid_from DESC, id DESC LIMIT 1
                )
                LEFT JOIN positions pos ON epa.position_id = pos.id
                LEFT JOIN employee_schedule_assignments esa ON esa.id = (
                    SELECT id FROM employee_schedule_assignments WHERE employee_id = e.id AND valid_from <= CURDATE() ORDER BY valid_from DESC, id DESC LIMIT 1
                )
                LEFT JOIN schedule_templates st ON esa.template_id = st.id
                LEFT JOIN employee_equipment_assignments eea ON eea.id = (
                    SELECT id FROM employee_equipment_assignments WHERE employee_id = e.id AND valid_from <= CURDATE() ORDER BY valid_from DESC, id DESC LIMIT 1
                )
                LEFT JOIN equipment eq ON eea.equipment_id = eq.id
                WHERE e.id = @EmployeeId;";

            const string contactsSql = @"
                SELECT ec.id, ec.contact_type_id AS ContactTypeId, ct.code AS ContactTypeCode, ct.name AS ContactTypeName, ec.contact_value AS ContactValue
                FROM employee_contacts ec
                JOIN contact_types ct ON ec.contact_type_id = ct.id
                WHERE ec.employee_id = @EmployeeId;";

            using (var connection = new MySqlConnection(_connectionString))
            {
                var card = await connection.QueryFirstOrDefaultAsync<EmployeeFullCard>(mainSql, new { EmployeeId = employeeId });
                if (card != null)
                {
                    var contacts = await connection.QueryAsync<EmployeeContactDto>(contactsSql, new { EmployeeId = employeeId });
                    card.Contacts = contacts.ToList();
                }
                return card;
            }
        }

        public async Task<List<EmployeeCalendarDayModel>> GetEmployeeMonthCalendarFromDbAsync(ulong employeeId, DateTime monthDate)
        {
            const string sql = @"
                    WITH RECURSIVE MonthDays AS (
                        SELECT DATE_FORMAT(@TargetMonthDate, '%Y-%m-01') AS day_date
                        UNION ALL
                        SELECT day_date + INTERVAL 1 DAY
                        FROM MonthDays
                        WHERE day_date < LAST_DAY(@TargetMonthDate)
                    ),
                    -- 1. Чистый штатный график сотрудника
                    RawPlanShifts AS (
                        SELECT 
                            md.day_date,
                            sd.id AS shift_id,
                            sd.shift_number,
                            sd.name AS shift_name
                        FROM MonthDays md
                        JOIN employee_schedule_assignments esa ON esa.id = (
                            SELECT id FROM employee_schedule_assignments 
                            WHERE employee_id = @EmployeeId AND valid_from <= md.day_date 
                            ORDER BY valid_from DESC, id DESC LIMIT 1
                        )
                        JOIN schedule_templates st ON esa.template_id = st.id
                        JOIN schedule_cycles sc ON st.cycle_id = sc.id
                        JOIN schedule_cycle_items sci ON sci.cycle_id = sc.id 
                            AND sci.day_number = (((DATEDIFF(md.day_date, st.base_date) % sc.cycle_length) + sc.cycle_length) % sc.cycle_length + 1)
                        JOIN shift_definitions sd ON sci.shift_id = sd.id
                        WHERE sd.shift_number != 0
                    ),
                    -- 2. Плановые смены с учетом статуса перевода (если с этой смены перевели на другую — ставим ➔)
                    FormattedPlanShifts AS (
                        SELECT 
                            rps.day_date,
                            rps.shift_id,
                            rps.shift_number,
                            rps.shift_name AS raw_name,
                            CASE 
                                WHEN EXISTS (
                                    SELECT 1 FROM schedule_overrides o_tr 
                                    WHERE o_tr.employee_id = @EmployeeId AND o_tr.override_date = rps.day_date 
                                      AND o_tr.status = 2 AND o_tr.is_cancellation = 0
                                      AND o_tr.parent_plan_shift_id = rps.shift_id AND o_tr.shift_id != rps.shift_id
                                ) THEN CONCAT(rps.shift_name, ' ➔')
                                ELSE rps.shift_name
                            END AS display_name,
                            CASE 
                                WHEN EXISTS (
                                    SELECT 1 FROM schedule_overrides o_tr 
                                    WHERE o_tr.employee_id = @EmployeeId AND o_tr.override_date = rps.day_date 
                                      AND o_tr.status = 2 AND o_tr.is_cancellation = 0
                                      AND o_tr.parent_plan_shift_id = rps.shift_id AND o_tr.shift_id != rps.shift_id
                                ) THEN 1 ELSE 0
                            END AS is_transferred_away
                        FROM RawPlanShifts rps
                    ),
                    -- 3. Ручные действия для отображения со звездочкой *
                    ManualCells AS (
                        SELECT 
                            ovr.override_date AS day_date,
                            COALESCE(sd.shift_number, 99) AS sort_num,
                            CASE 
                                WHEN ovr.is_cancellation = 1 THEN 'отменена*'
                                ELSE CONCAT(sd.name, '*')
                            END AS cell_text,
                            CASE WHEN ovr.is_cancellation = 0 THEN 1 ELSE 0 END AS is_shift_changed
                        FROM schedule_overrides ovr
                        LEFT JOIN shift_definitions sd ON ovr.shift_id = sd.id
                        WHERE ovr.employee_id = @EmployeeId
                          AND ovr.override_date BETWEEN DATE_FORMAT(@TargetMonthDate, '%Y-%m-01') AND LAST_DAY(@TargetMonthDate)
                          AND ovr.status = 2
                          AND (
                              ovr.is_cancellation = 1
                              OR NOT EXISTS (SELECT 1 FROM RawPlanShifts r WHERE r.day_date = ovr.override_date AND r.shift_id = ovr.shift_id)
                              OR EXISTS (
                                  SELECT 1 FROM absences abs_chk 
                                  WHERE abs_chk.employee_id = @EmployeeId 
                                    AND ovr.override_date >= abs_chk.start_date 
                                    AND (abs_chk.end_date IS NULL OR ovr.override_date <= abs_chk.end_date)
                              )
                          )
                    )
                    SELECT 
                        md.day_date AS DayDate,
                        DAY(md.day_date) AS DayNumber,
            
                        (SELECT GROUP_CONCAT(fps.display_name ORDER BY fps.shift_number ASC SEPARATOR '\n')
                         FROM FormattedPlanShifts fps WHERE fps.day_date = md.day_date) AS PlanDisplayText,

                        (SELECT GROUP_CONCAT(DISTINCT mc.cell_text ORDER BY mc.sort_num ASC SEPARATOR '\n')
                         FROM ManualCells mc WHERE mc.day_date = md.day_date) AS ManualOverridesText,

                        CASE WHEN (
                            (SELECT COUNT(1) FROM FormattedPlanShifts fps WHERE fps.day_date = md.day_date AND fps.is_transferred_away = 0)
                            +
                            (SELECT COUNT(1) FROM ManualCells mc WHERE mc.day_date = md.day_date AND mc.is_shift_changed = 1)
                        ) > 1 THEN 1 ELSE 0 END AS IsDoubleShift,

                        COALESCE((SELECT MAX(mc.is_shift_changed) FROM ManualCells mc WHERE mc.day_date = md.day_date), 0) AS IsShiftChanged,

                        CASE WHEN EXISTS (
                            SELECT 1 FROM schedule_overrides o_c 
                            WHERE o_c.employee_id = @EmployeeId AND o_c.override_date = md.day_date AND o_c.status = 2 AND o_c.is_cancellation = 1
                        ) THEN 1 ELSE 0 END AS IsCancelled,

                        -- Подробные подсказки
                        (SELECT GROUP_CONCAT(
                            CASE 
                                WHEN o_inf.is_cancellation = 1 
                                    THEN CONCAT('Отмена смены', CASE WHEN o_inf.comment IS NOT NULL AND o_inf.comment != '' THEN CONCAT(' (', o_inf.comment, ')') ELSE '' END)
                                WHEN o_inf.parent_plan_shift_id IS NOT NULL AND o_inf.parent_plan_shift_id != o_inf.shift_id
                                    THEN CONCAT('Перевод в другую смену: ', eq_inf.name, ' (', sd_inf.name, ' вместо ', sd_parent.name, ')')
                    
                                -- Вызов во время отсутствия
                                WHEN EXISTS (
                                    SELECT 1 FROM absences abs_chk 
                                    WHERE abs_chk.employee_id = o_inf.employee_id 
                                      AND o_inf.override_date >= abs_chk.start_date 
                                      AND (abs_chk.end_date IS NULL OR o_inf.override_date <= abs_chk.end_date)
                                ) THEN CONCAT('Дополнительная смена: ', eq_inf.name, ' (', sd_inf.name, ')')

                                WHEN EXISTS (SELECT 1 FROM RawPlanShifts r WHERE r.day_date = o_inf.override_date AND r.shift_id = o_inf.shift_id)
                                    THEN CONCAT('Перевод на другое раб. место: ', eq_inf.name, ' (', sd_inf.name, ')')
                                ELSE CONCAT('Дополнительная смена: ', eq_inf.name, ' (', sd_inf.name, ')')
                            END SEPARATOR '\n')
                         FROM schedule_overrides o_inf
                         LEFT JOIN equipment eq_inf ON o_inf.equipment_id = eq_inf.id
                         LEFT JOIN shift_definitions sd_inf ON o_inf.shift_id = sd_inf.id
                         LEFT JOIN shift_definitions sd_parent ON o_inf.parent_plan_shift_id = sd_parent.id
                         WHERE o_inf.employee_id = @EmployeeId AND o_inf.override_date = md.day_date AND o_inf.status = 2
                        ) AS OverrideInfo,

                        abt.name AS AbsenceName,
                        abt.status_color AS AbsenceColor,
            
                        CASE WHEN EXISTS (
                            SELECT 1 FROM employment_periods ep 
                            WHERE ep.employee_id = @EmployeeId 
                              AND md.day_date >= ep.hire_date 
                              AND (ep.fire_date IS NULL OR md.day_date <= ep.fire_date)
                        ) THEN 1 ELSE 0 END AS IsEmployed

                    FROM MonthDays md
                    LEFT JOIN absences a ON a.id = (
                        SELECT id FROM absences 
                        WHERE employee_id = @EmployeeId 
                          AND md.day_date >= start_date 
                          AND (end_date IS NULL OR md.day_date <= end_date)
                        ORDER BY start_date DESC LIMIT 1
                    )
                    LEFT JOIN absence_types abt ON a.type_id = abt.id
                    ORDER BY md.day_date;";

            using (var connection = new MySqlConnection(_connectionString))
            {
                var result = await connection.QueryAsync<EmployeeCalendarDayModel>(sql, new
                {
                    EmployeeId = employeeId,
                    TargetMonthDate = monthDate.ToString("yyyy-MM-01")
                });

                return result.ToList();
            }
        }






        /*public async Task<List<EmployeeCalendarDayModel>> GetEmployeeMonthCalendarFromDbAsync(ulong employeeId, DateTime monthDate)
        {
            const string sql = @"
                WITH RECURSIVE MonthDays AS (
                    SELECT DATE_FORMAT(@TargetMonthDate, '%Y-%m-01') AS day_date
                    UNION ALL
                    SELECT day_date + INTERVAL 1 DAY
                    FROM MonthDays
                    WHERE day_date < LAST_DAY(@TargetMonthDate)
                ),
                -- 1. Штатные смены по графику (с учетом отмены и межсменных переводов)
                PlanShifts AS (
                    SELECT 
                        md.day_date,
                        sd.shift_number,
                        sd.name AS shift_name,
                        0 AS is_override,
                        NULL AS info
                    FROM MonthDays md
                    JOIN employee_schedule_assignments esa ON esa.id = (
                        SELECT id FROM employee_schedule_assignments 
                        WHERE employee_id = @EmployeeId AND valid_from <= md.day_date 
                        ORDER BY valid_from DESC, id DESC LIMIT 1
                    )
                    JOIN schedule_templates st ON esa.template_id = st.id
                    JOIN schedule_cycles sc ON st.cycle_id = sc.id
                    JOIN schedule_cycle_items sci ON sci.cycle_id = sc.id 
                        AND sci.day_number = (((DATEDIFF(md.day_date, st.base_date) % sc.cycle_length) + sc.cycle_length) % sc.cycle_length + 1)
                    JOIN shift_definitions sd ON sci.shift_id = sd.id
                    WHERE sd.shift_number != 0
                      -- Исключаем смену, если мастер её отменил
                      AND NOT EXISTS (
                          SELECT 1 FROM schedule_overrides o_can 
                          WHERE o_can.employee_id = @EmployeeId 
                            AND o_can.override_date = md.day_date 
                            AND o_can.shift_id = sd.id 
                            AND o_can.status = 2 
                            AND o_can.is_cancellation = 1
                      )
                      -- Исключаем смену, если сотрудника перевели с неё в другую смену
                      AND NOT EXISTS (
                          SELECT 1 FROM schedule_overrides o_tr 
                          WHERE o_tr.employee_id = @EmployeeId 
                            AND o_tr.override_date = md.day_date 
                            AND o_tr.parent_plan_shift_id = sd.id 
                            AND o_tr.status = 2 
                            AND o_tr.is_cancellation = 0
                      )
                ),
                -- 2. Все утвержденные ручные назначения на этот день (может быть несколько!)
                ManualShifts AS (
                    SELECT 
                        ovr.override_date AS day_date,
                        sd.shift_number,
                        CONCAT(sd.name, '*') AS shift_name,
                        1 AS is_override,
                        CONCAT('Назначен: ', eq.name, ' (', sd.name, ')') AS info
                    FROM schedule_overrides ovr
                    JOIN shift_definitions sd ON ovr.shift_id = sd.id
                    JOIN equipment eq ON ovr.equipment_id = eq.id
                    WHERE ovr.employee_id = @EmployeeId
                      AND ovr.override_date BETWEEN DATE_FORMAT(@TargetMonthDate, '%Y-%m-01') AND LAST_DAY(@TargetMonthDate)
                      AND ovr.status = 2
                      AND ovr.is_cancellation = 0
                ),
                -- 3. Объединяем плановые и ручные смены (убирая дубликаты, если ручное назначение было на ту же смену)
                AllWorkShifts AS (
                    SELECT day_date, shift_number, shift_name, is_override, info FROM ManualShifts
                    UNION ALL
                    SELECT ps.day_date, ps.shift_number, ps.shift_name, ps.is_override, ps.info 
                    FROM PlanShifts ps
                    WHERE NOT EXISTS (
                        SELECT 1 FROM ManualShifts ms 
                        WHERE ms.day_date = ps.day_date AND ms.shift_number = ps.shift_number
                    )
                )
                SELECT 
                    md.day_date AS DayDate,
                    DAY(md.day_date) AS DayNumber,
            
                    -- Собираем все смены дня в столбик, отсортированные по номеру (1 смена, затем 2 смена)
                    (SELECT GROUP_CONCAT(aws.shift_name ORDER BY aws.shift_number ASC SEPARATOR '\n')
                     FROM AllWorkShifts aws 
                     WHERE aws.day_date = md.day_date) AS ShiftsText,

                    -- Был ли в этот день хотя бы один оверрайд (назначение или отмена)
                    CASE WHEN EXISTS (
                        SELECT 1 FROM schedule_overrides o_any 
                        WHERE o_any.employee_id = @EmployeeId AND o_any.override_date = md.day_date AND o_any.status = 2
                    ) THEN 1 ELSE 0 END AS HasOverride,

                    -- Собираем все подсказки по ручным изменениям за день
                    (SELECT GROUP_CONCAT(
                        CASE 
                            WHEN o_inf.is_cancellation = 1 THEN CONCAT('Отмена смены: ', COALESCE(o_inf.comment, 'без причины'))
                            ELSE CONCAT('Назначен: ', eq_inf.name, ' (', sd_inf.name, ')')
                        END SEPARATOR '\n')
                     FROM schedule_overrides o_inf
                     LEFT JOIN equipment eq_inf ON o_inf.equipment_id = eq_inf.id
                     LEFT JOIN shift_definitions sd_inf ON o_inf.shift_id = sd_inf.id
                     WHERE o_inf.employee_id = @EmployeeId AND o_inf.override_date = md.day_date AND o_inf.status = 2
                    ) AS OverrideInfo,

                    abt.name AS AbsenceName,
                    abt.status_color AS AbsenceColor,
            
                    CASE WHEN EXISTS (
                        SELECT 1 FROM employment_periods ep 
                        WHERE ep.employee_id = @EmployeeId 
                          AND md.day_date >= ep.hire_date 
                          AND (ep.fire_date IS NULL OR md.day_date <= ep.fire_date)
                    ) THEN 1 ELSE 0 END AS IsEmployed

                FROM MonthDays md
                LEFT JOIN absences a ON a.id = (
                    SELECT id FROM absences 
                    WHERE employee_id = @EmployeeId 
                      AND md.day_date >= start_date 
                      AND (end_date IS NULL OR md.day_date <= end_date)
                    ORDER BY start_date DESC LIMIT 1
                )
                LEFT JOIN absence_types abt ON a.type_id = abt.id
                ORDER BY md.day_date;";

            using (var connection = new MySqlConnection(_connectionString))
            {
                var result = await connection.QueryAsync<EmployeeCalendarDayModel>(sql, new
                {
                    EmployeeId = employeeId,
                    TargetMonthDate = monthDate.ToString("yyyy-MM-01")
                });

                return result.ToList();
            }
        }*/
        public async Task<List<EmployeeOverrideItemModel>> GetEmployeeMonthOverridesAsync(ulong employeeId, DateTime monthDate)
        {
            const string sql = @"
                    SELECT 
                        ovr.id AS Id,
                        ovr.override_date AS OverrideDate,
                        sd.name AS ShiftName,
                        COALESCE(eq.name, '—') AS EquipmentName,
                        ovr.status AS Status,
                        ovr.is_cancellation AS IsCancellation,
            
                        -- Определяем точный тип корректировки
                        CASE 
                            WHEN ovr.is_cancellation = 1 THEN 'Отмена смены'
                            WHEN ovr.parent_plan_shift_id IS NOT NULL AND ovr.parent_plan_shift_id != ovr.shift_id 
                                THEN CONCAT('Перевод (с ', COALESCE(sd_parent.name, '?'), ')')
                
                            -- Если в этот день у сотрудника больничный/отпуск — это всегда Дополнительная смена
                            WHEN EXISTS (
                                SELECT 1 FROM absences abs_chk 
                                WHERE abs_chk.employee_id = ovr.employee_id 
                                  AND ovr.override_date >= abs_chk.start_date 
                                  AND (abs_chk.end_date IS NULL OR ovr.override_date <= abs_chk.end_date)
                            ) THEN 'Дополнительная смена'

                            -- ИСПРАВЛЕНО: Проверяем строго по АКТУАЛЬНОМУ на дату оверрайда графику сотрудника
                            WHEN EXISTS (
                                SELECT 1 
                                FROM employee_schedule_assignments esa
                                JOIN schedule_templates st ON esa.template_id = st.id
                                JOIN schedule_cycles sc ON st.cycle_id = sc.id
                                JOIN schedule_cycle_items sci ON sci.cycle_id = sc.id 
                                    AND sci.day_number = (((DATEDIFF(ovr.override_date, st.base_date) % sc.cycle_length) + sc.cycle_length) % sc.cycle_length + 1)
                                WHERE esa.id = (
                                    SELECT id FROM employee_schedule_assignments 
                                    WHERE employee_id = ovr.employee_id AND valid_from <= ovr.override_date 
                                    ORDER BY valid_from DESC, id DESC LIMIT 1
                                )
                                AND sci.shift_id = ovr.shift_id
                            ) THEN 'Перевод на др. раб. место'
                
                            ELSE 'Дополнительная смена'
                        END AS ActionTypeDisplay,

                        ovr.comment AS Comment
                    FROM schedule_overrides ovr
                    JOIN shift_definitions sd ON ovr.shift_id = sd.id
                    LEFT JOIN shift_definitions sd_parent ON ovr.parent_plan_shift_id = sd_parent.id
                    LEFT JOIN equipment eq ON ovr.equipment_id = eq.id
                    WHERE ovr.employee_id = @EmployeeId
                      AND ovr.override_date BETWEEN DATE_FORMAT(@TargetMonthDate, '%Y-%m-01') AND LAST_DAY(@TargetMonthDate)
                    ORDER BY ovr.override_date ASC, sd.shift_number ASC;";

            using (var connection = new MySqlConnection(_connectionString))
            {
                var result = await connection.QueryAsync<EmployeeOverrideItemModel>(sql, new
                {
                    EmployeeId = employeeId,
                    TargetMonthDate = monthDate.ToString("yyyy-MM-01")
                });
                return result.ToList();
            }
        }
        public class EmployeeShiftValidationResult
        {
            public string AbsenceName { get; set; }
            public ulong? ActiveShiftId { get; set; }
            public string ActiveShiftName { get; set; }
            public ulong? ActiveEquipId { get; set; }
            public string ActiveEquipName { get; set; }
            public string AdjacentShiftsInfo { get; set; }
        }

        public async Task<EmployeeShiftValidationResult> ValidateEmployeeAssignmentAsync(
            ulong employeeId, DateTime targetDate, ulong targetShiftId)
        {
            const string sql = @"
                    WITH TargetShift AS (
                        SELECT id, shift_number, name FROM shift_definitions WHERE id = @TargetShiftId
                    ),
                    NearbyWork AS (
                        SELECT 
                            d.check_date,
                            sd.id AS shift_id,
                            sd.shift_number,
                            sd.name AS shift_name,
                            eq.id AS equip_id,
                            eq.name AS equip_name
                        FROM (
                            SELECT DATE_SUB(@TargetDate, INTERVAL 1 DAY) AS check_date
                            UNION ALL SELECT @TargetDate
                            UNION ALL SELECT DATE_ADD(@TargetDate, INTERVAL 1 DAY)
                        ) d
                        LEFT JOIN employee_schedule_assignments esa ON esa.id = (
                            SELECT id FROM employee_schedule_assignments 
                            WHERE employee_id = @EmployeeId AND valid_from <= d.check_date 
                            ORDER BY valid_from DESC, id DESC LIMIT 1
                        )
                        LEFT JOIN schedule_templates st ON esa.template_id = st.id
                        LEFT JOIN schedule_cycles sc ON st.cycle_id = sc.id
                        LEFT JOIN schedule_cycle_items sci ON sci.cycle_id = sc.id 
                            AND sci.day_number = (((DATEDIFF(d.check_date, st.base_date) % sc.cycle_length) + sc.cycle_length) % sc.cycle_length + 1)
                        LEFT JOIN employee_equipment_assignments eea ON eea.id = (
                            SELECT id FROM employee_equipment_assignments 
                            WHERE employee_id = @EmployeeId AND valid_from <= d.check_date 
                            ORDER BY valid_from DESC, id DESC LIMIT 1
                        )
                        LEFT JOIN schedule_overrides ovr ON ovr.employee_id = @EmployeeId 
                            AND ovr.override_date = d.check_date AND ovr.status = 2 AND ovr.is_cancellation = 0
                        JOIN shift_definitions sd ON sd.id = COALESCE(ovr.shift_id, sci.shift_id)
                        LEFT JOIN equipment eq ON eq.id = COALESCE(ovr.equipment_id, eea.equipment_id)
                        WHERE sd.shift_number != 0
                          AND NOT EXISTS (
                              SELECT 1 FROM schedule_overrides o_can 
                              WHERE o_can.employee_id = @EmployeeId AND o_can.override_date = d.check_date 
                                AND o_can.shift_id = sd.id AND o_can.status = 2 AND o_can.is_cancellation = 1
                          )
                    )
                    SELECT 
                        (SELECT abt.name FROM absences a 
                         JOIN absence_types abt ON a.type_id = abt.id 
                         WHERE a.employee_id = @EmployeeId 
                           AND @TargetDate >= a.start_date AND (a.end_date IS NULL OR @TargetDate <= a.end_date) 
                         LIMIT 1) AS AbsenceName,

                        today_work.shift_id AS ActiveShiftId,
                        today_work.shift_name AS ActiveShiftName,
                        today_work.equip_id AS ActiveEquipId,
                        today_work.equip_name AS ActiveEquipName,

                        (SELECT GROUP_CONCAT(
                            CONCAT(DATE_FORMAT(nw.check_date, '%d.%m'), ' — ', nw.shift_name, ' (', COALESCE(nw.equip_name, 'без станка'), ')')
                            SEPARATOR '\n')
                         FROM NearbyWork nw
                         CROSS JOIN TargetShift ts
                         WHERE 
                            (ts.shift_number = 1 AND (
                                (nw.check_date = DATE_SUB(@TargetDate, INTERVAL 1 DAY) AND nw.shift_number = 2)
                                OR (nw.check_date = @TargetDate AND nw.shift_number = 2)
                            ))
                            OR
                            (ts.shift_number = 2 AND (
                                (nw.check_date = @TargetDate AND nw.shift_number = 1)
                                OR (nw.check_date = DATE_ADD(@TargetDate, INTERVAL 1 DAY) AND nw.shift_number = 1)
                            ))
                        ) AS AdjacentShiftsInfo

                    FROM (SELECT 1) dummy
                    LEFT JOIN NearbyWork today_work ON today_work.check_date = @TargetDate LIMIT 1;";

            using (var connection = new MySqlConnection(_connectionString))
            {
                return await connection.QueryFirstOrDefaultAsync<EmployeeShiftValidationResult>(sql, new
                {
                    EmployeeId = employeeId,
                    TargetDate = targetDate.ToString("yyyy-MM-dd"),
                    TargetShiftId = targetShiftId
                });
            }
        }



        /// <summary>
        /// Утверждает черновик (переводит статус в 2)
        /// </summary>
        public async Task<bool> ApproveOverrideAsync(ulong overrideId)
        {
            const string sql = "UPDATE schedule_overrides SET status = 2 WHERE id = @Id;";
            using (var connection = new MySqlConnection(_connectionString))
            {
                return await connection.ExecuteAsync(sql, new { Id = overrideId }) > 0;
            }
        }

        /// <summary>
        /// Отменяет (удаляет) утвержденное назначение или черновик
        /// </summary>
        public async Task<bool> DeleteOverrideAsync(ulong overrideId)
        {
            const string sql = "DELETE FROM schedule_overrides WHERE id = @Id;";
            using (var connection = new MySqlConnection(_connectionString))
            {
                return await connection.ExecuteAsync(sql, new { Id = overrideId }) > 0;
            }
        }




        /// <summary>
        /// Получает список всех работающих сотрудников из внешней базы MS SQL Server
        /// </summary>
        public async Task<List<ExternalEmployeeModel>> GetActiveExternalEmployeesAsync()
        {
            const string sql = @"
                SELECT 
                    ce.id_common_employee,
                    ce.employee_no,
                    ce.employee_firstname,
                    ce.employee_middlename,
                    ce.employee_lastname,
                    ces.employee_speciality_name
                FROM dbo.common_employee ce
                INNER JOIN dbo.common_employee_speciality ces 
                    ON ce.id_common_employee_speciality = ces.id_common_employee_speciality 
                WHERE ce.fire_date IS NULL
                ORDER BY ces.employee_speciality_name, ce.employee_lastname;";

            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                var result = await connection.QueryAsync<ExternalEmployeeModel>(sql);
                return result.ToList();
            }
        }

        public async Task CancelEmployeeShiftAsync(DateTime date, ulong shiftId, ulong employeeId, string comment)
        {
            // Запрос использует ON DUPLICATE KEY UPDATE, чтобы если оверрайд на этот день 
            // для этого сотрудника уже существовал (например, черновик), он перезаписался как утвержденная отмена
            const string sql = @"
                INSERT INTO schedule_overrides (override_date, shift_id, employee_id, is_cancellation, status, comment)
                VALUES (@Date, @ShiftId, @EmployeeId, 1, 2, @Comment)
                ON DUPLICATE KEY UPDATE is_cancellation = 1, status = 2, comment = @Comment;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                await conn.ExecuteAsync(sql, new
                {
                    Date = date.Date,
                    ShiftId = shiftId,
                    EmployeeId = employeeId,
                    Comment = comment
                });
            }
        }

        /// <summary>
        /// Точечно удаляет ручное кадровое изменение (оверрайд) из базы данных по его первичному ключу ID
        /// </summary>
        /// <param name="overrideId">Уникальный числовой индекс записи из schedule_overrides</param>
        /// <returns>True, если строка была успешно удалена; иначе False</returns>
        public async Task<bool> DeleteOverrideByIdAsync(ulong overrideId)
        {
            // Защита: если пришел 0 (значит, оверрайда нет, человек в графике), в базу не идем
            if (overrideId == 0) return false;

            const string sql = "DELETE FROM schedule_overrides WHERE id = @Id;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                // ExecuteAsync возвращает количество строк, которые затронул запрос
                int affectedRows = await conn.ExecuteAsync(sql, new { Id = overrideId });

                // Если affectedRows > 0, значит, запись реально существовала и удалилась
                return affectedRows > 0;
            }
        }
        public async Task<bool> SaveEmployeeTransferAsync(
            ulong employeeId,
            ulong targetEquipmentId,
            ulong targetShiftId,
            DateTime transferDate,
            string comment,
            bool isCrossShiftTransfer = false, // 🌟 Флаг: перевод в ДРУГУЮ смену
            int? parentPlanShiftId = null)      // 🌟 ID исходной плановой смены
        {
            // Строим чистый SQL-запрос для вставки записи перевода (оверрайда)
            const string sql = @"
                INSERT INTO schedule_overrides (
                    employee_id, 
                    equipment_id, 
                    shift_id, 
                    override_date, 
                    status, 
                    is_cancellation, 
                    comment,
                    parent_plan_shift_id -- Новое поле связи смен
                ) VALUES (
                    @EmployeeId, 
                    @EquipmentId, 
                    @ShiftId, 
                    @TransferDate, 
                    2, -- Статус: 2 (Утверждено сразу)
                    0, -- Отмена: 0 (Это назначение, а не удаление смены)
                    @Comment,
                    @ParentPlanShiftId
                );";

            try
            {
                using (var conn = new MySqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    // Логика определения parent_plan_shift_id перед отправкой в базу:
                    int? dbParentShiftId = null;

                    if (isCrossShiftTransfer && parentPlanShiftId.HasValue)
                    {
                        // Сценарий 1: Межсменный перевод (например, с 1-й на 2-ю)
                        dbParentShiftId = parentPlanShiftId.Value;
                    }
                    else if (!isCrossShiftTransfer)
                    {
                        // Сценарий 2: Перевод внутри одной и той же смены (как было раньше)
                        // Чтобы старый станок автоматически погас, исходная смена совпадает с целевой
                        dbParentShiftId = (int?)targetShiftId;
                    }
                    // Сценарий 3: Если это просто СВЕРХУРОЧНЫЙ ВЫХОД (доп. смена), 
                    // то dbParentShiftId останется NULL (базовый план не пострадает)

                    var parameters = new
                    {
                        EmployeeId = employeeId,
                        EquipmentId = targetEquipmentId,
                        ShiftId = targetShiftId,
                        TransferDate = transferDate.Date,
                        Comment = string.IsNullOrWhiteSpace(comment) ? (object)DBNull.Value : comment,
                        ParentPlanShiftId = dbParentShiftId.HasValue ? (object)dbParentShiftId.Value : DBNull.Value
                    };

                    int rowsAffected = await conn.ExecuteAsync(sql, parameters);
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: SaveEmployeeTransferAsync -> " + ex.Message);
                return false;
            }
        }

        // =========================================================================
        // РАЗДЕЛ 2: ДОБАВЛЕНИЕ, РЕДАКТИРОВАНИЕ, ПЕРИОДЫ НАЙМА/УВОЛЬНЕНИЯ
        // =========================================================================

        // 3. ДОБАВЛЕНИЕ НОВОГО СОТРУДНИКА С КОНТАКТАМИ
        public async Task<ulong> CreateEmployeeAsync(EmployeeFullCard card)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var trans = await conn.BeginTransactionAsync())
                {
                    try
                    {
                        var names = (card.FullName ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        string ln = names.Length > 0 ? names[0] : "";
                        string fn = names.Length > 1 ? names[1] : "";
                        string pn = names.Length > 2 ? string.Join(" ", names.Skip(2)) : null;

                        string insEmp = "INSERT INTO employees (last_name, first_name, patronymic, full_name) VALUES (@LastName, @FirstName, @Patronymic, @FullName); SELECT LAST_INSERT_ID();";
                        ulong empId = await conn.ExecuteScalarAsync<ulong>(insEmp, new { LastName = ln, FirstName = fn, Patronymic = pn, FullName = card.FullName }, trans);

                        string insPeriod = "INSERT INTO employment_periods (employee_id, hire_date) VALUES (@EmployeeId, @HireDate);";
                        await conn.ExecuteAsync(insPeriod, new { EmployeeId = empId, HireDate = card.HireDate }, trans);

                        if (card.Contacts != null && card.Contacts.Count > 0)
                        {
                            string insContact = "INSERT INTO employee_contacts (employee_id, contact_type_id, contact_value) VALUES (@EmployeeId, @ContactTypeId, @ContactValue);";
                            foreach (var contact in card.Contacts)
                            {
                                if (!string.IsNullOrWhiteSpace(contact.ContactValue))
                                {
                                    await conn.ExecuteAsync(insContact, new { EmployeeId = empId, ContactTypeId = contact.ContactTypeId, ContactValue = contact.ContactValue }, trans);
                                }
                            }
                        }

                        await trans.CommitAsync();
                        return empId;
                    }
                    catch (Exception)
                    {
                        await trans.RollbackAsync();
                        throw;
                    }
                }
            }
        }

        // 4. РЕДАКТИРОВАНИЕ ПОЛНОЙ КАРТОЧКИ (ОСНОВНЫЕ ДАННЫЕ И КОНТАКТЫ)
        public async Task<bool> UpdateEmployeeBaseCardAsync(EmployeeFullCard card)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var trans = await conn.BeginTransactionAsync())
                {
                    try
                    {
                        var names = (card.FullName ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        string ln = names.Length > 0 ? names[0] : "";
                        string fn = names.Length > 1 ? names[1] : "";
                        string pn = names.Length > 2 ? string.Join(" ", names.Skip(2)) : null;

                        string sqlUpd = "UPDATE employees SET last_name = @LastName, first_name = @FirstName, patronymic = @Patronymic, full_name = @FullName WHERE id = @Id;";
                        await conn.ExecuteAsync(sqlUpd, new { Id = card.Id, LastName = ln, FirstName = fn, Patronymic = pn, FullName = card.FullName }, trans);

                        string sqlDel = "DELETE FROM employee_contacts WHERE employee_id = @EmployeeId;";
                        await conn.ExecuteAsync(sqlDel, new { EmployeeId = card.Id }, trans);

                        if (card.Contacts != null)
                        {
                            string insContact = "INSERT INTO employee_contacts (employee_id, contact_type_id, contact_value) VALUES (@EmployeeId, @ContactTypeId, @ContactValue);";
                            foreach (var contact in card.Contacts)
                            {
                                if (!string.IsNullOrWhiteSpace(contact.ContactValue))
                                {
                                    await conn.ExecuteAsync(insContact, new { EmployeeId = card.Id, ContactTypeId = contact.ContactTypeId, ContactValue = contact.ContactValue }, trans);
                                }
                            }
                        }

                        await trans.CommitAsync();
                        return true;
                    }
                    catch (Exception)
                    {
                        await trans.RollbackAsync();
                        throw;
                    }
                }
            }
        }

        // 5. УВОЛЬНЕНИЕ СОТРУДНИКА
        public async Task<bool> FireEmployeeAsync(ulong employeeId, DateTime fireDate)
        {
            string sql = "UPDATE employment_periods SET fire_date = @FireDate WHERE employee_id = @EmployeeId AND fire_date IS NULL ORDER BY hire_date DESC LIMIT 1;";
            using (var conn = new MySqlConnection(_connectionString))
            {
                int rows = await conn.ExecuteAsync(sql, new { EmployeeId = employeeId, FireDate = fireDate });
                return rows > 0;
            }
        }

        // 6. ПОВТОРНЫЙ НАЙМ СОТРУДНИКА
        public async Task<bool> RehireEmployeeAsync(ulong employeeId, DateTime hireDate)
        {
            string sql = "INSERT INTO employment_periods (employee_id, hire_date) VALUES (@EmployeeId, @HireDate);";
            using (var conn = new MySqlConnection(_connectionString))
            {
                int rows = await conn.ExecuteAsync(sql, new { EmployeeId = employeeId, HireDate = hireDate });
                return rows > 0;
            }
        }

        /*// 7. НАЗНАЧЕНИЕ НА НОВУЮ ДОЛЖНОСТЬ (БУФЕРНЫЙ КЛАСС В ИСТОРИЮ)
        public async Task<bool> ExecuteAssignPositionAsync(AssignPositionCommand cmd)
        {
            string sql = "INSERT INTO employee_position_assignments (employee_id, position_id, valid_from) " +
                "VALUES (@EmployeeId, @PositionId, @ValidFrom) ON DUPLICATE KEY UPDATE position_id = VALUES(position_id);";
            using (var conn = new MySqlConnection(_connectionString))
            {
                int rows = await conn.ExecuteAsync(sql, cmd);
                return rows > 0;
            }
        }

        // 8. НАЗНАЧЕНИЕ НОВОГО ГРАФИКА (БУФЕРНЫЙ КЛАСС В ИСТОРИЮ)
        public async Task<bool> ExecuteAssignScheduleAsync(AssignScheduleCommand cmd)
        {
            string sql = "INSERT INTO employee_schedule_assignments (employee_id, template_id, valid_from) " +
                "VALUES (@EmployeeId, @TemplateId, @ValidFrom) ON DUPLICATE KEY UPDATE template_id = VALUES(template_id);";
            using (var conn = new MySqlConnection(_connectionString))
            {
                int rows = await conn.ExecuteAsync(sql, cmd);
                return rows > 0;
            }
        }

        // 9. ЗАКРЕПЛЕНИЕ ЗА НОВЫМ ОБОРУДОВАНИЕМ (БУФЕРНЫЙ КЛАСС В ИСТОРИЮ)
        public async Task<bool> ExecuteAssignEquipmentAsync(AssignEquipmentCommand cmd)
        {
            string sql = "INSERT INTO employee_equipment_assignments (employee_id, equipment_id, valid_from) " +
                "VALUES (@EmployeeId, @EquipmentId, @ValidFrom) ON DUPLICATE KEY UPDATE equipment_id = VALUES(equipment_id);";
            using (var conn = new MySqlConnection(_connectionString))
            {
                int rows = await conn.ExecuteAsync(sql, cmd);
                return rows > 0;
            }
        }*/

        // 10. ВРЕМЯ С ПОСЛЕДНЕГО НАЗНАЧЕНИЯ НА СТАНОК (ДЛЯ ПРЕДУПРЕЖДЕНИЙ)
        public async Task<int?> GetDaysSinceLastEquipmentAssignmentAsync(ulong employeeId)
        {
            string sql = "SELECT DATEDIFF(CURDATE(), MAX(valid_from)) FROM employee_equipment_assignments WHERE employee_id = @EmployeeId;";
            using (var conn = new MySqlConnection(_connectionString))
            {
                return await conn.QueryFirstOrDefaultAsync<int?>(sql, new { EmployeeId = employeeId });
            }
        }

        /// <summary>
        /// ЗАПРОС ВОЗРАСТА ЗАПИСЕЙ: Считает возраст записей в днях от даты их valid_from
        /// </summary>
        public async Task<(int PositionAge, int EquipmentAge, int ScheduleAge)> GetCurrentAssignmentsAgeAsync(ulong employeeId)
        {
            const string qPosition = "SELECT DATEDIFF(CURDATE(), MAX(valid_from)) FROM employee_position_assignments WHERE employee_id = @EmployeeId;";
            const string qEquipment = "SELECT DATEDIFF(CURDATE(), MAX(valid_from)) FROM employee_equipment_assignments WHERE employee_id = @EmployeeId;";
            const string qSchedule = "SELECT DATEDIFF(CURDATE(), MAX(valid_from)) FROM employee_schedule_assignments WHERE employee_id = @EmployeeId;";

            using (var connection = new MySqlConnection(_connectionString))
            {
                int positionRow = (int)await connection.QueryFirstOrDefaultAsync<int?>(qPosition, new { EmployeeId = employeeId });
                int equipmentRow = (int)await connection.QueryFirstOrDefaultAsync<int?>(qEquipment, new { EmployeeId = employeeId });
                int scheduleRow = (int)await connection.QueryFirstOrDefaultAsync<int?>(qSchedule, new { EmployeeId = employeeId });

                return (positionRow, equipmentRow, scheduleRow);
            }
        }

        /// <summary>
        /// Возвращает ленту кадровых изменений, учитывая сброс назначений при повторном найме
        /// </summary>
        public async Task<List<EmployeeCareerEventRow>> GetEmployeeCareerTimelineAsync(ulong employeeId)
        {
            string sql =
                "SELECT hire_date AS EventDate, 'Прием' AS EventType, 'Принят в штат организации' AS Details " +
                "FROM employment_periods WHERE employee_id = @EmployeeId " +
                "UNION ALL " +
                "SELECT fire_date AS EventDate, 'Увольнение' AS EventType, 'Трудовой договор расторгнут' AS Details " +
                "FROM employment_periods WHERE employee_id = @EmployeeId AND fire_date IS NOT NULL " +
                "UNION ALL " +
                "SELECT epa.valid_from AS EventDate, " +
                "CASE WHEN epa.valid_from = (" +
                "  SELECT MIN(epa_inner.valid_from) " +
                "  FROM employee_position_assignments epa_inner " +
                "  JOIN employment_periods emp_inner ON epa_inner.employee_id = emp_inner.employee_id " +
                "    AND epa_inner.valid_from >= emp_inner.hire_date " +
                "    AND (emp_inner.fire_date IS NULL OR epa_inner.valid_from <= emp_inner.fire_date) " +
                "  WHERE epa_inner.employee_id = epa.employee_id AND emp_inner.id = emp.id" +
                ") THEN 'Назначение' ELSE 'Смена должности' END AS EventType, " +
                "p.name AS Details " +
                "FROM employee_position_assignments epa " +
                "JOIN positions p ON epa.position_id = p.id " +
                "JOIN employment_periods emp ON epa.employee_id = emp.employee_id " +
                "  AND epa.valid_from >= emp.hire_date " +
                "  AND (emp.fire_date IS NULL OR epa.valid_from <= emp.fire_date) " +
                "WHERE epa.employee_id = @EmployeeId " +
                "ORDER BY EventDate DESC, FIELD(EventType, 'Увольнение', 'Смена должности', 'Назначение', 'Прием') ASC;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                var res = await conn.QueryAsync<EmployeeCareerEventRow>(sql, new { EmployeeId = employeeId });
                return res.ToList();
            }
        }


        /// <summary>
        /// Возвращает полную историю всех периодов работы сотрудника (приемы/увольнения)
        /// </summary>
        public async Task<List<EmployeeEmploymentHistoryRow>> GetEmployeeEmploymentHistoryAsync(ulong employeeId)
        {
            string sql = "SELECT id AS Id, hire_date AS HireDate, fire_date AS FireDate " +
                         "FROM employment_periods " +
                         "WHERE employee_id = @EmployeeId " +
                         "ORDER BY hire_date DESC, id DESC;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                var res = await conn.QueryAsync<EmployeeEmploymentHistoryRow>(sql, new { EmployeeId = employeeId });
                return res.ToList();
            }
        }

        // 11. ЗАПРОС ПОЛНОЙ ИСТОРИИ НАЗНАЧЕНИЙ ДОЛЖНОСТЕЙ
        public async Task<List<EmployeePositionHistoryRow>> GetEmployeePositionHistoryAsync(ulong employeeId)
        {
            string sql = "SELECT epa.id AS Id, epa.position_id AS PositionId, p.name AS PositionName, p.system_role AS SystemRole, epa.valid_from AS ValidFrom " +
                "FROM employee_position_assignments epa JOIN positions p ON epa.position_id = p.id WHERE epa.employee_id = @EmployeeId ORDER BY epa.valid_from DESC, epa.id DESC;";
            using (var conn = new MySqlConnection(_connectionString))
            {
                var res = await conn.QueryAsync<EmployeePositionHistoryRow>(sql, new { EmployeeId = employeeId });
                return res.ToList();
            }
        }

        // 12. ЗАПРОС ПОЛНОЙ ИСТОРИИ НАЗНАЧЕНИЙ ГРАФИКОВ
        public async Task<List<EmployeeScheduleHistoryRow>> GetEmployeeScheduleHistoryAsync(ulong employeeId)
        {
            string sql = "SELECT esa.id AS Id, esa.template_id AS TemplateId, st.name AS TemplateName, esa.valid_from AS ValidFrom " +
                "FROM employee_schedule_assignments esa JOIN schedule_templates st ON esa.template_id = st.id WHERE esa.employee_id = @EmployeeId ORDER BY esa.valid_from DESC, esa.id DESC;";
            using (var conn = new MySqlConnection(_connectionString))
            {
                var res = await conn.QueryAsync<EmployeeScheduleHistoryRow>(sql, new { EmployeeId = employeeId });
                return res.ToList();
            }
        }

        // 13. ЗАПРОС ПОЛНОЙ ИСТОРИИ ЗАКРЕПЛЕНИЯ ОБОРУДОВАНИЯ
        public async Task<List<EmployeeEquipmentHistoryRow>> GetEmployeeEquipmentHistoryAsync(ulong employeeId)
        {
            string sql = "SELECT eea.id AS Id, eea.equipment_id AS EquipmentId, COALESCE(eq.name, '— Откреплен от оборудования —') AS EquipmentName, wa.name AS WorkAreaName, eea.valid_from AS ValidFrom " +
                "FROM employee_equipment_assignments eea LEFT JOIN equipment eq ON eea.equipment_id = eq.id LEFT JOIN work_areas wa ON eq.work_area_id = wa.id WHERE eea.employee_id = @EmployeeId ORDER BY eea.valid_from DESC, eea.id DESC;";
            using (var conn = new MySqlConnection(_connectionString))
            {
                var res = await conn.QueryAsync<EmployeeEquipmentHistoryRow>(sql, new { EmployeeId = employeeId });
                return res.ToList();
            }
        }

        // 14. СОЗДАНИЕ СОТРУДНИКА (РАЗДЕЛЬНЫЙ ВВОД ФИО)
        public async Task<ulong> CreateEmployeeWithAssignmentsAsync(EmployeeFullCard card)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var trans = await conn.BeginTransactionAsync())
                {
                    try
                    {
                        card.FullName = GetShortName(card.LastName, card.FirstName, card.Patronymic);

                        // Вставка в employees напрямую по полям
                        string insEmp = "INSERT INTO employees (last_name, first_name, patronymic, full_name) " +
                                        "VALUES (@LastName, @FirstName, @Patronymic, @FullName); SELECT LAST_INSERT_ID();";

                        ulong empId = await conn.ExecuteScalarAsync<ulong>(insEmp, card, trans);

                        // Стартовый период найма
                        string insPeriod = "INSERT INTO employment_periods (employee_id, hire_date) VALUES (@EmployeeId, @HireDate);";
                        await conn.ExecuteAsync(insPeriod, new { EmployeeId = empId, HireDate = card.HireDate }, trans);

                        // Стартовая должность (с даты найма)
                        if (card.PositionId.HasValue)
                        {
                            string insPos = "INSERT INTO employee_position_assignments (employee_id, position_id, valid_from) VALUES (@EmployeeId, @PositionId, @ValidFrom);";
                            await conn.ExecuteAsync(insPos, new { EmployeeId = empId, PositionId = card.PositionId.Value, ValidFrom = card.HireDate }, trans);
                        }

                        // Стартовый график
                        if (card.ScheduleTemplateId.HasValue)
                        {
                            string insSched = "INSERT INTO employee_schedule_assignments (employee_id, template_id, valid_from) VALUES (@EmployeeId, @TemplateId, @ValidFrom);";
                            await conn.ExecuteAsync(insSched, new { EmployeeId = empId, TemplateId = card.ScheduleTemplateId.Value, ValidFrom = card.HireDate }, trans);
                        }

                        // Стартовое оборудование
                        if (card.EquipmentId.HasValue)
                        {
                            string insEq = "INSERT INTO employee_equipment_assignments (employee_id, equipment_id, valid_from) VALUES (@EmployeeId, @EquipmentId, @ValidFrom);";
                            await conn.ExecuteAsync(insEq, new { EmployeeId = empId, EquipmentId = card.EquipmentId.Value, ValidFrom = card.HireDate }, trans);
                        }

                        // Запись контактов
                        if (card.Contacts != null && card.Contacts.Count > 0)
                        {
                            string insContact = "INSERT INTO employee_contacts (employee_id, contact_type_id, contact_value) VALUES (@EmployeeId, @ContactTypeId, @ContactValue);";
                            foreach (var contact in card.Contacts)
                            {
                                if (!string.IsNullOrWhiteSpace(contact.ContactValue))
                                {
                                    await conn.ExecuteAsync(insContact, new { EmployeeId = empId, ContactTypeId = contact.ContactTypeId, ContactValue = contact.ContactValue }, trans);
                                }
                            }
                        }

                        await trans.CommitAsync();
                        return empId;
                    }
                    catch (Exception)
                    {
                        await trans.RollbackAsync();
                        throw;
                    }
                }
            }
        }

        // 15. КОМПЛЕКСНОЕ СОХРАНЕНИЕ КАРТОЧКИ С ИСПОЛЬЗОВАНИЕМ КЛАССОВ-БУФЕРОВ СМЕНЫ ИСТОРИИ
        public async Task<bool> SaveEmployeeFullCardChangesAsync(
            EmployeeFullCard card,
            PeriodUpdateBuffer perBuffer,
            PositionUpdateBuffer posBuffer,
            ScheduleUpdateBuffer schedBuffer,
            EquipmentUpdateBuffer eqBuffer)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var trans = await conn.BeginTransactionAsync())
                {
                    try
                    {
                        card.FullName = GetShortName(card.LastName, card.FirstName, card.Patronymic);

                        // 1. Обновляем личные данные в employees (Раздельный ввод ФИО)
                        string sqlEmp = "UPDATE employees SET last_name = @LastName, first_name = @FirstName, patronymic = @Patronymic, full_name = @FullName WHERE id = @Id;";
                        await conn.ExecuteAsync(sqlEmp, card, trans);

                        // 2. Обновляем текущий период найма
                        if (!perBuffer.IsNewAssignment)
                        {
                            if (card.CurrentPeriodId.HasValue)
                            {
                                string sqlPeriod = "UPDATE employment_periods SET hire_date = @HireDate, fire_date = @FireDate WHERE id = @PeriodId;";
                                await conn.ExecuteAsync(sqlPeriod, new { PeriodId = card.CurrentPeriodId, HireDate = card.HireDate, FireDate = card.FireDate }, trans);
                            }
                        }
                        else
                        {
                            string sqlIns = "INSERT INTO employment_periods (employee_id, hire_date) VALUES (@EmployeeId, @NewValidFrom);";
                            await conn.ExecuteAsync(sqlIns, perBuffer, trans);
                        }

                        // 2. ИСТОРИЯ ДОЛЖНОСТЕЙ (Поиск строго по первичному ключу ID строки)
                        if (!posBuffer.IsNewAssignment) // Редактируем существующую запись (можно менять и должность, и саму дату!)
                        {
                            string sqlUpd = "UPDATE employee_position_assignments SET position_id = @PositionId, valid_from = @PositionValidFrom WHERE id = @CurrentPositionAssignmentId;";
                            await conn.ExecuteAsync(sqlUpd, card, trans);
                        }
                        else // Добавляем новую веху истории (если AssignmentId пустой)
                        {
                            string sqlIns = "INSERT INTO employee_position_assignments (employee_id, position_id, valid_from) VALUES (@EmployeeId, @NewPositionId, @NewValidFrom);";
                            await conn.ExecuteAsync(sqlIns, posBuffer, trans);
                        }

                        // 3. ИСТОРИЯ ГРАФИКОВ (Поиск строго по первичному ключу ID строки)
                        if (!schedBuffer.IsNewAssignment)
                        {
                            string sqlUpd = "UPDATE employee_schedule_assignments SET template_id = @ScheduleTemplateId, valid_from = @ScheduleValidFrom WHERE id = @CurrentScheduleAssignmentId;";
                            await conn.ExecuteAsync(sqlUpd, card, trans);
                        }
                        else
                        {
                            string sqlIns = "INSERT INTO employee_schedule_assignments (employee_id, template_id, valid_from) VALUES (@EmployeeId, @NewTemplateId, @NewValidFrom);";
                            await conn.ExecuteAsync(sqlIns, schedBuffer, trans);
                        }

                        // 4. ИСТОРИЯ ОБОРУДОВАНИЯ (Поиск строго по первичному ключу ID строки)
                        if (!eqBuffer.IsNewAssignment)
                        {
                            string sqlUpd = "UPDATE employee_equipment_assignments SET equipment_id = @EquipmentId, valid_from = @EquipmentValidFrom WHERE id = @CurrentEquipmentAssignmentId;";
                            await conn.ExecuteAsync(sqlUpd, card, trans);
                        }
                        else
                        {
                            string sqlIns = "INSERT INTO employee_equipment_assignments (employee_id, equipment_id, valid_from) VALUES (@EmployeeId, @NewEquipmentId, @NewValidFrom);";
                            await conn.ExecuteAsync(sqlIns, eqBuffer, trans);
                        }

                        // 6. МАСШТАБИРУЕМЫЕ КОНТАКТЫ (Полная перезапись списка)
                        string sqlDel = "DELETE FROM employee_contacts WHERE employee_id = @Id;";
                        await conn.ExecuteAsync(sqlDel, new { Id = card.Id }, trans);

                        if (card.Contacts != null)
                        {
                            string insContact = "INSERT INTO employee_contacts (employee_id, contact_type_id, contact_value) VALUES (@EmployeeId, @ContactTypeId, @ContactValue);";
                            foreach (var contact in card.Contacts)
                            {
                                if (!string.IsNullOrWhiteSpace(contact.ContactValue))
                                {
                                    await conn.ExecuteAsync(insContact, new { EmployeeId = card.Id, ContactTypeId = contact.ContactTypeId, ContactValue = contact.ContactValue }, trans);
                                }
                            }
                        }

                        await trans.CommitAsync();
                        return true;
                    }
                    catch (Exception)
                    {
                        await trans.RollbackAsync();
                        throw;
                    }
                }
            }
        }


        // =========================================================================
        // РАЗДЕЛ 3: СПРАВОЧНИКИ ДЛЯ КОМБОБОКСОВ ФОРМЫ (ДОЛЖНОСТИ И СТАНКИ)
        // =========================================================================





        public string GetShortName(string lastName, string firstName, string patronymic)
        {
            // Очищаем строки от случайных пробелов по краям
            string ln = (lastName ?? "").Trim();
            string fn = (firstName ?? "").Trim();
            string pn = (patronymic ?? "").Trim();

            // Если нет даже фамилии или имени, возвращаем то, что есть
            if (string.IsNullOrEmpty(ln) || string.IsNullOrEmpty(fn))
                return $"{ln} {fn}".Trim();

            // Берем первую букву имени
            string firstInitial = $"{fn[0]}.";

            // Проверяем наличие отчества
            if (!string.IsNullOrEmpty(pn))
            {
                // Если отчество есть, берем и его первую букву
                string patronymicInitial = $"{pn[0]}.";
                return $"{ln} {firstInitial} {patronymicInitial}";
            }

            // Если отчества нет, возвращаем только с одним инициалом
            return $"{ln} {firstInitial}";
        }

        // =========================================================================
        // РАЗДЕЛ 4: МОДУЛЬ УЧЕТА ОТСУТСТВИЙ (ABSENCES)
        // =========================================================================

        /// <summary>
        /// Загружает типы отсутствий с возможностью фильтрации по активности
        /// </summary>
        public async Task<List<AbsenceType>> GetAbsenceTypesAsync(bool showAll)
        {
            // Если showAll = true, выводим всё, иначе — только активные (is_active = 1)
            string sql = @"
                SELECT 
                    id AS Id,
                    name AS Name,
                    is_end_date_required AS IsEndDateRequired,
                    status_color AS StatusColor,
                    is_active AS IsActive,
                    description AS Description
                FROM absence_types";

            if (!showAll)
            {
                sql += " WHERE is_active = 1";
            }

            sql += " ORDER BY name ASC;";

            using (var connection = new MySqlConnection(_connectionString))
            {
                var result = await connection.QueryAsync<AbsenceType>(sql);
                return result.ToList();
            }
        }

        public async Task<bool> CreateAbsenceTypeAsync(AbsenceType model)
        {
            const string sql = @"
                INSERT INTO absence_types (name, is_end_date_required, status_color, is_active, description)
                VALUES (@Name, @IsEndDateRequired, @StatusColor, 1, @Description);";

            using (var connection = new MySqlConnection(_connectionString))
            {
                int rows = await connection.ExecuteAsync(sql, model);
                return rows > 0;
            }
        }

        public async Task<bool> UpdateAbsenceTypeAsync(AbsenceType model)
        {
            const string sql = @"
                UPDATE absence_types 
                SET name = @Name, 
                    is_end_date_required = @IsEndDateRequired, 
                    status_color = @StatusColor,
                    description = @Description
                WHERE id = @Id;";

            using (var connection = new MySqlConnection(_connectionString))
            {
                int rows = await connection.ExecuteAsync(sql, model);
                return rows > 0;
            }
        }

        /// <summary>
        /// Переключает статус активности причины отсутствия
        /// </summary>
        public async Task<bool> UpdateAbsenceTypeStatusAsync(ulong id, bool isActive)
        {
            const string sql = @"
                UPDATE absence_types 
                SET is_active = @IsActive 
                WHERE id = @Id;";

            using (var connection = new MySqlConnection(_connectionString))
            {
                int rows = await connection.ExecuteAsync(sql, new { Id = id, IsActive = isActive ? 1 : 0 });
                return rows > 0;
            }
        }
        /// <summary>
        /// Проверяет, задействован ли данный тип отсутствия в истории сотрудников
        /// </summary>
        public async Task<bool> IsAbsenceTypeUsedAsync(ulong id)
        {
            const string sql = "SELECT COUNT(1) FROM absences WHERE type_id = @Id;";
            using (var connection = new MySqlConnection(_connectionString))
            {
                int count = await connection.ExecuteScalarAsync<int>(sql, new { Id = id });
                return count > 0;
            }
        }

        /// <summary>
        /// Физическое удаление записи из базы (если она нигде не используется)
        /// </summary>
        public async Task<bool> DeleteAbsenceTypeAsync(ulong id)
        {
            const string sql = "DELETE FROM absence_types WHERE id = @Id;";
            using (var connection = new MySqlConnection(_connectionString))
            {
                int rows = await connection.ExecuteAsync(sql, new { Id = id });
                return rows > 0;
            }
        }


        // =========================================================================
        // МОДУЛЬ УЧЕТА ОТСУТСТВИЙ (ABSENCES) С ПРОВЕРКОЙ ПЕРЕСЕЧЕНИЙ
        // =========================================================================

        /// <summary>
        /// Возвращает справочник типов отсутствий для комбобокса
        /// </summary>
        public async Task<List<KeyValuePair<ulong, string>>> GetAbsenceTypesLookupAsync()
        {
            string sql = "SELECT id, name FROM absence_types ORDER BY id ASC;";
            using (var conn = new MySqlConnection(_connectionString))
            {
                var res = await conn.QueryAsync(sql);
                return res.Select(x => new KeyValuePair<ulong, string>((ulong)x.id, (string)x.name)).ToList();
            }
        }

        /// <summary>
        /// Возвращает список всех зарегистрированных отсутствий сотрудника
        /// </summary>
        public async Task<List<EmployeeAbsenceRow>> GetEmployeeAbsencesAsync(ulong employeeId)
        {
            string sql = "SELECT a.id AS Id, a.employee_id AS EmployeeId, a.type_id AS TypeId, abt.name AS AbsenceTypeName, a.start_date AS StartDate, a.end_date AS EndDate " +
                         "FROM absences a JOIN absence_types abt ON a.type_id = abt.id " +
                         "WHERE a.employee_id = @EmployeeId ORDER BY a.start_date DESC;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                var res = await conn.QueryAsync<EmployeeAbsenceRow>(sql, new { EmployeeId = employeeId });
                return res.ToList();
            }
        }

        /// <summary>
        /// Регистрирует новое отсутствие с предварительной проверкой пересечения периодов
        /// </summary>
        public async Task<bool> TryRegisterAbsenceAsync(RegisterAbsenceCommand cmd)
        {
            // 1. Вытаскиваем из базы ВСЕ существующие отсутствия этого сотрудника
            List<EmployeeAbsenceRow> existingAbsences = await GetEmployeeAbsencesAsync(cmd.EmployeeId);

            DateTime newStart = cmd.StartDate.Date;
            DateTime newEnd = cmd.EndDate?.Date ?? DateTime.MaxValue;
            ulong newAbsenceType = cmd.TypeId;

            // Валидация логики дат
            if (newEnd < newStart)
                throw new Exception("Дата окончания не может быть раньше даты начала.");

            // 2. Алгоритмическая проверка пересечения интервалов в памяти C#
            foreach (var old in existingAbsences)
            {
                DateTime oldStart = old.StartDate.Date;
                DateTime oldEnd = old.EndDate?.Date ?? DateTime.MaxValue;

                // Математическое условие пересечения двух отрезков времени:
                // (Старт1 <= Конец2) И (Конец1 >= Старт2)
                if (oldStart <= newEnd && oldEnd >= newStart)
                {
                    if (newAbsenceType != old.TypeId)
                    {
                        string oldPeriodStr = old.EndDate.HasValue ? old.EndDate.Value.ToString("dd.MM.yyyy") : "открытая дата";
                        throw new Exception($"Невозможно сохранить. Данный период пересекается с уже существующей записью: '{old.AbsenceTypeName}' с {old.StartDate:dd.MM.yyyy} по {oldPeriodStr}.");
                    }
                }
            }

            // 3. Если пересечений не найдено — выполняем чистый INSERT в MySQL
            string sqlInsert = "INSERT INTO absences (employee_id, type_id, start_date, end_date) VALUES (@EmployeeId, @TypeId, @StartDate, @EndDate);";
            using (var conn = new MySqlConnection(_connectionString))
            {
                int rows = await conn.ExecuteAsync(sqlInsert, new
                {
                    EmployeeId = cmd.EmployeeId,
                    TypeId = cmd.TypeId,
                    StartDate = newStart,
                    EndDate = cmd.EndDate // Запишет null в базу, если дата открыта
                });
                return rows > 0;
            }
        }

        // =========================================================================
        // РАЗДЕЛ 16: АНАЛИТИКА, РЕДАКТИРОВАНИЕ И ФИЛЬТРАЦИЯ ОТСУТСТВИЙ (ABSENCES)
        // =========================================================================

        public async Task<List<AbsenceType>> GetAllAbsenceTypesAsync()
        {
            // Пишем SQL-запрос. 
            // Используем оператор AS, чтобы имена колонок из MySQL точно совпали с именами свойств в C#
            const string sql = @"
                SELECT 
                    id AS Id,
                    name AS Name,
                    is_end_date_required AS IsEndDateRequired,
                    status_color AS StatusColor
                FROM absence_types
                ORDER BY name ASC;"; // Сортируем по алфавиту

            using (var conn = new MySqlConnection(_connectionString))
            {
                var res = await conn.QueryAsync<AbsenceType>(sql);
                return res.ToList();
            }
        }

        /// <summary>
        /// 1. МАССОВЫЙ СРЕЗ: Возвращает все отсутствия, активные в указанном диапазоне дат (например, в течение месяца)
        /// </summary>
        public async Task<List<EmployeeAbsenceExtendedRow>> GetActiveAbsencesInPeriodAsync(DateTime startDate, DateTime endDate)
        {
            // Математическое условие пересечения отрезка отсутствия с выбранным периодом месяца
            string sql = @"
                SELECT 
                    a.id AS Id, 
                    a.employee_id AS EmployeeId, 
                    e.full_name AS EmployeeFullName, 
                    a.type_id AS TypeId, 
                    abt.name AS AbsenceTypeName, 
                    abt.status_color AS StatusColor,
                    a.start_date AS StartDate, 
                    a.end_date AS EndDate 
                FROM absences a 
                JOIN employees e ON a.employee_id = e.id 
                JOIN absence_types abt ON a.type_id = abt.id 
                WHERE a.start_date <= @EndDate 
                  AND (a.end_date IS NULL OR a.end_date >= @StartDate) 
                ORDER BY a.start_date ASC, e.full_name ASC;";

            //DESC
            using (var conn = new MySqlConnection(_connectionString))
            {
                var res = await conn.QueryAsync<EmployeeAbsenceExtendedRow>(sql, new { StartDate = startDate.Date, EndDate = endDate.Date });
                return res.ToList();
            }
        }

        /// <summary>
        /// 2. ПОЛУЧЕНИЕ ПО ИНДЕКСУ: Находит конкретное отсутствие для открытия в окне редактирования
        /// </summary>
        public async Task<EmployeeAbsenceRow> GetAbsenceByIdAsync(ulong absenceId)
        {
            string sql = "SELECT id AS Id, employee_id AS EmployeeId, type_id AS TypeId, start_date AS StartDate, end_date AS EndDate " +
                         "FROM absences WHERE id = @Id;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                return await conn.QueryFirstOrDefaultAsync<EmployeeAbsenceRow>(sql, new { Id = absenceId });
            }
        }

        /// <summary>
        /// 3. ИЗМЕНЕНИЕ ИСХОДНОГО ОТСУТСТВИЯ С ПРОВЕРКОЙ НАЛОЖЕНИЙ (Защита от дублей при редактировании)
        /// </summary>
        public async Task<bool> UpdateAbsenceAsync(ulong absenceId, RegisterAbsenceCommand cmd)
        {
            // Получаем все отсутствия этого сотрудника ИЗВНЕ редактируемой записи
            string sqlCheck = "SELECT a.id AS Id, a.start_date AS StartDate, a.end_date AS EndDate, abt.name AS AbsenceTypeName " +
                              "FROM absences a JOIN absence_types abt ON a.type_id = abt.id " +
                              "WHERE a.employee_id = @EmployeeId AND a.id != @CurrentAbsenceId;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                var existing = await conn.QueryAsync(sqlCheck, new { EmployeeId = cmd.EmployeeId, CurrentAbsenceId = absenceId });

                DateTime newStart = cmd.StartDate.Date;
                DateTime newEnd = cmd.EndDate?.Date ?? DateTime.MaxValue;

                if (newEnd < newStart)
                    throw new Exception("Дата окончания не может быть раньше даты начала.");

                // Проверяем в памяти C#, чтобы измененные даты не налезли на другие документы сотрудника
                foreach (var old in existing)
                {
                    DateTime oldStart = ((DateTime)old.StartDate).Date;
                    DateTime oldEnd = old.EndDate != null ? ((DateTime)old.EndDate).Date : DateTime.MaxValue;

                    if (oldStart <= newEnd && oldEnd >= newStart)
                    {
                        string oldPeriodStr = old.EndDate != null ? ((DateTime)old.EndDate).ToString("dd.MM.yyyy") : "открытая дата";
                        throw new Exception($"Изменение отклонено. Корректируемый период пересекается с записью: '{old.AbsenceTypeName}' с {oldStart:dd.MM.yyyy} по {oldPeriodStr}.");
                    }
                }

                // Выполняем точечный UPDATE по первичному ключу id
                string sqlUpdate = "UPDATE absences SET type_id = @TypeId, start_date = @StartDate, end_date = @EndDate WHERE id = @Id;";
                int rows = await conn.ExecuteAsync(sqlUpdate, new
                {
                    Id = absenceId,
                    TypeId = cmd.TypeId,
                    StartDate = newStart,
                    EndDate = cmd.EndDate
                });
                return rows > 0;
            }
        }

        /// <summary>
        /// 4. УДАЛЕНИЕ: Позволяет мастеру стереть ошибочный документ
        /// </summary>
        public async Task<bool> DeleteAbsenceAsync(ulong absenceId)
        {
            string sql = "DELETE FROM absences WHERE id = @Id;";
            using (var conn = new MySqlConnection(_connectionString))
            {
                int rows = await conn.ExecuteAsync(sql, new { Id = absenceId });
                return rows > 0;
            }
        }

        // =========================================================================
        // РАЗДЕЛ 16: АНАЛИТИКА, РЕДАКТИРОВАНИЕ И ФИЛЬТРАЦИЯ ОТСУТСТВИЙ (ABSENCES)
        // =========================================================================
        public async Task<List<ContactTypeModel>> GetContactTypesAsync(bool showAll)
        {
            string sql = @"
                SELECT 
                    id AS Id,
                    code AS Code,
                    name AS Name,
                    data_type AS DataType,
                    is_active AS IsActive,
                    description AS Description
                FROM contact_types";

            if (!showAll)
            {
                sql += " WHERE is_active = 1";
            }

            sql += " ORDER BY id;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                var result = await conn.QueryAsync<ContactTypeModel>(sql);
                return result.ToList();
            }
        }

        public async Task<bool> CreateContactTypeAsync(ContactTypeModel model)
        {
            // Если системный код не задан вручную, генерируем уникальный (например, custom_1733970000)
            if (string.IsNullOrWhiteSpace(model.Code))
            {
                model.Code = $"field_{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";
            }

            const string sql = @"
                INSERT INTO contact_types (code, name, data_type, is_active, description)
                VALUES (@Code, @Name, @DataType, 1, @Description);";

            using (var conn = new MySqlConnection(_connectionString))
            {
                int rows = await conn.ExecuteAsync(sql, model);
                return rows > 0;
            }
        }

        public async Task<bool> UpdateContactTypeAsync(ContactTypeModel model)
        {
            const string sql = @"
                UPDATE contact_types 
                SET name = @Name, 
                    data_type = @DataType, 
                    description = @Description
                WHERE id = @Id;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                int rows = await conn.ExecuteAsync(sql, model);
                return rows > 0;
            }
        }

        public async Task<bool> UpdateContactTypeStatusAsync(ulong id, bool isActive)
        {
            const string sql = "UPDATE contact_types SET is_active = @IsActive WHERE id = @Id;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                int rows = await conn.ExecuteAsync(sql, new { Id = id, IsActive = isActive ? 1 : 0 });
                return rows > 0;
            }
        }

        /// <summary>
        /// Проверяет, заполнено ли это поле хотя бы у одного сотрудника
        /// </summary>
        public async Task<bool> IsContactTypeUsedAsync(ulong id)
        {
            const string sql = "SELECT COUNT(1) FROM employee_contacts WHERE contact_type_id = @Id;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                int count = await conn.ExecuteScalarAsync<int>(sql, new { Id = id });
                return count > 0;
            }
        }

        public async Task<bool> DeleteContactTypeAsync(ulong id)
        {
            const string sql = "DELETE FROM contact_types WHERE id = @Id;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                int rows = await conn.ExecuteAsync(sql, new { Id = id });
                return rows > 0;
            }
        }

        /// <summary>
        /// Загружает все черновики назначений, переводов и отмен (status < 2) с подробной детализацией
        /// </summary>
        public async Task<List<DraftOverrideItemModel>> GetAllDraftOverridesAsync()
        {
            const string sql = @"
                SELECT 
                    ovr.id AS Id,
                    ovr.override_date AS OverrideDate,
                    sd.name AS ShiftName,
                    e.full_name AS EmployeeFullName,
                    COALESCE(eq.name, '—') AS EquipmentName,
            
                    CASE 
                        -- 1. Отмена смены
                        WHEN ovr.is_cancellation = 1 THEN 'Отмена смены'
                
                        -- 2. Перевод в ДРУГУЮ смену (указываем исходную смену и родной станок)
                        WHEN ovr.parent_plan_shift_id IS NOT NULL AND ovr.parent_plan_shift_id != ovr.shift_id 
                            THEN CONCAT(
                                'Перевод (с ', COALESCE(sd_parent.name, '?'),
                                CASE WHEN eq_base.name IS NOT NULL THEN CONCAT(', ', eq_base.name) ELSE '' END,
                                ')'
                            )
                
                        -- 3. Вызов во время отсутствия (подставляем название из absence_types)
                        WHEN abt.name IS NOT NULL 
                            THEN CONCAT('Доп. смена (', abt.name, ')')
                
                        -- 4. Перевод на другое рабочее место в рамках СВОЕЙ смены (указываем исходный станок)
                        WHEN EXISTS (
                            SELECT 1 
                            FROM employee_schedule_assignments esa
                            JOIN schedule_templates st ON esa.template_id = st.id
                            JOIN schedule_cycles sc ON st.cycle_id = sc.id
                            JOIN schedule_cycle_items sci ON sci.cycle_id = sc.id 
                                AND sci.day_number = (((DATEDIFF(ovr.override_date, st.base_date) % sc.cycle_length) + sc.cycle_length) % sc.cycle_length + 1)
                            WHERE esa.id = (
                                SELECT id FROM employee_schedule_assignments 
                                WHERE employee_id = ovr.employee_id AND valid_from <= ovr.override_date 
                                ORDER BY valid_from DESC, id DESC LIMIT 1
                            )
                            AND sci.shift_id = ovr.shift_id
                        ) THEN CONCAT(
                            'Перевод на др. раб. место',
                            CASE WHEN eq_base.name IS NOT NULL THEN CONCAT(' (с ', eq_base.name, ')') ELSE '' END
                        )
                
                        -- 5. Обычная дополнительная смена (выход в выходной или сверхурочно)
                        ELSE 'Дополнительная смена'
                    END AS ActionTypeDisplay,

                    ovr.comment AS Comment
                FROM schedule_overrides ovr
                JOIN employees e ON ovr.employee_id = e.id
                JOIN shift_definitions sd ON ovr.shift_id = sd.id
                LEFT JOIN shift_definitions sd_parent ON ovr.parent_plan_shift_id = sd_parent.id
                LEFT JOIN equipment eq ON ovr.equipment_id = eq.id

                -- Подтягиваем активное отсутствие на дату черновика (если есть)
                LEFT JOIN absences a ON a.id = (
                    SELECT id FROM absences 
                    WHERE employee_id = ovr.employee_id 
                      AND ovr.override_date >= start_date 
                      AND (end_date IS NULL OR ovr.override_date <= end_date)
                    ORDER BY start_date DESC LIMIT 1
                )
                LEFT JOIN absence_types abt ON a.type_id = abt.id

                -- Подтягиваем штатное рабочее место сотрудника на дату черновика
                LEFT JOIN employee_equipment_assignments eea ON eea.id = (
                    SELECT id FROM employee_equipment_assignments 
                    WHERE employee_id = ovr.employee_id 
                      AND valid_from <= ovr.override_date 
                    ORDER BY valid_from DESC, id DESC LIMIT 1
                )
                LEFT JOIN equipment eq_base ON eea.equipment_id = eq_base.id

                WHERE ovr.status < 2
                ORDER BY ovr.override_date ASC, sd.shift_number ASC, e.full_name ASC;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                var result = await conn.QueryAsync<DraftOverrideItemModel>(sql);
                return result.ToList();
            }
        }


        /// <summary>
        /// Утверждает список черновиков (переводит status в 2)
        /// </summary>
        public async Task<bool> ApproveDraftsBatchAsync(IEnumerable<ulong> overrideIds)
        {
            var ids = overrideIds?.ToList();
            if (ids == null || ids.Count == 0) return false;

            const string sql = "UPDATE schedule_overrides SET status = 2 WHERE id IN @Ids;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                int rows = await conn.ExecuteAsync(sql, new { Ids = ids });
                return rows > 0;
            }
        }

        /// <summary>
        /// Отклоняет (удаляет) выбранные черновики
        /// </summary>
        public async Task<bool> RejectDraftsBatchAsync(IEnumerable<ulong> overrideIds)
        {
            var ids = overrideIds?.ToList();
            if (ids == null || ids.Count == 0) return false;

            const string sql = "DELETE FROM schedule_overrides WHERE id IN @Ids AND status < 2;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                int rows = await conn.ExecuteAsync(sql, new { Ids = ids });
                return rows > 0;
            }
        }

    }
}
