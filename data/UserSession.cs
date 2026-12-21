namespace data
{
    public static class UserSession
    {
        public static ulong UserId { get; private set; }
        public static string Login { get; private set; }
        public static ulong? EmployeeId { get; private set; }
        public static string EmployeeFullName { get; private set; }
        public static string SystemRole { get; private set; }

        // True, если пользователь вошел под своей учеткой; False — гостевой режим
        public static bool IsAuthenticated => UserId > 0;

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

        // Проверка ролей (в гостевом режиме права на изменения отключены)
        public static bool IsChief => IsAuthenticated && SystemRole == "chief";
        public static bool IsMaster => IsAuthenticated && SystemRole == "master";
        public static bool IsWorker => !IsAuthenticated || SystemRole == "worker";

        public static bool CanAssignStaff => IsChief || IsMaster;
        public static int DefaultOverrideStatus => IsChief ? 2 : 1;
    }
}
