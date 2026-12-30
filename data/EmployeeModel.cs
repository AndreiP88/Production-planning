using System;
using System.Collections.Generic;

namespace data
{
    public class ActiveEmployeeRow
    {
        // Системный идентификатор (индекс)
        public ulong Id { get; set; }

        // Полные Фамилия Имя Отчество
        public string FullName { get; set; } = string.Empty;

        // Фамилия и инициалы (например, Иванов И.И.)
        public string ShortName { get; set; } = string.Empty;
    }


    /// <summary>
    /// Модель для общего списка сотрудников (Краткая сводка)
    /// </summary>
    public class EmployeeShortRow
    {
        public ulong Id { get; set; }
        public string FullName { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Patronymic { get; set; }
        public int IsActive { get; set; }
        //public string CurrentStatus => IsActive == 1 ? "Работает" : "Уволен";     // "Работает" или "Уволен"
        public string CurrentStatus => IsActive == 1 ? "Работает" + (CurrentAbsence != null ? " " + CurrentAbsence : "") : "Уволен";     // "Работает" или "Уволен"
        public string CurrentAbsence { get; set; }
        public string AbsenceColor { get; set; }
        public ulong CurrentPositionID { get; set; }
        public string CurrentPosition { get; set; }   // На текущую дату
        public string CurrentSchedule { get; set; }   // На текущую дату
        public string CurrentEquipment { get; set; }  // Закрепленный станок
        public string CurrentWorkArea { get; set; }   // Авто-вычисляемый участок
        public string PrimaryPhone { get; set; }      // Основной телефон для связи
    }

    /// <summary>
    /// Элемент масштабируемого списка контактов
    /// </summary>
    public class EmployeeContactDto
    {
        public ulong Id { get; set; }
        public uint ContactTypeId { get; set; }
        public string ContactTypeCode { get; set; } // 'phone', 'email', 'telegram'
        public string ContactTypeName { get; set; } // 'Телефон', 'Эл. почта'
        public string ContactValue { get; set; }
    }

    /// <summary>
    /// Максимально полная карточка одного сотрудника со всеми текущими вехами
    /// </summary>
    public class EmployeeFullCard
    {
        // Базовые данные сотрудника
        public ulong Id { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Patronymic { get; set; }
        public string FullName { get; set; }

        // Текущий период найма (из employment_periods)
        public ulong? CurrentPeriodId { get; set; }
        public DateTime HireDate { get; set; }
        public DateTime? FireDate { get; set; }

        // Текущая должность (из employee_position_assignments)
        public ulong? CurrentPositionAssignmentId { get; set; }
        public ulong? PositionId { get; set; }
        public string PositionName { get; set; }
        public string SystemRole { get; set; }
        public DateTime? PositionValidFrom { get; set; }

        // Текущий график (из employee_schedule_assignments)
        public ulong? CurrentScheduleAssignmentId { get; set; }
        public ulong? ScheduleTemplateId { get; set; }
        public string ScheduleName { get; set; }
        public DateTime? ScheduleValidFrom { get; set; }

        // Текущее оборудование (из employee_equipment_assignments)
        public ulong? CurrentEquipmentAssignmentId { get; set; }
        public ulong? EquipmentId { get; set; }
        public string EquipmentName { get; set; }
        public DateTime? EquipmentValidFrom { get; set; }

        // Масштабируемая коллекция контактов
        public List<EmployeeContactDto> Contacts { get; set; } = new List<EmployeeContactDto>();
    }
    public class ExternalEmployeeModel
    {
        // Первичный ключ сотрудника во внешней базе данных
        public int id_common_employee { get; set; }

        // Табельный номер (например, 000126)
        public string employee_no { get; set; }

        public string employee_firstname { get; set; }
        public string employee_middlename { get; set; }
        public string employee_lastname { get; set; }

        // Название должности / специальности
        public string employee_speciality_name { get; set; }

        // Удобное свойство, объединяющее ФИО в одну строчку
        public string FullName => $"{employee_lastname} {employee_firstname} {employee_middlename}".Trim();

        // 🌟 Свойство для отображения в Комбобоксе: "Должность | ФИО"
        public string DisplayText => $"[{employee_speciality_name}] — {FullName}";
    }

