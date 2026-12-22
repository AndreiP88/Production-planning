using Dapper;
using data;
using MySqlConnector;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Production_planning
{
    public class AuthService
    {
        private readonly string _connectionString;

        public AuthService(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Загружает список работающих сотрудников, у которых ещё нет учётной записи (для формы регистрации)
        /// </summary>
        public async Task<List<EmployeeLookupForRegister>> GetAvailableEmployeesForRegisterAsync()
        {
            const string sql = @"
                SELECT 
                    e.id AS Id,
                    e.full_name AS FullName,
                    p.name AS PositionName
                FROM employees e
                -- Берем только действующих (не уволенных) сотрудников
                JOIN employment_periods ep ON ep.employee_id = e.id 
                    AND ep.hire_date <= CURDATE() 
                    AND (ep.fire_date IS NULL OR ep.fire_date >= CURDATE())
                -- Исключаем тех, кто уже привязан к учетке
                LEFT JOIN users u ON u.employee_id = e.id
                LEFT JOIN employee_position_assignments epa ON epa.id = (
                    SELECT id FROM employee_position_assignments 
                    WHERE employee_id = e.id AND valid_from <= CURDATE() 
                    ORDER BY valid_from DESC, id DESC LIMIT 1
                )
                LEFT JOIN positions p ON epa.position_id = p.id
                WHERE u.id IS NULL
                ORDER BY e.full_name ASC;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                var result = await conn.QueryAsync<EmployeeLookupForRegister>(sql);
                return result.ToList();
            }
        }

        /// <summary>
        /// Регистрация нового пользователя
        /// </summary>
        public async Task<AuthResult> RegisterUserAsync(string login, string password, ulong employeeId)
        {
            login = login?.Trim();
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                return new AuthResult { IsSuccess = false, ErrorMessage = "Логин и пароль не могут быть пустыми." };

            if (employeeId == 0)
                return new AuthResult { IsSuccess = false, ErrorMessage = "Выберите сотрудника из списка для привязки учётной записи." };

            using (var conn = new MySqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                // 1. Проверяем, свободен ли логин
                int loginExists = await conn.ExecuteScalarAsync<int>(
                    "SELECT COUNT(1) FROM users WHERE LOWER(login) = LOWER(@Login);", new { Login = login });
                if (loginExists > 0)
                    return new AuthResult { IsSuccess = false, ErrorMessage = "Пользователь с таким логином уже существует." };

                // 2. Проверяем, не привязан ли уже этот сотрудник
                int empExists = await conn.ExecuteScalarAsync<int>(
                    "SELECT COUNT(1) FROM users WHERE employee_id = @EmpId;", new { EmpId = employeeId });
                if (empExists > 0)
                    return new AuthResult { IsSuccess = false, ErrorMessage = "Этот сотрудник уже привязан к другой учётной записи." };

                // 3. Первый пользователь в системе становится активным сразу, остальные ждут модерации
                int totalUsers = await conn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM users;");
                string initialStatus = (totalUsers == 0) ? "active" : "pending";

                // 4. Генерируем соль и хэшируем пароль
                string salt = PasswordHelper.GenerateSalt();
                string hash = PasswordHelper.HashPassword(password, salt);

                const string insertSql = @"
                    INSERT INTO users (login, password_hash, salt, employee_id, account_status)
                    VALUES (@Login, @Hash, @Salt, @EmpId, @Status);";

                int rows = await conn.ExecuteAsync(insertSql, new
                {
                    Login = login,
                    Hash = hash,
                    Salt = salt,
                    EmpId = employeeId,
                    Status = initialStatus
                });

                if (rows > 0)
                {
                    string msg = initialStatus == "active"
                        ? "Первый администратор успешно зарегистрирован! Теперь вы можете войти."
                        : "Заявка на регистрацию отправлена! Дождитесь подтверждения учётной записи Начальником или Диспетчером.";

                    return new AuthResult { IsSuccess = true, ErrorMessage = msg };
                }

                return new AuthResult { IsSuccess = false, ErrorMessage = "Не удалось сохранить учётную запись в БД." };
            }
        }

        /// <summary>
        /// Авторизация пользователя и запуск глобальной сессии UserSession
        /// </summary>
        public async Task<AuthResult> LoginAsync(string login, string password, bool rememberMe = false)
        {
            login = login?.Trim();
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                return new AuthResult { IsSuccess = false, ErrorMessage = "Введите логин и пароль." };

            const string sql = @"
                SELECT 
                    u.id AS Id,
                    u.login AS Login,
                    u.password_hash AS PasswordHash,
                    u.salt AS Salt,
                    u.employee_id AS EmployeeId,
                    u.account_status AS AccountStatus,
                    e.full_name AS EmployeeFullName,
                    COALESCE(p.system_role, 'worker') AS SystemRole
                FROM users u
                LEFT JOIN employees e ON u.employee_id = e.id
                LEFT JOIN employee_position_assignments epa ON epa.id = (
                    SELECT id FROM employee_position_assignments 
                    WHERE employee_id = e.id AND valid_from <= CURDATE() 
                    ORDER BY valid_from DESC, id DESC LIMIT 1
                )
                LEFT JOIN positions p ON epa.position_id = p.id
                WHERE LOWER(u.login) = LOWER(@Login)
                LIMIT 1;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                var user = await conn.QueryFirstOrDefaultAsync<UserDbRecord>(sql, new { Login = login });

                if (user == null)
                    return new AuthResult { IsSuccess = false, ErrorMessage = "Неверный логин или пароль." };

                // Проверяем пароль
                if (!PasswordHelper.VerifyPassword(password, user.PasswordHash, user.Salt))
                    return new AuthResult { IsSuccess = false, ErrorMessage = "Неверный логин или пароль." };

                // Проверяем статус модерации
                if (user.AccountStatus == "pending")
                    return new AuthResult { IsSuccess = false, ErrorMessage = "Ваша учётная запись ещё не подтверждена администратором (ожидает модерации)." };

                if (user.AccountStatus == "blocked")
                    return new AuthResult { IsSuccess = false, ErrorMessage = "Ваша учётная запись заблокирована." };

                if (!user.EmployeeId.HasValue)
                    return new AuthResult { IsSuccess = false, ErrorMessage = "Учётная запись не привязана ни к одному сотруднику. Обратитесь к диспетчеру." };

                // Проверяем, не уволен ли сотрудник
                int isEmployed = await conn.ExecuteScalarAsync<int>(@"
                    SELECT COUNT(1) FROM employment_periods 
                    WHERE employee_id = @EmpId AND hire_date <= CURDATE() 
                      AND (fire_date IS NULL OR fire_date >= CURDATE());",
                    new { EmpId = user.EmployeeId.Value });

                if (isEmployed == 0)
                    return new AuthResult { IsSuccess = false, ErrorMessage = "Сотрудник, привязанный к этой учётной записи, числится уволенным." };

                // Фиксируем время последнего входа
                await conn.ExecuteAsync("UPDATE users SET last_login_at = NOW() WHERE id = @Id;", new { Id = user.Id });

                // Запускаем глобальную сессию
                UserSession.StartSession(user.Id, user.Login, user.EmployeeId, user.EmployeeFullName, user.SystemRole);

                if (rememberMe)
                {
                    // Генерируем случайный токен и сохраняем его хэш в БД на 30 дней
                    string rawToken = PasswordHelper.GenerateSalt();
                    string tokenHash = PasswordHelper.HashPassword(rawToken, user.Salt);

                    await conn.ExecuteAsync(@"
                        UPDATE users 
                        SET remember_token_hash = @TokenHash, 
                            remember_expires_at = DATE_ADD(NOW(), INTERVAL 30 DAY) 
                        WHERE id = @Id;",
                        new { TokenHash = tokenHash, Id = user.Id });

                    // Сохраняем токен на текущий ПК
                    LocalSessionStorage.SaveSession(user.Login, rawToken);
                }
                else
                {
                    // Если галочка не стоит — очищаем старый токен на ПК и в БД
                    LocalSessionStorage.ClearSession();
                    await conn.ExecuteAsync(
                        "UPDATE users SET remember_token_hash = NULL, remember_expires_at = NULL WHERE id = @Id;",
                        new { Id = user.Id });
                }

                return new AuthResult { IsSuccess = true };
            }
        }
        public async Task<bool> TryAutoLoginAsync()
        {
            var saved = LocalSessionStorage.LoadSession();
            if (saved == null) return false;

            const string sql = @"
        SELECT 
            u.id AS Id,
            u.login AS Login,
            u.salt AS Salt,
            u.remember_token_hash AS RememberTokenHash,
            u.employee_id AS EmployeeId,
            u.account_status AS AccountStatus,
            e.full_name AS EmployeeFullName,
            COALESCE(p.system_role, 'worker') AS SystemRole
        FROM users u
        LEFT JOIN employees e ON u.employee_id = e.id
        LEFT JOIN employee_position_assignments epa ON epa.id = (
            SELECT id FROM employee_position_assignments 
            WHERE employee_id = e.id AND valid_from <= CURDATE() 
            ORDER BY valid_from DESC, id DESC LIMIT 1
        )
        LEFT JOIN positions p ON epa.position_id = p.id
        WHERE LOWER(u.login) = LOWER(@Login)
          AND u.remember_expires_at > NOW()
        LIMIT 1;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                var user = await conn.QueryFirstOrDefaultAsync<dynamic>(sql, new { Login = saved.Value.Login });

                if (user == null || user.AccountStatus != "active" || user.EmployeeId == null)
                {
                    LocalSessionStorage.ClearSession();
                    return false;
                }

                // Проверяем совпадение токена
                string storedHash = user.RememberTokenHash;
                if (string.IsNullOrEmpty(storedHash) || !PasswordHelper.VerifyPassword(saved.Value.RawToken, storedHash, (string)user.Salt))
                {
                    LocalSessionStorage.ClearSession();
                    return false;
                }

                // Проверяем, не уволен ли сотрудник
                int isEmployed = await conn.ExecuteScalarAsync<int>(@"
                    SELECT COUNT(1) FROM employment_periods 
                    WHERE employee_id = @EmpId AND hire_date <= CURDATE() 
                      AND (fire_date IS NULL OR fire_date >= CURDATE());",
                    new { EmpId = (ulong)user.EmployeeId });

                if (isEmployed == 0)
                {
                    LocalSessionStorage.ClearSession();
                    return false;
                }

                await conn.ExecuteAsync("UPDATE users SET last_login_at = NOW() WHERE id = @Id;", new { Id = (ulong)user.Id });

                UserSession.StartSession(
                    (ulong)user.Id,
                    (string)user.Login,
                    (ulong?)user.EmployeeId,
                    (string)user.EmployeeFullName,
                    (string)user.SystemRole
                );

                return true;
            }
        }

        // 3. Метод полного выхода (с очисткой запомненного входа):
        public async Task LogoutAsync(ulong userId)
        {
            LocalSessionStorage.ClearSession();
            UserSession.Clear();

            if (userId > 0)
            {
                using (var conn = new MySqlConnection(_connectionString))
                {
                    await conn.ExecuteAsync(
                        "UPDATE users SET remember_token_hash = NULL, remember_expires_at = NULL WHERE id = @Id;",
                        new { Id = userId });
                }
            }
        }

        /// <summary>
        /// Смена пароля текущим пользователем (с проверкой старого пароля)
        /// </summary>
        public async Task<AuthResult> ChangePasswordAsync(ulong userId, string oldPassword, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 4)
                return new AuthResult { IsSuccess = false, ErrorMessage = "Новый пароль должен содержать минимум 4 символа." };

            using (var conn = new MySqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                var user = await conn.QueryFirstOrDefaultAsync<UserDbRecord>(
                    "SELECT id AS Id, password_hash AS PasswordHash, salt AS Salt FROM users WHERE id = @Id;",
                    new { Id = userId }
                    );

                if (user == null)
                    return new AuthResult { IsSuccess = false, ErrorMessage = "Пользователь не найден." };

                if (!PasswordHelper.VerifyPassword(oldPassword, user.PasswordHash, user.Salt))
                    return new AuthResult { IsSuccess = false, ErrorMessage = "Старый пароль введён неверно." };

                string newSalt = PasswordHelper.GenerateSalt();
                string newHash = PasswordHelper.HashPassword(newPassword, newSalt);

                await conn.ExecuteAsync(
                    "UPDATE users SET password_hash = @Hash, salt = @Salt WHERE id = @Id;",
                    new { Hash = newHash, Salt = newSalt, Id = userId }
                    );

                return new AuthResult { IsSuccess = true, ErrorMessage = "Пароль успешно изменён!" };
            }
        }
    }
}