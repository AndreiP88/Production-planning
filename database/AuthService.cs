using Dapper;
using data;
using MySqlConnector;
using System;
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
        /// Проверяет, есть ли в базе хоть один пользователь (True = база пустая, создаем первого админа)
        /// </summary>
        public async Task<bool> IsFirstUserSetupAsync()
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                int count = await conn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM users;");
                return count == 0;
            }
        }
        /// <summary>
        /// Регистрация нового пользователя (первый пользователь создается как суперадмин без привязки к сотруднику)
        /// </summary>
        public async Task<AuthResult> RegisterUserAsync(string login, string password, ulong? employeeId)
        {
            login = login?.Trim();
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                return new AuthResult { IsSuccess = false, ErrorMessage = "Логин и пароль не могут быть пустыми." };

            using (var conn = new MySqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                int totalUsers = await conn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM users;");
                bool isFirstUser = (totalUsers == 0);

                // Если это НЕ первый пользователь, привязка к сотруднику обязательна
                if (!isFirstUser && (!employeeId.HasValue || employeeId.Value == 0))
                    return new AuthResult { IsSuccess = false, ErrorMessage = "Выберите сотрудника из списка для привязки учётной записи." };

                int loginExists = await conn.ExecuteScalarAsync<int>(
                    "SELECT COUNT(1) FROM users WHERE LOWER(login) = LOWER(@Login);", new { Login = login });
                if (loginExists > 0)
                    return new AuthResult { IsSuccess = false, ErrorMessage = "Пользователь с таким логином уже существует." };

                if (!isFirstUser && employeeId.HasValue)
                {
                    int empExists = await conn.ExecuteScalarAsync<int>(
                        "SELECT COUNT(1) FROM users WHERE employee_id = @EmpId;", new { EmpId = employeeId.Value });
                    if (empExists > 0)
                        return new AuthResult { IsSuccess = false, ErrorMessage = "Этот сотрудник уже привязан к другой учётной записи." };
                }

                string initialStatus = isFirstUser ? "active" : "pending";
                string salt = PasswordHelper.GenerateSalt();
                string hash = PasswordHelper.HashPassword(password, salt);

                const string insertSql = @"
                    INSERT INTO users (login, password_hash, salt, employee_id, account_status, is_superadmin)
                    VALUES (@Login, @Hash, @Salt, @EmpId, @Status, @IsSuperAdmin);";

                int rows = await conn.ExecuteAsync(insertSql, new
                {
                    Login = login,
                    Hash = hash,
                    Salt = salt,
                    EmpId = isFirstUser ? (object)DBNull.Value : employeeId.Value,
                    Status = initialStatus,
                    IsSuperAdmin = isFirstUser ? 1 : 0
                });

                if (rows > 0)
                {
                    string msg = isFirstUser
                        ? "Учётная запись системного администратора создана! Теперь вы можете войти с полным доступом."
                        : "Заявка на регистрацию отправлена! Дождитесь подтверждения Начальником или Диспетчером.";

                    return new AuthResult { IsSuccess = true, ErrorMessage = msg };
                }

                return new AuthResult { IsSuccess = false, ErrorMessage = "Не удалось сохранить учётную запись в БД." };
            }
        }

        /// <summary>
        /// Авторизация пользователя по логину и паролю с опцией запоминания на ПК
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
                    u.is_superadmin AS IsSuperAdmin,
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

                if (!PasswordHelper.VerifyPassword(password, user.PasswordHash, user.Salt))
                    return new AuthResult { IsSuccess = false, ErrorMessage = "Неверный логин или пароль." };

                if (user.AccountStatus == "pending")
                    return new AuthResult { IsSuccess = false, ErrorMessage = "Ваша учётная запись ещё не подтверждена администратором (ожидает модерации)." };

                if (user.AccountStatus == "blocked")
                    return new AuthResult { IsSuccess = false, ErrorMessage = "Ваша учётная запись заблокирована." };

                // Для обычных пользователей (не суперадминов) проверяем привязку к сотруднику и статус работы
                if (!user.IsSuperAdmin)
                {
                    if (!user.EmployeeId.HasValue)
                        return new AuthResult { IsSuccess = false, ErrorMessage = "Учётная запись не привязана ни к одному сотруднику. Обратитесь к диспетчеру." };

                    int isEmployed = await conn.ExecuteScalarAsync<int>(@"
                        SELECT COUNT(1) FROM employment_periods 
                        WHERE employee_id = @EmpId AND hire_date <= CURDATE() 
                          AND (fire_date IS NULL OR fire_date >= CURDATE());",
                        new { EmpId = user.EmployeeId.Value });

                    if (isEmployed == 0)
                        return new AuthResult { IsSuccess = false, ErrorMessage = "Сотрудник, привязанный к этой учётной записи, числится уволенным." };
                }

                await conn.ExecuteAsync("UPDATE users SET last_login_at = NOW() WHERE id = @Id;", new { Id = user.Id });

                // Запускаем сессию
                UserSession.StartSession(user.Id, user.Login, user.EmployeeId, user.EmployeeFullName, user.SystemRole, user.IsSuperAdmin);

                // Сохраняем или очищаем токен автовхода на ПК
                if (rememberMe)
                {
                    string rawToken = PasswordHelper.GenerateSalt();
                    string tokenHash = PasswordHelper.HashPassword(rawToken, user.Salt);

                    await conn.ExecuteAsync(@"
                        UPDATE users 
                        SET remember_token_hash = @TokenHash, 
                            remember_expires_at = DATE_ADD(NOW(), INTERVAL 30 DAY) 
                        WHERE id = @Id;",
                        new { TokenHash = tokenHash, Id = user.Id });

                    LocalSessionStorage.SaveSession(user.Login, rawToken);
                }
                else
                {
                    LocalSessionStorage.ClearSession();
                    await conn.ExecuteAsync(
                        "UPDATE users SET remember_token_hash = NULL, remember_expires_at = NULL WHERE id = @Id;",
                        new { Id = user.Id });
                }

                return new AuthResult { IsSuccess = true };
            }
        }
        /// <summary>
        /// Попытка автоматического входа по сохранённому токену при запуске программы
        /// </summary>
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
                    u.is_superadmin AS IsSuperAdmin,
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
                var user = await conn.QueryFirstOrDefaultAsync<UserDbRecord>(sql, new { Login = saved.Value.Login });

                if (user == null || user.AccountStatus != "active")
                {
                    LocalSessionStorage.ClearSession();
                    return false;
                }

                if (string.IsNullOrEmpty(user.RememberTokenHash) || !PasswordHelper.VerifyPassword(saved.Value.RawToken, user.RememberTokenHash, user.Salt))
                {
                    LocalSessionStorage.ClearSession();
                    return false;
                }

                if (!user.IsSuperAdmin)
                {
                    if (!user.EmployeeId.HasValue)
                    {
                        LocalSessionStorage.ClearSession();
                        return false;
                    }

                    int isEmployed = await conn.ExecuteScalarAsync<int>(@"
                        SELECT COUNT(1) FROM employment_periods 
                        WHERE employee_id = @EmpId AND hire_date <= CURDATE() 
                          AND (fire_date IS NULL OR fire_date >= CURDATE());",
                        new { EmpId = user.EmployeeId.Value });

                    if (isEmployed == 0)
                    {
                        LocalSessionStorage.ClearSession();
                        return false;
                    }
                }

                await conn.ExecuteAsync("UPDATE users SET last_login_at = NOW() WHERE id = @Id;", new { Id = user.Id });
                UserSession.StartSession(user.Id, user.Login, user.EmployeeId, user.EmployeeFullName, user.SystemRole, user.IsSuperAdmin);
                return true;
            }
        }

        // 3. Метод полного выхода (с очисткой запомненного входа):
        /// 
        /// Выход из учётной записи с очисткой локального токена
        /// 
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

        public async Task<List<string>> GetAllowedTabsForCurrentUserAsync()
        {
            // Суперадмин видит все вкладки без ограничений
            if (UserSession.IsSuperAdmin)
            {
                return new List<string> { "tabPage3", "tabPage4", "tabPage5", "tabPage6", "tabPage7", "tabPage8", "tabPage9" };
            }

            string currentRole = !UserSession.IsAuthenticated ? "guest" : UserSession.SystemRole;

            const string sql = @"
                SELECT tab_name 
                FROM role_tab_permissions 
                WHERE role_code = @RoleCode AND is_allowed = 1;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                var result = await conn.QueryAsync<string>(sql, new { RoleCode = currentRole });
                return result.ToList();
            }
        }

        /// <summary>
        /// Загружает список всех учётных записей для таблицы модерации (заявки на подтверждение — первыми)
        /// </summary>
        public async Task<List<UserManagementItemModel>> GetAllUsersForModerationAsync()
        {
            const string sql = @"
                SELECT 
                    u.id AS Id,
                    u.login AS Login,
                    u.employee_id AS EmployeeId,
                    e.full_name AS EmployeeFullName,
                    p.name AS PositionName,
                    COALESCE(p.system_role, 'worker') AS SystemRole,
                    u.account_status AS AccountStatus,
                    u.is_superadmin AS IsSuperAdmin,
                    u.created_at AS CreatedAt,
                    u.last_login_at AS LastLoginAt
                FROM users u
                LEFT JOIN employees e ON u.employee_id = e.id
                LEFT JOIN employee_position_assignments epa ON epa.id = (
                    SELECT id FROM employee_position_assignments 
                    WHERE employee_id = e.id AND valid_from <= CURDATE() 
                    ORDER BY valid_from DESC, id DESC LIMIT 1
                )
                LEFT JOIN positions p ON epa.position_id = p.id
                ORDER BY 
                    CASE u.account_status 
                        WHEN 'pending' THEN 1 
                        WHEN 'active' THEN 2 
                        ELSE 3 
                    END ASC,
                    u.created_at DESC;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                var result = await conn.QueryAsync<UserManagementItemModel>(sql);
                return result.ToList();
            }
        }

        /// <summary>
        /// Изменяет статус учётной записи ('active' или 'blocked'). При блокировке сбрасывает токен автовхода.
        /// </summary>
        public async Task<bool> SetUserAccountStatusAsync(ulong targetUserId, string newStatus)
        {
            string sql = newStatus == "blocked"
                ? "UPDATE users SET account_status = @Status, remember_token_hash = NULL, remember_expires_at = NULL WHERE id = @Id;"
                : "UPDATE users SET account_status = @Status WHERE id = @Id;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                int rows = await conn.ExecuteAsync(sql, new { Status = newStatus, Id = targetUserId });
                return rows > 0;
            }
        }

        /// <summary>
        /// Принудительный сброс пароля администратором (без проверки старого пароля)
        /// </summary>
        public async Task<bool> AdminResetPasswordAsync(ulong targetUserId, string newPassword)
        {
            string newSalt = PasswordHelper.GenerateSalt();
            string newHash = PasswordHelper.HashPassword(newPassword, newSalt);

            const string sql = @"
                UPDATE users 
                SET password_hash = @Hash, 
                    salt = @Salt,
                    remember_token_hash = NULL,
                    remember_expires_at = NULL
                WHERE id = @Id;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                int rows = await conn.ExecuteAsync(sql, new { Hash = newHash, Salt = newSalt, Id = targetUserId });
                return rows > 0;
            }
        }

        /// <summary>
        /// Удаление учётной записи
        /// </summary>
        public async Task<bool> DeleteUserAccountAsync(ulong targetUserId)
        {
            const string sql = "DELETE FROM users WHERE id = @Id AND is_superadmin = 0;";
            using (var conn = new MySqlConnection(_connectionString))
            {
                int rows = await conn.ExecuteAsync(sql, new { Id = targetUserId });
                return rows > 0;
            }
        }

        /// <summary>
        /// Загружает матрицу прав доступа к вкладкам по всем ролям
        /// </summary>
        public async Task<List<TabPermissionMatrixRow>> GetTabPermissionsMatrixAsync()
        {
            const string sql = @"
                SELECT 
                    tab_name AS TabName,
                    MAX(tab_title) AS TabTitle,
                    MAX(CASE WHEN role_code = 'guest' THEN is_allowed ELSE 0 END) AS GuestAllowed,
                    MAX(CASE WHEN role_code = 'worker' THEN is_allowed ELSE 0 END) AS WorkerAllowed,
                    MAX(CASE WHEN role_code = 'master' THEN is_allowed ELSE 0 END) AS MasterAllowed,
                    MAX(CASE WHEN role_code = 'chief' THEN is_allowed ELSE 0 END) AS ChiefAllowed
                FROM role_tab_permissions
                GROUP BY tab_name
                ORDER BY MIN(id) ASC;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                var result = await conn.QueryAsync<TabPermissionMatrixRow>(sql);
                return result.ToList();
            }
        }

        /// <summary>
        /// Обновляет разрешение конкретной роли на доступ к конкретной вкладке
        /// </summary>
        public async Task<bool> UpdateTabPermissionAsync(string roleCode, string tabName, bool isAllowed)
        {
            const string sql = @"
                UPDATE role_tab_permissions 
                SET is_allowed = @IsAllowed 
                WHERE role_code = @RoleCode AND tab_name = @TabName;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                int rows = await conn.ExecuteAsync(sql, new
                {
                    RoleCode = roleCode,
                    TabName = tabName,
                    IsAllowed = isAllowed ? 1 : 0
                });
                return rows > 0;
            }
        }

        /// <summary>
        /// Загружает подробную информацию о профиле текущего пользователя
        /// </summary>
        public async Task<UserProfileDetailsModel> GetUserProfileAsync(ulong userId)
        {
            const string sql = @"
                SELECT 
                    u.id AS UserId,
                    u.login AS Login,
                    u.employee_id AS EmployeeId,
                    e.full_name AS EmployeeFullName,
                    p.name AS PositionName,
                    COALESCE(p.system_role, 'worker') AS SystemRole,
                    u.is_superadmin AS IsSuperAdmin,
                    u.created_at AS CreatedAt,
                    u.last_login_at AS LastLoginAt,
                    u.telegram_chat_id AS TelegramChatId,
                    u.telegram_username AS TelegramUsername,
                    u.telegram_link_code AS TelegramLinkCode,
                    u.telegram_link_expires_at AS TelegramLinkExpiresAt
                FROM users u
                LEFT JOIN employees e ON u.employee_id = e.id
                LEFT JOIN employee_position_assignments epa ON epa.id = (
                    SELECT id FROM employee_position_assignments 
                    WHERE employee_id = e.id AND valid_from <= CURDATE() 
                    ORDER BY valid_from DESC, id DESC LIMIT 1
                )
                LEFT JOIN positions p ON epa.position_id = p.id
                WHERE u.id = @UserId
                LIMIT 1;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                return await conn.QueryFirstOrDefaultAsync<UserProfileDetailsModel>(sql, new { UserId = userId });
            }
        }

        /// <summary>
        /// Возвращает список сотрудников для смены привязки (текущий привязанный + все свободные действующие)
        /// </summary>
        public async Task<List<EmployeeComboItem>> GetAvailableEmployeesForProfileAsync(ulong? currentEmployeeId)
        {
            const string sql = @"
                SELECT e.id AS Id, e.full_name AS FullName
                FROM employees e
                WHERE (
                    EXISTS (
                        SELECT 1 FROM employment_periods ep 
                        WHERE ep.employee_id = e.id 
                          AND ep.hire_date <= CURDATE() 
                          AND (ep.fire_date IS NULL OR ep.fire_date >= CURDATE())
                    )
                    AND NOT EXISTS (
                        SELECT 1 FROM users u WHERE u.employee_id = e.id
                    )
                )
                OR e.id = @CurrentEmpId
                ORDER BY e.full_name ASC;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                var list = (await conn.QueryAsync<EmployeeComboItem>(sql, new { CurrentEmpId = currentEmployeeId ?? 0 })).ToList();
                // Добавляем пустой пункт сверху для возможности отвязать сотрудника (например, для суперадмина)
                list.Insert(0, new EmployeeComboItem { Id = 0, FullName = "— Не привязан —" });
                return list;
            }
        }

        /// <summary>
        /// Изменяет привязанного сотрудника для учётной записи и сразу обновляет текущую сессию UserSession
        /// </summary>
        public async Task<AuthResult> UpdateLinkedEmployeeAsync(ulong userId, ulong? newEmployeeId)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                if (newEmployeeId.HasValue && newEmployeeId.Value > 0)
                {
                    int taken = await conn.ExecuteScalarAsync<int>(
                        "SELECT COUNT(1) FROM users WHERE employee_id = @EmpId AND id != @UserId;",
                        new { EmpId = newEmployeeId.Value, UserId = userId });

                    if (taken > 0)
                        return new AuthResult { IsSuccess = false, ErrorMessage = "Этот сотрудник уже привязан к другой учётной записи." };
                }

                await conn.ExecuteAsync(
                    "UPDATE users SET employee_id = @EmpId WHERE id = @UserId;",
                    new { EmpId = (newEmployeeId.HasValue && newEmployeeId.Value > 0) ? (object)newEmployeeId.Value : DBNull.Value, UserId = userId });

                // Перечитываем обновлённый профиль и перезапускаем сессию, чтобы права и ФИО в шапке обновились мгновенно
                var updatedProfile = await GetUserProfileAsync(userId);
                if (updatedProfile != null)
                {
                    UserSession.StartSession(
                        updatedProfile.UserId,
                        updatedProfile.Login,
                        updatedProfile.EmployeeId,
                        updatedProfile.EmployeeFullName,
                        updatedProfile.SystemRole,
                        updatedProfile.IsSuperAdmin
                    );
                }

                return new AuthResult { IsSuccess = true };
            }
        }

        /// <summary>
        /// Генерирует одноразовый 6-значный код для привязки Telegram-бота (действует 15 минут)
        /// </summary>
        public async Task<string> GenerateTelegramLinkCodeAsync(ulong userId)
        {
            string code = new Random().Next(100000, 999999).ToString();

            const string sql = @"
                UPDATE users 
                SET telegram_link_code = @Code, 
                    telegram_link_expires_at = DATE_ADD(NOW(), INTERVAL 15 MINUTE) 
                WHERE id = @UserId;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                await conn.ExecuteAsync(sql, new { Code = code, UserId = userId });
                return code;
            }
        }

        /// <summary>
        /// Отвязывает Telegram от учётной записи
        /// </summary>
        public async Task UnlinkTelegramAsync(ulong userId)
        {
            const string sql = @"
                UPDATE users 
                SET telegram_chat_id = NULL, 
                    telegram_username = NULL, 
                    telegram_link_code = NULL, 
                    telegram_link_expires_at = NULL 
                WHERE id = @UserId;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                await conn.ExecuteAsync(sql, new { UserId = userId });
            }
        }

        /// <summary>
        /// Загружает личный график смен сотрудника на ближайшие N дней с учётом отсутствий и утверждённых переводов
        /// </summary>
        public async Task<List<MyUpcomingShiftModel>> GetEmployeeUpcomingShiftsAsync(ulong employeeId, int daysCount = 14)
        {
            const string sql = @"
                WITH RECURSIVE dates AS (
                    SELECT CURDATE() AS dt
                    UNION ALL
                    SELECT dt + INTERVAL 1 DAY FROM dates WHERE dt < DATE_ADD(CURDATE(), INTERVAL @Days DAY)
                )
                SELECT 
                    d.dt AS ShiftDate,
                    COALESCE(sd_ovr.name, sd_plan.name, 'Выходной') AS ShiftName,
                    COALESCE(sd_ovr.start_time, sd_plan.start_time, TIME('00:00:00')) AS TimeStart,
                    COALESCE(sd_ovr.end_time, sd_plan.end_time, TIME('00:00:00')) AS TimeEnd,
                    COALESCE(eq_ovr.name, eq_plan.name, '—') AS EquipmentName,
                    CASE 
                        WHEN abt.name IS NOT NULL THEN CONCAT('❌ ', abt.name)
                        WHEN ovr_can.id IS NOT NULL THEN '🚫 Смена отменена'
                        WHEN ovr_work.id IS NOT NULL AND sd_plan.id IS NULL THEN '✅ Дополнительная смена'
                        WHEN ovr_work.id IS NOT NULL THEN '➡️ Перевод / Замена'
                        WHEN sd_plan.id IS NOT NULL THEN '✅ По графику'
                        ELSE 'Выходной'
                    END AS StatusText,
                    CASE 
                        WHEN abt.name IS NULL AND ovr_can.id IS NULL AND (ovr_work.id IS NOT NULL OR sd_plan.id IS NOT NULL) THEN 1 
                        ELSE 0 
                    END AS IsWorking
                FROM dates d
                -- Плановый график
                LEFT JOIN employee_schedule_assignments esa ON esa.id = (
                    SELECT id FROM employee_schedule_assignments 
                    WHERE employee_id = @EmpId AND valid_from <= d.dt 
                    ORDER BY valid_from DESC, id DESC LIMIT 1
                )
                LEFT JOIN schedule_templates st ON esa.template_id = st.id
                LEFT JOIN schedule_cycles sc ON st.cycle_id = sc.id
                LEFT JOIN schedule_cycle_items sci ON sci.cycle_id = sc.id 
                    AND sci.day_number = (((DATEDIFF(d.dt, st.base_date) % sc.cycle_length) + sc.cycle_length) % sc.cycle_length + 1)
                LEFT JOIN shift_definitions sd_plan ON sci.shift_id = sd_plan.id
                LEFT JOIN employee_equipment_assignments eea ON eea.id = (
                    SELECT id FROM employee_equipment_assignments 
                    WHERE employee_id = @EmpId AND valid_from <= d.dt 
                    ORDER BY valid_from DESC, id DESC LIMIT 1
                )
                LEFT JOIN equipment eq_plan ON eea.equipment_id = eq_plan.id
                -- Отсутствия
                LEFT JOIN absences a ON a.id = (
                    SELECT id FROM absences 
                    WHERE employee_id = @EmpId AND d.dt >= start_date AND (end_date IS NULL OR d.dt <= end_date) 
                    LIMIT 1
                )
                LEFT JOIN absence_types abt ON a.type_id = abt.id
                -- Утверждённая отмена
                LEFT JOIN schedule_overrides ovr_can ON ovr_can.id = (
                    SELECT id FROM schedule_overrides 
                    WHERE employee_id = @EmpId AND override_date = d.dt AND status = 2 AND is_cancellation = 1 
                    LIMIT 1
                )
                -- Утверждённое назначение или перевод
                LEFT JOIN schedule_overrides ovr_work ON ovr_work.id = (
                    SELECT id FROM schedule_overrides 
                    WHERE employee_id = @EmpId AND override_date = d.dt AND status = 2 AND is_cancellation = 0 
                    ORDER BY id DESC LIMIT 1
                )
                LEFT JOIN shift_definitions sd_ovr ON ovr_work.shift_id = sd_ovr.id
                LEFT JOIN equipment eq_ovr ON ovr_work.equipment_id = eq_ovr.id
                ORDER BY d.dt ASC;";

            using (var conn = new MySqlConnection(_connectionString))
            {
                var result = await conn.QueryAsync<MyUpcomingShiftModel>(sql, new { EmpId = employeeId, Days = daysCount });
                return result.ToList();
            }
        }

    }
}