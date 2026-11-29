using Dapper;
using MySqlConnector;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using data;

namespace database
{
    public class PositionService
    {
        private readonly string _connectionString;

        public PositionService(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Загружает список должностей (все или только активные)
        /// </summary>
        public async Task<List<PositionModel>> GetPositionsAsync(bool showAll)
        {
            string sql = @"
                SELECT 
                    id AS Id,
                    name AS Name,
                    system_role AS SystemRole,
                    is_active AS IsActive,
                    description AS Description
                FROM positions";

            if (!showAll)
            {
                sql += " WHERE is_active = 1";
            }

            sql += " ORDER BY name ASC;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                var result = await conn.QueryAsync<PositionModel>(sql);
                return result.ToList();
            }
        }

        /// <summary>
        /// Добавление новой должности
        /// </summary>
        public async Task<bool> CreatePositionAsync(PositionModel model)
        {
            const string sql = @"
                INSERT INTO positions (name, system_role, is_active, description)
                VALUES (@Name, @SystemRole, 1, @Description);";

            using (var conn = new MySqlConnection(_connectionString))
            {
                int rows = await conn.ExecuteAsync(sql, model);
                return rows > 0;
            }
        }

        /// <summary>
        /// Редактирование существующей должности
        /// </summary>
        public async Task<bool> UpdatePositionAsync(PositionModel model)
        {
            const string sql = @"
                UPDATE positions 
                SET name = @Name, 
                    system_role = @SystemRole, 
                    description = @Description
                WHERE id = @Id;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                int rows = await conn.ExecuteAsync(sql, model);
                return rows > 0;
            }
        }

        /// <summary>
        /// Архивирование или восстановление должности
        /// </summary>
        public async Task<bool> UpdatePositionStatusAsync(ulong id, bool isActive)
        {
            const string sql = "UPDATE positions SET is_active = @IsActive WHERE id = @Id;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                int rows = await conn.ExecuteAsync(sql, new { Id = id, IsActive = isActive ? 1 : 0 });
                return rows > 0;
            }
        }

        /// <summary>
        /// Проверка: назначена ли эта должность хоть одному сотруднику
        /// </summary>
        public async Task<bool> IsPositionUsedAsync(ulong id)
        {
            // Проверяем по таблице сотрудников (если поле называется иначе, например id_position, поправьте имя столбца)
            const string sql = "SELECT COUNT(1) FROM employee_position_assignments WHERE position_id = @Id;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                int count = await conn.ExecuteScalarAsync<int>(sql, new { Id = id });
                return count > 0;
            }
        }

        /// <summary>
        /// Физическое удаление (только если должность нигде не используется)
        /// </summary>
        public async Task<bool> DeletePositionAsync(ulong id)
        {
            const string sql = "DELETE FROM positions WHERE id = @Id;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                int rows = await conn.ExecuteAsync(sql, new { Id = id });
                return rows > 0;
            }
        }
    }
}
