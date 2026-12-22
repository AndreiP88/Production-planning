namespace data
{
    public class AuthResult
    {
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class EmployeeLookupForRegister
    {
        public ulong Id { get; set; }
        public string FullName { get; set; }
        public string PositionName { get; set; }

        // Красивое отображение в выпадающем списке при регистрации
        public string DisplayText => string.IsNullOrEmpty(PositionName)
            ? FullName
            : $"{FullName} ({PositionName})";
    }

    public class UserDbRecord
    {
        public ulong Id { get; set; }
        public string Login { get; set; }
        public string PasswordHash { get; set; }
        public string Salt { get; set; }
        public string RememberTokenHash { get; set; }
        public ulong? EmployeeId { get; set; }
        public string AccountStatus { get; set; }
        public bool IsSuperAdmin { get; set; }
        public string EmployeeFullName { get; set; }
        public string SystemRole { get; set; }
    }

}
