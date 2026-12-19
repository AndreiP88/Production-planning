namespace data
{
    internal class UserSession
    {
        public static ulong UserId { get; private set; }
        public static string Login { get; private set; }
        public static ulong? EmployeeId { get; private set; }
        public static string EmployeeFullName { get; private set; }

        // "worker", "master", "chief"
        public static string SystemRole { get; private set; }

        public static void StartSession(ulong userId, string login, ulong? employeeId, string fullName, string role)
        {
            UserId = userId;
            Login = login;
            EmployeeId = employeeId;
            EmployeeFullName = fullName ?? login;
            SystemRole = string.IsNullOrEmpty(role) ? "worker" : role.ToLower();
        }

        public static void Clear()
        {
            UserId = 0;
            Login = null;
            EmployeeId = null;
            EmployeeFullName = null;
            SystemRole = null;
        }

        // Удобные свойства для проверки прав в интерфейсе
        public static bool IsChief => SystemRole == "chief";
        public static bool IsMaster => SystemRole == "master";
        public static bool IsWorker => SystemRole == "worker";

        // Может ли назначать людей на смены (Мастер и Начальник/Диспетчер)
        public static bool CanAssignStaff => IsChief || IsMaster;

        // Какой статус ставить при создании назначения (2 = Утверждено сразу, 1 = Черновик)
        public static int DefaultOverrideStatus => IsChief ? 2 : 1;
    }
}
