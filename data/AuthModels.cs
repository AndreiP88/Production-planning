using System;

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
    public class UserManagementItemModel
    {
        public ulong Id { get; set; }
        public string Login { get; set; }
        public ulong? EmployeeId { get; set; }
        public string EmployeeFullName { get; set; }
        public string PositionName { get; set; }
        public string SystemRole { get; set; }
        public string AccountStatus { get; set; } // 'pending', 'active', 'blocked'
        public bool IsSuperAdmin { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }

        public string EmployeeDisplay => IsSuperAdmin
            ? "Системный администратор (без привязки)"
            : (string.IsNullOrEmpty(EmployeeFullName) ? "— Не привязан —" : EmployeeFullName);

        public string RoleDisplay
        {
            get
            {
                if (IsSuperAdmin) return "Суперадмин";
                switch (SystemRole)
                {
                    case "chief": return "Начальник / Диспетчер";
                    case "master": return "Заместитель начальника / Мастер";
                    default: return "Сотрудник (просмотр)";
                }
            }
        }

        public string StatusDisplay
        {
            get
            {
                switch (AccountStatus)
                {
                    case "pending": return "⏳ Ожидает подтверждения";
                    case "active": return "✅ Активен";
                    case "blocked": return "🚫 Заблокирован";
                    default: return AccountStatus;
                }
            }
        }
    }
    public class TabPermissionMatrixRow
    {
        public string TabName { get; set; }     // "tabPage3" .. "tabPage9"
        public string TabTitle { get; set; }    // "Отсутствия", "Сотрудники" ...
        public bool GuestAllowed { get; set; }
        public bool WorkerAllowed { get; set; }
        public bool MasterAllowed { get; set; }
        public bool ChiefAllowed { get; set; }
    }
    public class DraftOverrideItemModel
    {
        public ulong Id { get; set; }
        public DateTime OverrideDate { get; set; }
        public string ShiftName { get; set; }
        public string EmployeeFullName { get; set; }
        public string EquipmentName { get; set; }
        public string ActionTypeDisplay { get; set; } // Перевод, доп. смена, отмена и т.д.
        public string Comment { get; set; }
        public string CreatedByName { get; set; }     // Кто создал заявку (если поле есть в БД)
    }

    public class UserProfileDetailsModel
    {
        public ulong UserId { get; set; }
        public string Login { get; set; }
        public ulong? EmployeeId { get; set; }
        public string EmployeeFullName { get; set; }
        public string PositionName { get; set; }
        public string SystemRole { get; set; }
        public bool IsSuperAdmin { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public long? TelegramChatId { get; set; }
        public string TelegramUsername { get; set; }
        public string TelegramLinkCode { get; set; }
        public DateTime? TelegramLinkExpiresAt { get; set; }
    }

    public class MyUpcomingShiftModel
    {
        public DateTime ShiftDate { get; set; }
        public string ShiftName { get; set; }
        public TimeSpan TimeStart { get; set; }
        public TimeSpan TimeEnd { get; set; }
        public string EquipmentName { get; set; }
        public string StatusText { get; set; }
        public bool IsWorking { get; set; }
    }
    public class EmployeeComboItem
    {
        public ulong Id { get; set; }
        public string FullName { get; set; }
    }

}
