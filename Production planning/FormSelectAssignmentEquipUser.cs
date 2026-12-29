using data;
using database;
using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Production_planning
{
    public partial class FormSelectAssignmentEquipUser : MaterialForm
    {
        ConnectionParameter parameter = new ConnectionParameter();
        private List<EquipmentLookupDto> _equips;
        private DateTime _date;
        private ulong _shiftId;
        private ulong _userId;
        private ulong _currentValue;
        private string _sourceEquipmentName;
        private ShiftDefinitionModel _shiftDefinition;
        private readonly bool _isFromEmployeeCard;

        public FormSelectAssignmentEquipUser(DateTime date, ulong shiftId, ulong userId, string sourceEquipmentName, ulong equipID)
        {
            InitializeComponent();

            _date = date;
            _shiftId = shiftId;
            _userId = userId;
            _sourceEquipmentName = sourceEquipmentName;
            _currentValue = equipID;

            _isFromEmployeeCard = (_shiftId == 0);

            this.Text = _isFromEmployeeCard
                ? $"Назначение на смену"
                : $"Перевод сотрудника";

            //materialButton1.DialogResult = DialogResult.OK;
            buttonCancel.DialogResult = DialogResult.Cancel;
        }

        private async void FormSelectUserPosition_Load(object sender, EventArgs e)
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("ru-RU");
            
            if (!_isFromEmployeeCard)
            {
                var report = new ShiftService(parameter.GetMySQLConnectionString());

                _shiftDefinition = await report.GetShiftByIdAsync(_shiftId);

                //this.Text += _sourceEquipmentName;
                labelDate.Text = _date.ToString("D");
                labelShift.Text = "Смена №" + _shiftDefinition.ShiftNumber.ToString() + ". " + _shiftDefinition.Name;

                buttonShiftCalendar.Visible = false;
            }
            else
            {
                labelDate.Text = _date.ToString("D");
                labelShift.Text = "";

                buttonShiftCalendar.Visible = true;
            }

            await LoadEquips();        
        }

        private async Task LoadEquips()
        {
            _equips?.Clear();

            try
            {
                WorkAreaService workAreaService = new WorkAreaService(parameter.GetMySQLConnectionString());

                _equips = await workAreaService.GetEquipmentLookupAsync();
                
                comboBoxAssignment.Items.Clear();

                comboBoxAssignment.DisplayMember = "DisplayText";
                comboBoxAssignment.ValueMember = "Id";
                comboBoxAssignment.DataSource = _equips;

                comboBoxAssignment.SelectedValue = (ulong)_currentValue;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки списка рабочих мест.\n" + ex.Message);
            }
            
        }

        private async Task SaveAssignmentEquip()
        {
            if (comboBoxAssignment.SelectedValue == null || comboBoxTargetShifts.SelectedValue == null)
            {
                MessageBox.Show("Выберите рабочее место и целевую смену!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var report = new EmployeeManagementService(parameter.GetMySQLConnectionString());
            var reportEquip = new ReportEquipShift(parameter.GetMySQLConnectionString());

            var selectedEquipment = (EquipmentLookupDto)comboBoxAssignment.SelectedItem;
            var selectedShift = (ShiftDefinitionModel)comboBoxTargetShifts.SelectedItem;

            ulong targetEquipId = selectedEquipment.Id;
            string newEquipmentName = selectedEquipment.Name;

            ulong targetShiftId = selectedShift.Id;
            string newShiftName = selectedShift.Name;

            // -----------------------------------------------------------------
            // 0. ПРОВЕРКА СОСТОЯНИЯ САМОГО СТАНКА НА ВЫБРАННУЮ ДАТУ И СМЕНУ
            // -----------------------------------------------------------------
            var equipStatus = await reportEquip.ValidateEquipmentShiftAsync(targetEquipId, _date, targetShiftId);
            bool needActivateEquipment = false;

            if (equipStatus != null)
            {
                if (equipStatus.IsOutOfService)
                {
                    MessageBox.Show(
                        $"Рабочее место «{newEquipmentName}» не эксплуатируется на выбранную дату ({_date:dd.MM.yyyy}). Назначение невозможно.",
                        "Рабочее место недоступно", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (equipStatus.IsCancelled)
                {
                    if (!UserSession.IsChief)
                    {
                        MessageBox.Show(
                            $"На {_date:dd.MM.yyyy} ({newShiftName}) работа «{newEquipmentName}» ОТМЕНЕНА.\n\n" +
                            "Восстановить работу и назначить персонал может только Начальник или Диспетчер.",
                            "Недостаточно прав", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var askRestore = MessageBox.Show(
                        $"На {_date:dd.MM.yyyy} ({newShiftName}) работа станка «{newEquipmentName}» ОТМЕНЕНА.\n\n" +
                        "Восстановить работу и назначить сотрудника?",
                        "Смена отменена", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (askRestore == DialogResult.No) return;
                    needActivateEquipment = true;
                }
                else if (equipStatus.StaffingMode == "manual_only" && !equipStatus.EdpId.HasValue)
                {
                    if (!UserSession.IsChief)
                    {
                        MessageBox.Show(
                            $"Рабочее место «{newEquipmentName}» работает по ручному назначению, и смена на {_date:dd.MM.yyyy} ({newShiftName}) ещё НЕ АКТИВИРОВАНА.\n\n" +
                            "Активировать смену может только Начальник или Диспетчер.",
                            "Недостаточно прав", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var askManual = MessageBox.Show(
                        $"Рабочее место «{newEquipmentName}» работает по ручному назначению, и смена на {_date:dd.MM.yyyy} ({newShiftName}) ещё НЕ АКТИВИРОВАНА.\n\n" +
                        "Активировать смену и назначить сотрудника?",
                        "Смена не активна", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (askManual == DialogResult.No) return;
                    needActivateEquipment = true;
                }
                else if (!equipStatus.IsWorkingByPlan && !equipStatus.EdpId.HasValue)
                {
                    if (!UserSession.IsChief)
                    {
                        MessageBox.Show(
                            $"По графику «{newEquipmentName}» в эту смену ({_date:dd.MM.yyyy}, {newShiftName}) не работает.\n\n" +
                            "Активировать внеплановую смену может только Начальник или Диспетчер.",
                            "Недостаточно прав", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var askOffPlan = MessageBox.Show(
                        $"По графику «{newEquipmentName}» в эту смену ({_date:dd.MM.yyyy}, {newShiftName}) не работает.\n\n" +
                        "Активировать внеплановую смену и назначить сотрудника?",
                        "Вне графика", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (askOffPlan == DialogResult.No) return;
                    needActivateEquipment = true;
                }
            }


            // -----------------------------------------------------------------
            // 1. ОПРЕДЕЛЕНИЕ ПАРАМЕТРОВ ПЕРЕВОДА / НАЗНАЧЕНИЯ ПО РЕЖИМУ ФОРМЫ
            // -----------------------------------------------------------------
            bool isCrossShift = false;
            int? sourceShiftId = null;

            if (!_isFromEmployeeCard)
            {
                // СЦЕНАРИЙ 1: Форма открыта из карточки смены (перевод с известной смены)
                isCrossShift = targetShiftId != _shiftId;
                sourceShiftId = isCrossShift ? (int?)_shiftId : null;
            }
            else
            {
                // СЦЕНАРИЙ 2: Форма открыта из карточки сотрудника (проверка конфликтов)
                var check = await report.ValidateEmployeeAssignmentAsync(_userId, _date, targetShiftId);

                // 1. Проверка отпуска / больничного
                if (!string.IsNullOrEmpty(check.AbsenceName))
                {
                    var askAbs = MessageBox.Show(
                        $"Внимание! На {_date:dd.MM.yyyy} у сотрудника оформлено отсутствие: «{check.AbsenceName}».\n\n" +
                        "Всё равно назначить выход на смену?",
                        "Сотрудник отсутствует", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (askAbs == DialogResult.No) return;
                }

                // 2. Проверка занятости в этот же день
                if (check.ActiveShiftId.HasValue)
                {
                    if (check.ActiveEquipId == targetEquipId && check.ActiveShiftId == targetShiftId)
                    {
                        MessageBox.Show(
                            $"Сотрудник уже работает на «{check.ActiveEquipName}» в «{check.ActiveShiftName}» в этот день.",
                            "Дублирование", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // Случай А: Целевая смена ТА ЖЕ САМАЯ (меняется только рабочее место)
                    if (check.ActiveShiftId.Value == targetShiftId)
                    {
                        var askSameShiftTransfer = MessageBox.Show(
                            $"В «{check.ActiveShiftName}» сотрудник уже закреплен за местом «{check.ActiveEquipName ?? "Не указано"}».\n\n" +
                            "Оформить ПЕРЕВОД на новое рабочее место?",
                            "Перевод в рамках смены", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (askSameShiftTransfer == DialogResult.No) return;

                        isCrossShift = false;
                        sourceShiftId = null;
                    }
                    // Случай Б: Целевая смена ДРУГАЯ (например, стоит в день, а ставим в ночь)
                    else
                    {
                        var askCrossShift = MessageBox.Show(
                            $"В этот день у сотрудника уже стоит:\n" +
                            $"• Место: {check.ActiveEquipName ?? "Не указано"}\n" +
                            $"• Смена: {check.ActiveShiftName}\n\n" +
                            "Как оформить новое назначение?\n" +
                            "• «Да» — ПЕРЕВОД в другую смену (старая смена отменится)\n" +
                            "• «Нет» — ДОПОЛНИТЕЛЬНАЯ смена (выйдет на обе смены подряд)\n" +
                            "• «Отмена» — не сохранять",
                            "Выбор варианта назначения", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                        if (askCrossShift == DialogResult.Cancel) return;

                        if (askCrossShift == DialogResult.Yes)
                        {
                            // Межсменный перевод
                            isCrossShift = true;
                            sourceShiftId = (int)check.ActiveShiftId.Value;
                        }
                        else
                        {
                            // Дополнительная (вторая) смена в этот день
                            isCrossShift = true;
                            sourceShiftId = null;
                        }
                    }
                }
                else
                {
                    // В этот день у сотрудника выходной -> оформляем как ДОПОЛНИТЕЛЬНУЮ смену
                    isCrossShift = true;
                    sourceShiftId = null;
                }

                // 3. Проверка смежных смен подряд (без отдыха)
                if (!string.IsNullOrEmpty(check.AdjacentShiftsInfo))
                {
                    var askAdjacent = MessageBox.Show(
                        $"Предупреждение о переработке! Выбранная смена граничит с другой сменой сотрудника (работа подряд без отдыха):\n\n" +
                        $"{check.AdjacentShiftsInfo}\n\n" +
                        "Всё равно сохранить назначение?",
                        "Смежные смены", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (askAdjacent == DialogResult.No) return;
                }
            }

            // -----------------------------------------------------------------
            // 2. АКТИВАЦИЯ СТАНКА (ТОЛЬКО ДЛЯ НАЧАЛЬНИКА/ДИСПЕТЧЕРА) И СОХРАНЕНИЕ В БД
            // -----------------------------------------------------------------
            try
            {
                buttonAdd.Enabled = false;

                if (needActivateEquipment && equipStatus != null && UserSession.IsChief)
                {
                    await reportEquip.ActivateEquipmentShiftAsync(targetEquipId, _date, targetShiftId, equipStatus.EdpId);
                }

                // Внутри SaveEmployeeTransferAsync статус автоматически подставится из UserSession.DefaultOverrideStatus
                // (1 - Черновик для Мастера, 2 - Утверждено для Начальника/Диспетчера)
                bool isSaved = await report.SaveEmployeeTransferAsync(
                    _userId,
                    targetEquipId,
                    targetShiftId,
                    _date,
                    textBoxComment.Text,
                    isCrossShiftTransfer: isCrossShift,
                    parentPlanShiftId: sourceShiftId
                );

                if (isSaved)
                {
                    if (UserSession.IsMaster)
                    {
                        MessageBox.Show(
                            "Назначение сохранено со статусом «Черновик» и отправлено на утверждение диспетчеру.",
                            "Черновик создан", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении назначения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                buttonAdd.Enabled = true;
            }

        }


        private async void materialButton1_Click(object sender, EventArgs e)
        {
            await SaveAssignmentEquip();
        }

        private void materialButton2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void comboBoxAssignment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxAssignment.SelectedValue == null) return;

            var report = new ShiftService(parameter.GetMySQLConnectionString());

            ulong selectedEquipId = (ulong)comboBoxAssignment.SelectedValue;

            // -----------------------------------------------------------------
            // ПРОВЕРКА 1: Запрет перевода на тот же самый станок
            // -----------------------------------------------------------------
            /*if (selectedEquipId == _currentValue)
            {
                *//*MessageBox.Show(
                    $"Сотрудник уже запланирован на станцию '{_sourceEquipmentName}'.\n" +
                    "Перевод на тот же самый станок невозможен. Выберите другое оборудование.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );*//*

                buttonAdd.Enabled = false; // Блокируем кнопку сохранения
                //comboBoxTargetShifts.Enabled = false;
                comboBoxTargetShifts.DataSource = null;
                return;
            }*/

            // Если выбрали другой станок — возвращаем кнопке "ОК" активность
            buttonAdd.Enabled = true;

            // Загружаем из репозитория смены, которые есть у нового выбранного станка [2026-09-04]
            List<ShiftDefinitionModel> availableShifts = await report.GetEquipmentShiftsAsync(selectedEquipId, _date);

            comboBoxTargetShifts.DataSource = null;
            comboBoxTargetShifts.DisplayMember = "Name";
            comboBoxTargetShifts.ValueMember = "Id";
            comboBoxTargetShifts.DataSource = availableShifts;

            // -----------------------------------------------------------------
            // ПРОВЕРКА 2: Умная блокировка смены, если графики оборудования совпадают
            // -----------------------------------------------------------------

            // Ищем, есть ли у нового станка смена с ТЕМ ЖЕ внутренним id, что и текущая смена сотрудника
            // (_sourceShiftId — это уникальный индекс текущей смены старого станка)
            var identicalShift = availableShifts.FirstOrDefault(s => s.Id == _shiftId);

            if (identicalShift != null)
            {
                // ЕСЛИ ИНДЕКС СОВПАЛ (Станки работают по абсолютно одинаковому графику и шаблону смен)
                comboBoxTargetShifts.SelectedValue = identicalShift.Id;

                // 🔒 БЛОКИРУЕМ список смен! Концепция перевода "в рамках одной смены" работает автоматически.
                //comboBoxTargetShifts.Enabled = false;
                comboBoxTargetShifts.Visible = true;
            }
            else
            {
                if (!_isFromEmployeeCard)
                {
                    // ЕСЛИ ИНДЕКСА НЕТ, но совпадает хотя бы НОМЕР смены (например, Смена №2 на 8-час и 12-час графиках)
                    var matchingNumberShift = availableShifts.FirstOrDefault(s => s.ShiftNumber == _shiftDefinition.ShiftNumber);

                    if (matchingNumberShift != null)
                    {
                        comboBoxTargetShifts.SelectedValue = matchingNumberShift.Id;

                        // Раз графики и индексы разные — РАЗБЛОКИРУЕМ комбобокс, чтобы мастер мог скорректировать смену
                        //comboBoxTargetShifts.Enabled = true;
                        comboBoxTargetShifts.Visible = true;
                    }
                    else
                    {
                        // Если графики совсем не пересекаются — просто ставим первую доступную смену станка
                        if (availableShifts.Count > 0) comboBoxTargetShifts.SelectedIndex = 0;

                        //comboBoxTargetShifts.Enabled = true;
                        comboBoxTargetShifts.Visible = true;
                    }
                }
            }

            EnabledButton();
        }

        private void EnabledButton()
        {
            if (comboBoxAssignment.SelectedIndex == -1 || comboBoxTargetShifts.SelectedIndex == -1)
                return;

            ulong selectedEquipId = (ulong)comboBoxAssignment.SelectedValue;
            ulong selectedShiftId = (ulong)comboBoxTargetShifts.SelectedValue;
            //MessageBox.Show(selectedEquipId + " == " + _currentValue + " && " + selectedShiftId + " == " + _shiftId);
            if (selectedEquipId == _currentValue && selectedShiftId == _shiftId)
            {
                buttonAdd.Enabled = false;
            }
            else
            {
                buttonAdd.Enabled = true;
            }

            return;
        }

        private void comboBoxTargetShifts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxTargetShifts.SelectedValue == null) return;

            EnabledButton();
        }

        private void buttonShiftCalendar_Click(object sender, EventArgs e)
        {
            // Показываем выпадающий календарь стандартного DateTimePicker
            // Для этого сам datetimePicker1 должен лежать на форме (можно скрыть его)
            // Проверяем существование даты (защита от 32.01.2026, 29.02.2025 и т.д.)
            dateTimeShift.Value = _date != null ? _date : DateTime.Now;

            dateTimeShift.Focus();

            SendKeys.Send("%{DOWN}");
        }

        private void dateTimeShift_CloseUp(object sender, EventArgs e)
        {

        }

        private void dateTimeShift_ValueChanged(object sender, EventArgs e)
        {
            _date = dateTimeShift.Value;
            labelDate.Text = _date.ToString("D");
        }
    }
}
