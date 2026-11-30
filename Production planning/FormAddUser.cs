using data;
using database;
using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Production_planning
{
    public partial class FormAddUser : MaterialForm
    {
        public ulong SavedUserId { get; private set; }
        private ulong _userID;

        private EmployeeFullCard _employee;

        private List<ExternalEmployeeModel> _externalEmployees;
        private List<PositionModel> _positions;
        private List<EquipmentLookupDto> _equipments;
        private List<ScheduleTemplateModel> _schedules;

        PeriodUpdateBuffer _periodBuffer;
        PositionUpdateBuffer _positionBuffer;
        EquipmentUpdateBuffer _equipmentBuffer;
        ScheduleUpdateBuffer _scheduleBuffer;

        DateTime? _originalPeriodFireDate;
        DateTime _originalPositionDate;
        DateTime _originalEquipmentDate;
        DateTime _originalScheduleDate;

        int? _oldPositionId;
        int? _oldEquipmentId;
        int? _oldScheduleId;

        private readonly bool _edit;

        private bool _isActive;
        private bool _isLoad;
        private bool _isDataLoading = false;

        public FormAddUser(ulong userId = 0)
        {
            InitializeComponent();

            _userID = userId;
            _edit = userId != 0;

            _employee = _employee ?? new EmployeeFullCard();

            materialButton1.Text = _edit ? "Сохранить" : "Добавить";

            //materialButton1.DialogResult = DialogResult.OK;
            materialButton2.DialogResult = DialogResult.Cancel;
        }

        private async void FormAddCycle_Load(object sender, EventArgs e)
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("ru-RU");

            await LoadPositions();
            await LoadEquipments();
            await LoadTemplate();

            await LoadUser();

            await LoadExternalEmployeesToComboBox();
        }
        // Глобальная переменная внутри формы для хранения списка
        private async Task LoadExternalEmployeesToComboBox()
        {
            try
            {
                _isDataLoading = true;

                var param = new ConnectionParameter();
                var externalService = new EmployeeManagementService(param.GetSQLServerConnectionString());

                // Получаем список из MS SQL
                _externalEmployees = await externalService.GetActiveExternalEmployeesAsync();

                // Очищаем и настраиваем комбобокс
                comboBoxExternalStaff.DataSource = null;
                comboBoxExternalStaff.DisplayMember = "DisplayText"; // 🌟 Указываем, какое свойство модели выводить на экран
                comboBoxExternalStaff.ValueMember = "id_common_employee"; // Идентификатор как значение ячейки
                comboBoxExternalStaff.DataSource = _externalEmployees;

                // Сбрасываем выбор по умолчанию, чтобы комбобокс изначально был пустым
                comboBoxExternalStaff.SelectedIndex = -1;
                comboBoxExternalStaff.Enabled = true;
            }
            catch (Exception ex)
            {
                comboBoxExternalStaff.Hint = "Ошибка получения списка сотрудников. База данныйх недоступна";
                comboBoxExternalStaff.Enabled = false;
                //MessageBox.Show($"Ошибка импорта базы сотрудников: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // 🌟 ОТКЛЮЧАЕМ БЛОКИРОВКУ: Список полностью готов, теперь клики пользователя легальны
                _isDataLoading = false;
            }
        }


        private async Task LoadPositions()
        {
            ConnectionParameter parameter = new ConnectionParameter();

            _positions?.Clear();

            PositionService employeeService = new PositionService(parameter.GetMySQLConnectionString());

            try
            {
                _positions = await employeeService.GetPositionsAsync(_edit);

                comboBoxPositions.Items.Clear();

                foreach (PositionModel position in _positions)
                {
                    comboBoxPositions.Items.Add(position.DisplayText);
                }
            }
            catch (Exception ex)
            {
                
            }
        }

        private async Task LoadEquipments()
        {
            ConnectionParameter parameter = new ConnectionParameter();

            _equipments?.Clear();

            WorkAreaService workAreaService = new WorkAreaService(parameter.GetMySQLConnectionString());

            try
            {
                _equipments = await workAreaService.GetEquipmentLookupAsync();

                comboBoxEquipments.Items.Clear();

                foreach (EquipmentLookupDto equipment in _equipments)
                {
                    comboBoxEquipments.Items.Add(equipment.DisplayText);
                }
            }
            catch (Exception ex)
            {

            }
        }

        private async Task LoadTemplate()
        {
            ConnectionParameter parameter = new ConnectionParameter();

            _schedules?.Clear();

            ScheduleTemplateService scheduleTemplate = new ScheduleTemplateService(parameter.GetMySQLConnectionString());

            try
            {
                _schedules = await scheduleTemplate.GetAllTemplatesAsync(ScheduleTargetType.Employee);

                comboBoxTemplates.Items.Clear();

                foreach (ScheduleTemplateModel schedule in _schedules)
                {
                    comboBoxTemplates.Items.Add(schedule.NameWithNextShift);
                }
            }
            catch (Exception ex)
            {

            }
        }

        private async Task LoadUser()
        {
            _isLoad = true;

            if (!_edit)
            {
                _isActive = true;

                dateTimePicker1.Value = DateTime.Now;

                maskedTextBoxPositionDate.Enabled = false;
                maskedTextBoxEquipmentDate.Enabled = false;
                maskedTextBoxTemplateDate.Enabled = false;
                
                buttonCalendarPosition.Enabled = false;
                buttonCalendarEquipmentAssign.Enabled = false;
                buttonCalendarTemplate.Enabled = false;

                buttonPositionAssignNew.Enabled = false;
                buttonEquipmentAssignNew.Enabled = false;
                ButtonTemplateAssignNew.Enabled = false;

                textBoxFirstName.Text = "";
                textBoxLastName.Text = "";
                textBoxMiddleName.Text = "";
            }
            else
            {
                ConnectionParameter parameter = new ConnectionParameter();

                EmployeeManagementService employeeService = new EmployeeManagementService(parameter.GetMySQLConnectionString());

                try
                {
                    _employee = await employeeService.GetEmployeeFullCardAsync((ulong)_userID);

                    _originalPeriodFireDate = _employee.FireDate ?? null;
                    _originalPositionDate = _employee.PositionValidFrom ?? _employee.HireDate;
                    _originalScheduleDate = _employee.ScheduleValidFrom ?? _employee.HireDate;
                    _originalEquipmentDate = _employee.EquipmentValidFrom ?? _employee.HireDate;

                    _oldPositionId = (int?)_employee.PositionId;
                    _oldEquipmentId = (int?)_employee.EquipmentId;
                    _oldScheduleId = (int?)_employee.ScheduleTemplateId;

                    textBoxFirstName.Text = _employee.FirstName;
                    textBoxLastName.Text = _employee.LastName;
                    textBoxMiddleName.Text = _employee.Patronymic;

                    maskedTextBoxPositionDate.Text = _employee.PositionValidFrom?.ToString("dd.MM.yyyy");
                    maskedTextBoxEquipmentDate.Text = _employee.EquipmentValidFrom?.ToString("dd.MM.yyyy");
                    maskedTextBoxTemplateDate.Text = _employee.ScheduleValidFrom?.ToString("dd.MM.yyyy");

                    textBoxDateHire.Text = _employee.HireDate.ToString("dd.MM.yyyy");

                    int positionId = _positions.FindIndex(u => u.Id == _employee.PositionId);
                    int equipmentId = _equipments.FindIndex(u => u.Id == _employee.EquipmentId);
                    int templateID = _schedules.FindIndex(u => u.Id == (int)_employee.ScheduleTemplateId);

                    comboBoxPositions.SelectedIndex = positionId;
                    comboBoxEquipments.SelectedIndex = equipmentId;
                    comboBoxTemplates.SelectedIndex = templateID;

                    comboBoxPositions.Refresh();
                    comboBoxEquipments.Refresh();
                    comboBoxTemplates.Refresh();

                    if (_employee.FireDate != null)
                    {
                        _isActive = false;

                        textBoxDateFire.Visible = true;
                        buttonCalendarFire.Visible = true;
                        buttonFire.Visible = true;
                        buttonFire.Text = "Повторный найм на работу";
                        textBoxDateFire.Text = _employee.FireDate?.ToString("dd.MM.yyyy");
                    }
                    else
                    {
                        _isActive = true;

                        textBoxDateFire.Visible = false;
                        buttonCalendarFire.Visible = false;
                        buttonFire.Visible = true;
                        buttonFire.Text = "Уволить";
                    }

                    EnabledElements(_isActive);

                    _periodBuffer = new PeriodUpdateBuffer
                    {
                        AssignmentId = _employee.CurrentPeriodId, // Передали ID строки!
                        EmployeeId = _employee.Id
                    };

                    _positionBuffer = new PositionUpdateBuffer
                    {
                        AssignmentId = _employee.CurrentPositionAssignmentId, // Передали ID строки!
                        EmployeeId = _employee.Id
                    };

                    _equipmentBuffer = new EquipmentUpdateBuffer
                    {
                        AssignmentId = _employee.CurrentEquipmentAssignmentId, // Передали ID строки!
                        EmployeeId = _employee.Id
                    };

                    _scheduleBuffer = new ScheduleUpdateBuffer
                    {
                        AssignmentId = _employee.CurrentScheduleAssignmentId, // Передали ID строки!
                        EmployeeId = _employee.Id
                    };
                }
                catch (Exception ex)
                {

                }

                _isLoad = false;
            }
        }

        private async Task<bool> SaveEmployee()
        {
            bool result = true;

            ConnectionParameter parameter = new ConnectionParameter();

            try
            {
                _employee.LastName = textBoxLastName.Text;
                _employee.FirstName = textBoxFirstName.Text;
                _employee.Patronymic = textBoxMiddleName.Text;

                _employee.HireDate = Convert.ToDateTime(textBoxDateHire.Text);
                //_employee.FireDate = Convert.ToDateTime(textBoxDateFire.Text);

                if (!_isActive)
                {
                    _employee.FireDate = Convert.ToDateTime(textBoxDateFire.Text);
                }
                else
                {
                    _employee.FireDate = null;
                }

                _employee.PositionId = _positions[comboBoxPositions.SelectedIndex].Id;
                _employee.PositionValidFrom = Convert.ToDateTime(maskedTextBoxPositionDate.Text);

                _employee.EquipmentId = _equipments[comboBoxEquipments.SelectedIndex].Id;
                _employee.EquipmentValidFrom = Convert.ToDateTime(maskedTextBoxEquipmentDate.Text);

                _employee.ScheduleTemplateId = (ulong?)_schedules[comboBoxTemplates.SelectedIndex].Id;
                _employee.ScheduleValidFrom = Convert.ToDateTime(maskedTextBoxTemplateDate.Text);

                

                EmployeeManagementService employeeService = new EmployeeManagementService(parameter.GetMySQLConnectionString());
                
                if (!_edit)
                {
                    //_equipment.WorkAreaId = _areaID;

                    SavedUserId = await employeeService.CreateEmployeeWithAssignmentsAsync(_employee);
                }
                else
                {
                    var (PositionAge, EquipmentAge, ScheduleAge) = await employeeService.GetCurrentAssignmentsAgeAsync(_userID);

                    if (_originalPeriodFireDate != null && _periodBuffer.IsNewAssignment)
                    {
                        _periodBuffer.NewValidFrom = Convert.ToDateTime(textBoxDateHire.Text);

                        if (_originalPeriodFireDate > _periodBuffer.NewValidFrom)
                        {
                            DateTime newDate = DateTime.Now < _originalPeriodFireDate ? _originalPeriodFireDate.Value.AddDays(1) : DateTime.Now;

                            DialogResult dialogResult = MessageBox.Show($"Дата повторного найма не может быть раньше даты увольнения.\nНанять с {newDate.ToString("dd.MM.yyyy")}?", "Внимание", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                            if (dialogResult == DialogResult.Yes)
                            {
                                _periodBuffer.NewValidFrom = newDate;
                            }

                            if (dialogResult == DialogResult.No)
                            {
                                result = false;
                                return false;
                            }
                        }
                    }

                    if (_oldPositionId != (int)_employee.PositionId && !_positionBuffer.NewPositionId.HasValue)
                    {
                        if (PositionAge > 3)
                        {
                            DialogResult dialogResult = MessageBox.Show($"С момента последнего назанение прошло {PositionAge} дня!\n\nОтредактировать актуальную должность (Да)?\nЛибо создать новое назначение с текущей даты (Нет)", "Внимание", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                            if (dialogResult == DialogResult.No)
                            {
                                _scheduleBuffer.NewTemplateId = _employee.PositionId;
                                _scheduleBuffer.NewValidFrom = _employee.PositionValidFrom;
                            }

                            if (dialogResult == DialogResult.Cancel)
                            {
                                result = false;
                                return false;
                            }
                        }
                    }

                    if (_oldEquipmentId != (int)_employee.EquipmentId && !_equipmentBuffer.NewEquipmentId.HasValue)
                    {
                        if (EquipmentAge > 3)
                        {
                            DialogResult dialogResult = MessageBox.Show($"С момента последнего назанение прошло {EquipmentAge} дня!\n\nОтредактировать актуальное закрепление за рабочим местом (Да)?\nЛибо создать новое назначение с текущей даты (Нет)", "Внимание", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                            if (dialogResult == DialogResult.No)
                            {
                                _equipmentBuffer.NewEquipmentId = _employee.EquipmentId;
                                _equipmentBuffer.NewValidFrom = _employee.EquipmentValidFrom;
                            }

                            if (dialogResult == DialogResult.Cancel)
                            {
                                result = false;
                                return false;
                            }
                        }
                    }
                    
                    if (_oldScheduleId != (int)_employee.ScheduleTemplateId && !_scheduleBuffer.NewTemplateId.HasValue)
                    {
                        if (ScheduleAge > 3)
                        {
                            DialogResult dialogResult = MessageBox.Show($"С момента последнего назанение прошло {ScheduleAge} дня!\n\nОтредактировать актуальный график (Да)?\nЛибо создать новое назначение с текущей даты (Нет)", "Внимание", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                            if (dialogResult == DialogResult.No)
                            {
                                _scheduleBuffer.NewTemplateId = _employee.ScheduleTemplateId;
                                _scheduleBuffer.NewValidFrom = _employee.ScheduleValidFrom;
                            }

                            if (dialogResult == DialogResult.Cancel)
                            {
                                result = false;
                                return false;
                            }
                        }
                    }

                    await employeeService.SaveEmployeeFullCardChangesAsync(_employee, _periodBuffer, _positionBuffer, _scheduleBuffer, _equipmentBuffer);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return result;
        }


        

        private async void materialButton1_Click(object sender, EventArgs e)
        {
            if (await SaveEmployee())
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void materialButton2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonCalendar_Click(object sender, EventArgs e)
        {
            // Показываем выпадающий календарь стандартного DateTimePicker
            // Для этого сам datetimePicker1 должен лежать на форме (можно скрыть его)
            // Проверяем существование даты (защита от 32.01.2026, 29.02.2025 и т.д.)
            string input = textBoxDateHire.Text;

            DateTime parsedDate;
            bool isValidDate = DateTime.TryParseExact(input, "dd.MM.yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out parsedDate);

            if (isValidDate)
            {
                dateTimePicker1.Value = parsedDate;
            }

            dateTimePicker1.Focus();

            SendKeys.Send("%{DOWN}");
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            if (!_edit)
            {
                maskedTextBoxPositionDate.Text = dateTimePicker1.Value.ToString("dd.MM.yyyy");
                maskedTextBoxTemplateDate.Text = dateTimePicker1.Value.ToString("dd.MM.yyyy");
                maskedTextBoxEquipmentDate.Text = dateTimePicker1.Value.ToString("dd.MM.yyyy");
            }

            // Записываем дату в нужном формате в MaterialTextBox
            textBoxDateHire.Text = dateTimePicker1.Value.ToString("dd.MM.yyyy");
        }
        private void dateTimePicker1_CloseUp(object sender, EventArgs e)
        {
            // Возвращаем фокус на текстовое поле
            textBoxDateHire.Focus();
        }

        private void textBoxDate_Leave(object sender, EventArgs e)
        {
            string input = textBoxDateHire.Text;

            // Если пользователь ничего не ввел (или ввел только точки маски "__.__.____")
            if (string.IsNullOrWhiteSpace(input) || input == "..")
            {
                textBoxDateHire.SetErrorState(false);
                return;
            }

            // Проверяем существование даты (защита от 32.01.2026, 29.02.2025 и т.д.)
            DateTime parsedDate;
            bool isValidDate = DateTime.TryParseExact(input, "dd.MM.yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out parsedDate);

            if (!isValidDate)
            {
                // Включаем ошибку в стиле Material
                textBoxDateHire.ErrorMessage = "Дата введена неверно";
                textBoxDateHire.SetErrorState(true);
            }
            else
            {
                // Всё ок — сбрасываем ошибку и обновляем скрытый календарь
                textBoxDateHire.SetErrorState(false);
                dateTimePicker1.Value = parsedDate;
            }
        }

        private void materialButton3_Click(object sender, EventArgs e)
        {
            // Показываем выпадающий календарь стандартного DateTimePicker
            // Для этого сам datetimePicker1 должен лежать на форме (можно скрыть его)
            // Проверяем существование даты (защита от 32.01.2026, 29.02.2025 и т.д.)
            string input = textBoxDateFire.Text;

            DateTime parsedDate;
            bool isValidDate = DateTime.TryParseExact(input, "dd.MM.yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out parsedDate);

            if (isValidDate)
            {
                dateTimePicker2.Value = parsedDate;
            }

            dateTimePicker2.Focus();

            SendKeys.Send("%{DOWN}");
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            // Записываем дату в нужном формате в MaterialTextBox
            textBoxDateFire.Text = dateTimePicker2.Value.ToString("dd.MM.yyyy");
        }

        private void dateTimePicker2_CloseUp(object sender, EventArgs e)
        {
            // Возвращаем фокус на текстовое поле
            textBoxDateFire.Focus();
        }

        private void textBoxDateDeComm_Leave(object sender, EventArgs e)
        {
            string input = textBoxDateFire.Text;

            // Если пользователь ничего не ввел (или ввел только точки маски "__.__.____")
            if (string.IsNullOrWhiteSpace(input) || input == "..")
            {
                textBoxDateFire.SetErrorState(false);
                return;
            }

            // Проверяем существование даты (защита от 32.01.2026, 29.02.2025 и т.д.)
            DateTime parsedDate;
            bool isValidDate = DateTime.TryParseExact(input, "dd.MM.yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out parsedDate);

            if (!isValidDate)
            {
                // Включаем ошибку в стиле Material
                textBoxDateFire.ErrorMessage = "Дата введена неверно";
                textBoxDateFire.SetErrorState(true);
            }
            else
            {
                // Всё ок — сбрасываем ошибку и обновляем скрытый календарь
                textBoxDateFire.SetErrorState(false);
                dateTimePicker1.Value = parsedDate;
            }
        }

        private void EnabledElements(bool enabled)
        {
            textBoxDateHire.Enabled = enabled;
            buttonCalendarHire.Enabled = enabled;

            textBoxDateFire.Visible = !enabled;
            buttonCalendarFire.Visible = !enabled;

            comboBoxPositions.Enabled = enabled;
            tableLayoutPanel9.Enabled = enabled;

            comboBoxEquipments.Enabled = enabled;
            tableLayoutPanel7.Enabled = enabled;

            comboBoxTemplates.Enabled = enabled;
            tableLayoutPanel4.Enabled = enabled;
        }

        private void buttonDecommission_Click(object sender, EventArgs e)
        {
            if (_isActive)
            {
                _isActive = false;

                _periodBuffer.NewValidFrom = null;

                buttonFire.Text = "Отмена";

                dateTimePicker2.Value = DateTime.Now;
            }
            else
            {
                _isActive = true;

                if (_originalPeriodFireDate != null)
                {
                    dateTimePicker1.Value = DateTime.Now;

                    _periodBuffer.NewValidFrom = Convert.ToDateTime(textBoxDateHire.Text);

                    buttonFire.Enabled = false;
                    buttonFire.Text = "Повторный найм сотрудника";
                }
                else
                {
                    buttonFire.Text = "Уволить";
                }
            }

            EnabledElements(_isActive);
        }

        private void comboBoxTemplates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_edit && !_isLoad)
            {
                //textBoxDateTemplateStart.Text = DateTime.Now.ToString("dd.MM.yyyy");
            }
        }

        private void comboBoxStaffingMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_edit && !_isLoad)
            {
                //textBoxDateStaffingModeStart.Text = DateTime.Now.ToString("dd.MM.yyyy");
            }
        }

        private async void buttonPositionAssignNew_Click(object sender, EventArgs e)
        {
            FormSelectUserPosition selectForm = new FormSelectUserPosition(_userID);
            selectForm.Owner = this;

            DialogResult result = selectForm.ShowDialog();

            await Task.Delay(100);

            if (result == DialogResult.OK)
            {
                _positionBuffer.NewPositionId = (ulong?)selectForm.SelectedPositionId;
                _positionBuffer.NewValidFrom = selectForm.SelectedDate;

                comboBoxPositions.SelectedIndex = _positions.FindIndex(s => s.Id == (ulong?)selectForm.SelectedPositionId);
                maskedTextBoxPositionDate.Text = selectForm.SelectedDate.ToString("dd.MM.yyyy");

                comboBoxPositions.Refresh();

                comboBoxPositions.Enabled = false;
                maskedTextBoxPositionDate.Enabled = false;
                buttonCalendarPosition.Enabled = false;
            }
        }

        private async void buttonEquipmentAssignNew_Click(object sender, EventArgs e)
        {
            FormSelectUserAssignmentEquip selectForm = new FormSelectUserAssignmentEquip(_userID);
            selectForm.Owner = this;

            DialogResult result = selectForm.ShowDialog();

            await Task.Delay(100);

            if (result == DialogResult.OK)
            {
                _equipmentBuffer.NewEquipmentId = (ulong?)selectForm.SelectedEquipId;
                _equipmentBuffer.NewValidFrom = selectForm.SelectedDate;

                comboBoxEquipments.SelectedIndex = _equipments.FindIndex(s => s.Id == (ulong?)selectForm.SelectedEquipId);
                maskedTextBoxEquipmentDate.Text = selectForm.SelectedDate.ToString("dd.MM.yyyy");

                comboBoxEquipments.Refresh();

                comboBoxEquipments.Enabled = false;
                maskedTextBoxEquipmentDate.Enabled = false;
                buttonCalendarEquipmentAssign.Enabled = false;
            }
        }

        private async void ButtonTemplateAssignNew_Click(object sender, EventArgs e)
        {
            FormSelectUserAssignmentSchedule selectForm = new FormSelectUserAssignmentSchedule(_userID);
            selectForm.Owner = this;

            DialogResult result = selectForm.ShowDialog();

            await Task.Delay(100);

            if (result == DialogResult.OK)
            {
                _scheduleBuffer.NewTemplateId = (ulong?)selectForm.SelectedTemplateId;
                _scheduleBuffer.NewValidFrom = selectForm.SelectedDate;

                comboBoxTemplates.SelectedIndex = _schedules.FindIndex(s => s.Id == selectForm.SelectedTemplateId);
                maskedTextBoxTemplateDate.Text = selectForm.SelectedDate.ToString("dd.MM.yyyy");

                comboBoxTemplates.Refresh();

                comboBoxTemplates.Enabled = false;
                maskedTextBoxTemplateDate.Enabled = false;
                buttonCalendarTemplate.Enabled = false;
            }
        }

        private void comboBoxExternalStaff_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isDataLoading) return;

            // Проверяем, что элемент действительно выбран пользователем
            if (comboBoxExternalStaff.SelectedIndex != -1 && comboBoxExternalStaff.SelectedItem is ExternalEmployeeModel selectedEmp)
            {
                // 🌟 Автоматически заполняем текстовые поля формы данными из полученной модели
                textBoxLastName.Text = selectedEmp.employee_lastname;   // Фамилия
                textBoxFirstName.Text = selectedEmp.employee_firstname; // Имя
                textBoxMiddleName.Text = selectedEmp.employee_middlename; // Отчество
                //textBoxTabNumber.Text = selectedEmp.employee_no;        // Табельный номер
                //textBoxSpeciality.Text = selectedEmp.employee_speciality_name; // Должность

                // Также можно сохранить внешний ID в Tag формы или специальную переменную, 
                // если планируете хранить сквозную связь баз данных
                textBoxLastName.Tag = selectedEmp.id_common_employee;
            }
        }

        private void buttonCalendarPosition_Click(object sender, EventArgs e)
        {
            // Показываем выпадающий календарь стандартного DateTimePicker
            // Для этого сам datetimePicker1 должен лежать на форме (можно скрыть его)
            // Проверяем существование даты (защита от 32.01.2026, 29.02.2025 и т.д.)
            string input = maskedTextBoxPositionDate.Text;

            DateTime parsedDate;
            bool isValidDate = DateTime.TryParseExact(input, "dd.MM.yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out parsedDate);

            if (isValidDate)
            {
                dateTimePositionAssign.Value = parsedDate;
            }

            dateTimePositionAssign.Focus();

            SendKeys.Send("%{DOWN}");
        }

        private void dateTimePositionAssign_ValueChanged(object sender, EventArgs e)
        {
            // Записываем дату в нужном формате в MaterialTextBox
            maskedTextBoxPositionDate.Text = dateTimePositionAssign.Value.ToString("dd.MM.yyyy");
        }

        private void dateTimePositionAssign_CloseUp(object sender, EventArgs e)
        {
            // Возвращаем фокус на текстовое поле
            maskedTextBoxPositionDate.Focus();
        }

        private void buttonCalendarEquipmentAssign_Click(object sender, EventArgs e)
        {
            // Показываем выпадающий календарь стандартного DateTimePicker
            // Для этого сам datetimePicker1 должен лежать на форме (можно скрыть его)
            // Проверяем существование даты (защита от 32.01.2026, 29.02.2025 и т.д.)
            string input = maskedTextBoxEquipmentDate.Text;

            DateTime parsedDate;
            bool isValidDate = DateTime.TryParseExact(input, "dd.MM.yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out parsedDate);

            if (isValidDate)
            {
                dateTimeEquipAssign.Value = parsedDate;
            }

            dateTimeEquipAssign.Focus();

            SendKeys.Send("%{DOWN}");
        }

        private void dateTimeEquipAssign_ValueChanged(object sender, EventArgs e)
        {
            // Записываем дату в нужном формате в MaterialTextBox
            maskedTextBoxEquipmentDate.Text = dateTimeEquipAssign.Value.ToString("dd.MM.yyyy");
        }

        private void dateTimeEquipAssign_CloseUp(object sender, EventArgs e)
        {
            // Возвращаем фокус на текстовое поле
            maskedTextBoxEquipmentDate.Focus();
        }

        private void buttonCalendarTemplate_Click(object sender, EventArgs e)
        {
            // Показываем выпадающий календарь стандартного DateTimePicker
            // Для этого сам datetimePicker1 должен лежать на форме (можно скрыть его)
            // Проверяем существование даты (защита от 32.01.2026, 29.02.2025 и т.д.)
            string input = maskedTextBoxTemplateDate.Text;

            DateTime parsedDate;
            bool isValidDate = DateTime.TryParseExact(input, "dd.MM.yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out parsedDate);

            if (isValidDate)
            {
                dateTimeTemplateAssign.Value = parsedDate;
            }

            dateTimeTemplateAssign.Focus();

            SendKeys.Send("%{DOWN}");
        }

        private void dateTimeTemplateAssign_ValueChanged(object sender, EventArgs e)
        {
            // Записываем дату в нужном формате в MaterialTextBox
            maskedTextBoxTemplateDate.Text = dateTimeTemplateAssign.Value.ToString("dd.MM.yyyy");
        }

        private void dateTimeTemplateAssign_CloseUp(object sender, EventArgs e)
        {
            // Возвращаем фокус на текстовое поле
            maskedTextBoxTemplateDate.Focus();
        }
    }
}
