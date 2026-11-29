using System.Collections.Generic;

namespace data
{
    public class PositionModel
    {
        public ulong Id { get; set; }
        public string Name { get; set; }

        // Хранит значение из БД: "worker", "master", "chief"
        public string SystemRole { get; set; }

        public bool IsActive { get; set; }
        public string Description { get; set; }
        public string DisplayText => $"{Name}";

        // Словарь для перевода системных ролей в понятный интерфейс
        public static readonly Dictionary<string, string> RoleDisplayNames = new Dictionary<string, string>
        {
            { "worker", "Рабочий (Исполнитель)" },
            { "master", "Мастер (Руководитель смены)" },
            { "chief",  "Начальник / Диспетчер (Полный доступ)" }
        };

        // Свойство для вывода в таблицу
        public string SystemRoleDisplay =>
            !string.IsNullOrEmpty(SystemRole) && RoleDisplayNames.ContainsKey(SystemRole)
                ? RoleDisplayNames[SystemRole]
                : SystemRole;
    }
}