    public class PeriodUpdateBuffer
    {
        public ulong? AssignmentId { get; set; } // Ключевое поле! ID строки из базы данных
        public ulong EmployeeId { get; set; }
        public DateTime? NewValidFrom { get; set; }

        public bool IsNewAssignment => NewValidFrom.HasValue;
    }
    public class PositionUpdateBuffer
    {
        public ulong? AssignmentId { get; set; } // Ключевое поле! ID строки из базы данных
        public ulong EmployeeId { get; set; }
        public ulong? NewPositionId { get; set; }
        public DateTime? NewValidFrom { get; set; }

        public bool IsNewAssignment => NewPositionId.HasValue || NewValidFrom.HasValue;
    }

    public class ScheduleUpdateBuffer
    {
        public ulong? AssignmentId { get; set; } // Ключевое поле! ID строки из базы данных
        public ulong EmployeeId { get; set; }
        public ulong? NewTemplateId { get; set; }
        public DateTime? NewValidFrom { get; set; }

        public bool IsNewAssignment => NewTemplateId.HasValue && NewValidFrom.HasValue;
    }

    public class EquipmentUpdateBuffer
    {
        public ulong? AssignmentId { get; set; } // Ключевое поле! ID строки из базы данных
        public ulong EmployeeId { get; set; }
        public ulong? NewEquipmentId { get; set; }
        public DateTime? NewValidFrom { get; set; }

        public bool IsNewAssignment => NewEquipmentId.HasValue || NewValidFrom.HasValue;
    }

    /// <summary>
    /// Строка полной истории изменения должностей сотрудника
    /// </summary>
    public class EmployeePositionHistoryRow
    {
        public ulong Id { get; set; }
        public ulong PositionId { get; set; }
        public string PositionName { get; set; }
        public string SystemRole { get; set; }
        public DateTime ValidFrom { get; set; }
    }

    /// <summary>
    /// Строка полной истории изменения графиков работы сотрудника
    /// </summary>
    public class EmployeeScheduleHistoryRow
    {
        public ulong Id { get; set; }
        public ulong TemplateId { get; set; }
        public string TemplateName { get; set; } // Текстовое название графика/бригады
        public DateTime ValidFrom { get; set; }
    }

    /// <summary>
    /// Строка полной истории закрепления оборудования за сотрудником
    /// </summary>
    public class EmployeeEquipmentHistoryRow
    {
        public ulong Id { get; set; }
        public ulong? EquipmentId { get; set; }
        public string EquipmentName { get; set; } // Название станка
        public string WorkAreaName { get; set; }  // Авто-вычисляемое название участка станка
        public DateTime ValidFrom { get; set; }
    }

    /// <summary>
    /// Строка истории найма и увольнений сотрудника
    /// </summary>
    public class EmployeeEmploymentHistoryRow
    {
        public ulong Id { get; set; }
        public DateTime HireDate { get; set; }
        public DateTime? FireDate { get; set; }

        // Полезное текстовое свойство для вывода красивого статуса в таблицу
        public string PeriodStatus => FireDate.HasValue
            ? "Уволен"
            : "Работает в настоящий момент";

        // Вычисляемое свойство для вывода общего стажа за этот конкретный период
        public string DurationText
        {
            get
            {
                DateTime end = FireDate ?? DateTime.Today;
                TimeSpan span = end - HireDate;
                int totalDays = span.Days;

                if (totalDays < 0) return "—";
                return $"{totalDays} дн.";
            }
        }
    }

    /// <summary>
    /// Строка единой ленты кадровых событий сотрудника
    /// </summary>
    public class EmployeeCareerEventRow
    {
        public DateTime EventDate { get; set; }  // Дата события
        public string EventType { get; set; }    // 'Прием', 'Смена должности', 'Увольнение'
        public string Details { get; set; }      // Название должности или пояснение

        // Визуальный anchor-значок для scannability в UI таблице
        public string EventIcon
        {
            get
            {
                switch (EventType)
                {
                    case "Прием":
                        return "📥";
                    case "Назначение":
                        return "📌";
                    case "Увольнение":
                        return "📤";
                    default:
                        return "🔄"; // Для смены должности
                }
            }
        }
    }

