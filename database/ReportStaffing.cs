using Dapper;
using data;
using data.Models;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace database
{
    public class ReportStaffing
    {
        private readonly string _connectionString;

        public ReportStaffing(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Вспомогательный метод
        private static List<string> SplitCsv(string val) =>
            string.IsNullOrEmpty(val) ? new List<string>() : val.Split(new[] { ", ", " | " }, StringSplitOptions.RemoveEmptyEntries).ToList();

        public async Task<List<DailyReport>> GetStaffingReportAsync(DateTime start, DateTime end, int areaId)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                // 1. Вызываем процедуру
                var rows = await connection.QueryAsync<ShiftReportRow>(
                    "GetEquipmentStaffingReport",
                    new
                    {
                        p_start_date = start,
                        p_end_date = end,
                        p_target_area_id = areaId
                    },
                    commandType: CommandType.StoredProcedure
                );

                // 2. Группируем данные с помощью LINQ
                var report = rows
                    .GroupBy(r => r.Date)
                    .Select(dateGroup => new DailyReport
                    {
                        Date = dateGroup.Key,
                        Equipments = dateGroup
                            .GroupBy(r => new { r.EquipId, r.EquipName, r.EquipCode })
                            .Select(eqGroup => new EquipmentInfo
                            {
                                Id = eqGroup.Key.EquipId,
                                Name = eqGroup.Key.EquipName,
                                Code = eqGroup.Key.EquipCode,
                                Shifts = eqGroup.Select(s => new ShiftInfo
                                {
                                    Id = s.ShiftId,
                                    Number = s.ShiftNum,
                                    Name = s.Shift,
                                    TimeStart = s.TimeStart,
                                    TimeEnd = s.TimeEnd,
                                    StatusCode = s.NeedStatusCode,
                                    Status = s.NeedStatus,
                                    PlannedStaff = SplitCsv(s.PlanAndStatuses),
                                    Assignments = SplitCsv(s.Assignments),
                                    Drafts = SplitCsv(s.Drafts),
                                    FinalStaff = SplitCsv(s.ApprovedFact),
                                    StaffComment = s.StaffComment,
                                    OrderComment = s.OrderComment
                                }).ToList()
                            }).ToList()
                    })
                    .OrderBy(r => r.Date)
                    .ToList();

                return report;
            }
        }

        public async Task<Dictionary<int, StatusColorStyle>> GetColorPaletteAsync()
        {
            const string sql = "SELECT status_code AS StatusCode, hex_back_color AS HexBackColor, hex_fore_color AS HexForeColor FROM status_color_palette;";
            using (var conn = new MySqlConnection(_connectionString))
            {
                var list = await conn.QueryAsync<StatusColorStyle>(sql);
                return list.ToDictionary(x => x.StatusCode);
            }
        }
        public async Task SaveCellCommentAsync(DateTime date, ulong equipmentId, ulong shiftId, string rowType, string commentText)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                if (string.IsNullOrWhiteSpace(commentText))
                {
                    await conn.ExecuteAsync(@"
                DELETE FROM shift_cell_comments 
                WHERE target_date = @Date AND equipment_id = @EqId AND shift_id = @ShiftId AND row_type = @RowType;",
                        new { Date = date.Date, EqId = equipmentId, ShiftId = shiftId, RowType = rowType });
                }
                else
                {
                    await conn.ExecuteAsync(@"
                INSERT INTO shift_cell_comments (target_date, equipment_id, shift_id, row_type, comment_text, updated_by_user_id)
                VALUES (@Date, @EqId, @ShiftId, @RowType, @Text, @UserId)
                ON DUPLICATE KEY UPDATE comment_text = @Text, updated_by_user_id = @UserId;",
                        new
                        {
                            Date = date.Date,
                            EqId = equipmentId,
                            ShiftId = shiftId,
                            RowType = rowType,
                            Text = commentText.Trim(),
                            UserId = UserSession.IsAuthenticated ? (object)UserSession.UserId : DBNull.Value
                        });
                }
            }
        }

    }
}
