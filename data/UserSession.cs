namespace data
{
    public static class UserSession
    {
        public static ulong UserId { get; private set; }
        public static string Login { get; private set; }
        public static ulong? EmployeeId { get; private set; }
        public static string EmployeeFullName { get; private set; }
        public static string SystemRole { get; private set; }
        public static bool IsSuperAdmin { get; private set; }

        public static bool IsAuthenticated => UserId > 0;

        public static void StartSession(ulong userId, string login, ulong? employeeId, string fullName, string role, bool isSuperAdmin = false)
        {
            UserId = userId;
            Login = login;
            EmployeeId = employeeId;
            IsSuperAdmin = isSuperAdmin;

            if (isSuperAdmin && string.IsNullOrEmpty(fullName))
            {
                EmployeeFullName = $"{login} (Администратор)";
            }
            else
            {
                EmployeeFullName = fullName ?? login;
            }

            SystemRole = isSuperAdmin ? "chief" : (string.IsNullOrEmpty(role) ? "worker" : role.ToLower());
        }

        public static void Clear()
        {
            UserId = 0;
            Login = null;
            EmployeeId = null;
            EmployeeFullName = null;
            SystemRole = null;
            IsSuperAdmin = false;
        }

        // Системный администратор автоматически получает все права Начальника/Диспетчера
        public static bool IsChief => IsAuthenticated && (IsSuperAdmin || SystemRole == "chief");
        public static bool IsMaster => IsAuthenticated && !IsSuperAdmin && SystemRole == "master";
        public static bool IsWorker => !IsAuthenticated || (!IsSuperAdmin && SystemRole == "worker");

        public static bool CanAssignStaff => IsChief || IsMaster;
        public static int DefaultOverrideStatus => IsChief ? 2 : 1;
    }
}