    public class AvailableEmployeeRow
    {
        public ulong EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public ulong? OverrideId { get; set; }
        public string CurrentActivity { get; set; }
        public string AdjacentBefore { get; set; }
        public string AdjacentAfter { get; set; }
        public int StatusCode { get; set; }
        public string CurrentStatus { get; set; }
        public string DisplayText => $"{EmployeeName} [{CurrentActivity}]";
    }

    public enum EmployeeShiftStatus
    {
        Absent = 0,         // ❌ Отсутствует (Больничный/Отпуск)
        Busy = 1,           // ⛔ Занят
        AvailableAdjacent = 2, // 🟡 Доступен (смежные смены)
        Available = 3       // 🟢 Полностью доступен
    }

    public enum PlannedEmployeeStatusType
    {
        Active = 0,                 // ✅ В графике (Здоров и готов к работе)
        Absence = 1,                // ❌ Больничный / Отпуск / Законное отсутствие
        Cancelled = 2,              // 🚫 Отмена смены мастером вручную
        Transferred = 3,            // ➡️ Переведен на другое оборудование
        CrossShiftTransferred = 4,  // Перевод в др. смену (утверждено)
        DraftCancelled = 5,         // Черновик отмены
        DraftTransferred = 6,       // Черновик перевода на др. место
        DraftCrossShift = 7         // Черновик перевода в др. смену
    }

    public class EmployeeCalendarDayModel
    {
        public DateTime DayDate { get; set; }
        public int DayNumber { get; set; }

        public string PlanDisplayText { get; set; }       // Плановая смена (с пометкой ➔, если с неё перевели в другую)
        public string ManualOverridesText { get; set; }   // Назначенная смена* или отменена*

        public bool IsDoubleShift { get; set; }           // True, если в день реально отработано 2+ смены (желтый цвет)
        public bool IsShiftChanged { get; set; }          // True, если был перевод или выход в выходной (голубой цвет)
        public bool IsCancelled { get; set; }             // True, если была отмена смены
        public string OverrideInfo { get; set; }          // Подробная подсказка

        public string AbsenceName { get; set; }
        public string AbsenceColor { get; set; }
        public bool IsEmployed { get; set; }
    }



    public class EmployeeOverrideItemModel
    {
        public ulong Id { get; set; }
        public DateTime OverrideDate { get; set; }
        public string ShiftName { get; set; }
        public string EquipmentName { get; set; }
        public int Status { get; set; }           // 0 или 1 — Черновик, 2 — Утверждено
        public bool IsCancellation { get; set; }
        public string ActionTypeDisplay { get; set; } // Готовый тип действия из SQL
        public string Comment { get; set; }

        public string StatusDisplay => Status == 2 ? "✅ Утверждено" : "📝 Черновик";
    }

    public class EmployeeShiftValidationResult
    {
        public string AbsenceName { get; set; }
        public ulong? ActiveShiftId { get; set; }
        public string ActiveShiftName { get; set; }
        public ulong? ActiveEquipId { get; set; }
        public string ActiveEquipName { get; set; }
        public string AdjacentShiftsInfo { get; set; }
    }
    public class ContactTypeModel
    {
        public ulong Id { get; set; }
        public string Code { get; set; }          // Системный код (например, "phone", "address", "birth_date")
        public string Name { get; set; }          // Название поля ("Телефон", "Адрес проживания")
        public string DataType { get; set; }      // "text", "date", "phone", "number"
        public bool IsActive { get; set; }
        public string Description { get; set; }

        public static readonly Dictionary<string, string> DataTypeDisplayNames = new Dictionary<string, string>
        {
            { "text",   "Текст (строка)" },
            { "phone",  "Номер телефона" },
            { "date",   "Дата (календарь)" },
            { "number", "Число" }
        };

        public string DataTypeDisplay =>
            !string.IsNullOrEmpty(DataType) && DataTypeDisplayNames.ContainsKey(DataType)
                ? DataTypeDisplayNames[DataType]
                : DataType;
    }
}
