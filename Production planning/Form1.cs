using data;
using data.Models;
using database;
using FontAwesome.Sharp;
using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Production_planning
{
    public partial class Form1 : MaterialForm
    {
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, Int32 wMsg, bool wParam, Int32 lParam);
        private const int WM_SETREDRAW = 11;

        public Form1()
        {
            InitializeComponent();
            InitGridContextMenu();

            PlaceUserControlsInHeader();

            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme((Primary)0x00796b, (Primary)0x009688, (Primary)0x009685, Accent.DeepOrange200, TextShade.WHITE);

            gridViewAbsence.DefaultCellStyle.SelectionBackColor = gridViewAbsence.DefaultCellStyle.BackColor;
            gridViewAbsence.DefaultCellStyle.SelectionForeColor = gridViewAbsence.DefaultCellStyle.ForeColor;

            dataGridViewPositions.DefaultCellStyle.SelectionBackColor = dataGridViewPositions.DefaultCellStyle.BackColor;
            dataGridViewPositions.DefaultCellStyle.SelectionForeColor = dataGridViewPositions.DefaultCellStyle.ForeColor;
        }
        private ConnectionParameter parameter = new ConnectionParameter();

        CancellationTokenSource cancelTokenSource;
        private List<PositionModel> _positionsList;
        //private List<PositionLookupDto> _positions;
        private List<int> _employeeShortsIndexes = new List<int>();

        List<WorkAreaInfo> workAreaInfo;
        List<ShiftDefinitionModel> shiftDefinitions;
        List<ScheduleCycleModel> scheduleCycles;
        List<ScheduleTemplateModel> scheduleTemplates;
        List<EmployeeShortRow> employeeShorts;
        private List<AbsenceType> _absenceTypes;
        private Dictionary<int, StatusColorStyle> _colorPalette = new Dictionary<int, StatusColorStyle>();
        private Dictionary<int, DataGridViewCellStyle> _cellStyles = new Dictionary<int, DataGridViewCellStyle>();
        private Dictionary<int, DataGridViewCellStyle> _sharedStyles = new Dictionary<int, DataGridViewCellStyle>();
        private List<UserManagementItemModel> _usersModerationList = new List<UserManagementItemModel>();
        private List<DraftOverrideItemModel> _draftsList = new List<DraftOverrideItemModel>();
        private int _lastSelectedRowIndex = -1;
        private int _lastSelectedColumnIndex = -1;
        private int _firstVisibleRowIndex = -1;
        //private int _firstVisibleColumnIndex = -1;
        private int _horizontalPixelOffset = 0;
        private bool _editShift = false;

        private readonly Dictionary<string, ScheduleTargetType> _targetTypeMapping = new Dictionary<string, ScheduleTargetType>
        {
            { "Универсальный", ScheduleTargetType.Universal },
            { "Для рабочих мест", ScheduleTargetType.Equipment },
            { "Для сотрудников", ScheduleTargetType.Employee }
        };
        private readonly Dictionary<TabPage, (string Key, Image Img)> _initialTabIcons = new Dictionary<TabPage, (string Key, Image Img)>();

        private async void Form1_Load(object sender, EventArgs e)
        {
            var service = new ReportStaffing(parameter.GetMySQLConnectionString());

            _colorPalette = await service.GetColorPaletteAsync();
            foreach (var color in _colorPalette)
            {
                var style = new DataGridViewCellStyle();
                style.BackColor = ColorTranslator.FromHtml(color.Value.HexBackColor);
                style.ForeColor = ColorTranslator.FromHtml(color.Value.HexForeColor);

                // Можно сразу задать шрифт и выравнивание, чтобы таблица не тратила на это время
                //style.Alignment = DataGridViewContentAlignment.MiddleLeft;

                _cellStyles[color.Key] = style;
            }

            _sharedStyles.Clear();
            foreach (var color in _colorPalette)
            {
                var style = new DataGridViewCellStyle();
                style.BackColor = ColorTranslator.FromHtml(color.Value.HexBackColor);
                style.ForeColor = ColorTranslator.FromHtml(color.Value.HexForeColor);

                // Присваиваем ссылку на готовый объект в кэш
                _sharedStyles[color.Key] = style;
            }

            // Жестко отключаем авто-расчет высоты строк (самый тяжелый процесс)
            //dataGridPlanning.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            // Жестко отключаем авто-расчет ширины колонок по ячейкам
            dataGridPlanning.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            // Отключаем авто-размер заголовков
            dataGridPlanning.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridPlanning.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;


            // Текст выделенной ячейки будет такого же цвета, как и у обычной ячейки
            dataGridPlanning.DefaultCellStyle.SelectionForeColor = dataGridPlanning.DefaultCellStyle.ForeColor;

            DateTime date = DateTime.Now;

            int year = 2025;

            while (year <= date.Year)
            {
                planComboBoxYear.Items.Add(year);
                comboBoxAbsenceYear.Items.Add(year);

                year++;
            }

            planComboBoxYear.SelectedIndex = planComboBoxYear.Items.Count - 1;
            planComboBoxMonth.SelectedIndex = DateTime.Now.Month - 1;

            comboBoxAbsenceYear.SelectedIndex = comboBoxAbsenceYear.Items.Count - 1;
            comboBoxAbsenceMonth.SelectedIndex = DateTime.Now.Month - 1;

            materialTabControl1.SelectedIndex = 0;
            materialTabControl1_SelectedIndexChangedAsync(sender, e);

            InitCalendarGrid();
            InitOverridesGrid();
        }
        private async void Form1_Shown(object sender, EventArgs e)
        {
            labelCurrentUser.BackColor = MaterialSkin.MaterialSkinManager.Instance.ColorScheme.PrimaryColor;
            labelCurrentUser.ForeColor = Color.White;

            //SaveInitialTabIcons();

            var authService = new AuthService(parameter.GetMySQLConnectionString());
            await authService.TryAutoLoginAsync();
            await ApplyUserPermissions();
        }




        private async Task ViewPlanForEquipAsync()
        {
            //CreateColomnsToDataGridForPlan();
            if (workPlanAreaComboBox.SelectedItem is WorkAreaInfo workArea)
            {
                if (workPlanEquipComboBox.SelectedItem is EquipmentShortInfo equipments)
                {
                    int.TryParse(equipments.Code, out int equip);
                    
                    //List<EquipmentPlanRowItem> equipmentPlan = await PrepareEquipmentPlanAsync(DateTime.Now.AddDays(-1), DateTime.Now.AddDays(7), equipments.Id, equip);

                    //FillEquipmentPlanGrid(equipmentPlan);

                    await LoadSingleEquipmentPlanAsync(DateTime.Now.AddDays(-5), DateTime.Now.AddDays(10), equipments.Id, equip, workArea.Settings);
                }
            }
            
        }

        private async void materialButton1_Click(object sender, EventArgs e)
        {
            await ViewPlanForEquipAsync();

/*

            var valueOrders = new ValueOrders();
            var param = new ConnectionParameter();

            // 2. Скачивание данных из двух СУБД [2026-09-14]
            List<ProductionJobCard> jobs = await valueOrders.GetProductionJobsAsync(start, end, param.GetSQLServerConnectionString());
            var filteredJobs = (jobs ?? new List<ProductionJobCard>())
                .Where(j => j.IdEquip == externalEquipId)
                .OrderBy(j => j.DateBegin).ToList();

            List<EquipmentStaffingPeriodRow> shifts = await valueOrders.GetEquipmentStaffingForPeriodAsync(start, end, mySqlEquipmentId, param.GetMySQLConnectionString());

*/
        }

        /*private async Task LoadSingleEquipmentPlanAsync(DateTime start, DateTime end, int mySqlEquipmentId, int externalEquipId, WorkAreaVisibleColumns columnsSettings)
        {
            try
            {
                this.UseWaitCursor = true;
                Cursor.Current = Cursors.WaitCursor;

                dataGridViewPlan.SuspendLayout();
                dataGridViewPlan.Rows.Clear();
                dataGridViewPlan.Columns.Clear();

                // 1. Инициализация колонок (14 столбцов)
                dataGridViewPlan.Columns.Add("Staff", "Исполнитель");              // 0
                dataGridViewPlan.Columns.Add("OrderNum", "Номер заказа");         // 1
                dataGridViewPlan.Columns.Add("Customer", "Заказчик");             // 2
                dataGridViewPlan.Columns.Add("OrderName", "Наименование заказа"); // 3
                dataGridViewPlan.Columns.Add("ItemName", "Элемент");               // 4
                dataGridViewPlan.Columns.Add("OperProp", "Краски");               // 5
                dataGridViewPlan.Columns.Add("Material", "Материал");             // 6
                dataGridViewPlan.Columns.Add("TechNote", "Заметки технолога");    // 7
                dataGridViewPlan.Columns.Add("Qty", "Плановая выработка");        // 8
                dataGridViewPlan.Columns.Add("Start", "Дата и время начала");     // 9
                dataGridViewPlan.Columns.Add("End", "Дата и время окончания");     // 10
                dataGridViewPlan.Columns.Add("Duration", "Длительность");         // 11
                dataGridViewPlan.Columns.Add("ToolName", "Штамп");                // 12
                dataGridViewPlan.Columns.Add("Cutting", "Подрезка листа");        // 13

                foreach (DataGridViewColumn column in dataGridViewPlan.Columns)
                {
                    column.SortMode = DataGridViewColumnSortMode.NotSortable;
                }

                dataGridViewPlan.SelectionMode = DataGridViewSelectionMode.CellSelect;
                dataGridViewPlan.DefaultCellStyle.SelectionBackColor = Color.White;
                dataGridViewPlan.DefaultCellStyle.SelectionForeColor = Color.Black;

                dataGridViewPlan.EnableHeadersVisualStyles = false;
                dataGridViewPlan.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
                dataGridViewPlan.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                dataGridViewPlan.ColumnHeadersDefaultCellStyle.Font = new Font(dataGridViewPlan.Font, FontStyle.Bold);
                dataGridViewPlan.ColumnHeadersHeight = 50;

                dataGridViewPlan.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                dataGridViewPlan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                dataGridViewPlan.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;

                // Настройка ширины
                dataGridViewPlan.Columns["Staff"].Width = 140;
                dataGridViewPlan.Columns["OrderNum"].Width = 110;
                dataGridViewPlan.Columns["Customer"].Width = 120;
                dataGridViewPlan.Columns["OrderName"].Width = 170;
                dataGridViewPlan.Columns["ItemName"].Width = 140;
                dataGridViewPlan.Columns["OperProp"].Width = 140;
                dataGridViewPlan.Columns["Material"].Width = 160;
                dataGridViewPlan.Columns["TechNote"].Width = 140;
                dataGridViewPlan.Columns["Qty"].Width = 80;
                dataGridViewPlan.Columns["Start"].Width = 110;
                dataGridViewPlan.Columns["End"].Width = 110;
                dataGridViewPlan.Columns["Duration"].Width = 110;
                dataGridViewPlan.Columns["ToolName"].Width = 110;
                dataGridViewPlan.Columns["Cutting"].Width = 100;

                // 🌟 ИНТЕГРАЦИЯ ДИНАМИЧЕСКИХ ШАБЛОНОВ ВИДИМОСТИ УЧАСТКА
                var settings = columnsSettings ?? WorkAreaVisibleColumns.GetDefaultSettings();

                dataGridViewPlan.Columns["OrderName"].Visible = settings.OrderName;
                dataGridViewPlan.Columns["ItemName"].Visible = settings.Element;
                dataGridViewPlan.Columns["OperProp"].Visible = settings.Colors;
                dataGridViewPlan.Columns["Material"].Visible = settings.Material;
                dataGridViewPlan.Columns["TechNote"].Visible = settings.TechNotes;
                dataGridViewPlan.Columns["Qty"].Visible = settings.PlannedOutput;
                dataGridViewPlan.Columns["Start"].Visible = settings.DateTimeStart;
                dataGridViewPlan.Columns["End"].Visible = settings.DateTimeEnd;
                dataGridViewPlan.Columns["Duration"].Visible = settings.Duration;
                dataGridViewPlan.Columns["ToolName"].Visible = settings.Stamp;
                dataGridViewPlan.Columns["Cutting"].Visible = settings.SheetTrimming;

                var valueOrders = new ValueOrders();
                var param = new ConnectionParameter();

                List<ProductionJobCard> jobs = await valueOrders.GetProductionJobsAsync(start, end, param.GetSQLServerConnectionString(), externalEquipId);
                var filteredJobs = (jobs ?? new List<ProductionJobCard>()).Where(j => j.IdEquip == externalEquipId).OrderBy(j => j.DateBegin).ToList();
                List<EquipmentStaffingPeriodRow> shifts = await valueOrders.GetEquipmentStaffingForPeriodAsync(start, end, mySqlEquipmentId, param.GetMySQLConnectionString());

                var shiftIntervals = (shifts ?? new List<EquipmentStaffingPeriodRow>()).Select(s => new {
                    Start = s.Date.Date.Add(s.TimeStart),
                    End = s.TimeEnd < s.TimeStart ? s.Date.Date.AddDays(1).Add(s.TimeEnd) : s.Date.Date.Add(s.TimeEnd),
                    Data = s
                }).OrderBy(s => s.Start).ToList();

                var rowsToInsert = new List<DataGridViewRow>();
                bool isFirstRow = true;

                // ГЛОБАЛЬНЫЙ КУРСОР ТАЙМЛАЙНА
                DateTime globalTimelineCursor = start.Date;

                // 3. Распределение MES-задач по сетке смен
                foreach (var job in filteredJobs)
                {
                    DateTime currentJobCursor = job.DateBegin < globalTimelineCursor ? globalTimelineCursor : job.DateBegin;
                    DateTime jobEnd = job.DateEnd;

                    if (jobEnd <= currentJobCursor)
                    {
                        jobEnd = currentJobCursor.AddMinutes(5);
                    }

                    var crossedShifts = shiftIntervals.Where(s => s.Start < jobEnd && s.End > currentJobCursor).ToList();

                    if (crossedShifts.Count == 0)
                    {
                        var prevShift = shiftIntervals.LastOrDefault(s => s.End <= currentJobCursor);
                        var nextShift = shiftIntervals.FirstOrDefault(s => s.Start >= jobEnd);
                        DateTime gapStart = prevShift != null ? prevShift.End : start.Date;
                        DateTime gapEnd = nextShift != null ? nextShift.Start : end.Date.AddDays(1);

                        AddTimelineRow(rowsToInsert, currentJobCursor, jobEnd, job, null, $"GAP_SHIFT_{gapStart:yyyyMMddHHmm}_{gapEnd:yyyyMMmm}", ref isFirstRow);

                        if (jobEnd > globalTimelineCursor) globalTimelineCursor = jobEnd;
                        continue;
                    }

                    foreach (var shift in crossedShifts)
                    {
                        DateTime segmentStart = currentJobCursor > shift.Start ? currentJobCursor : shift.Start;
                        DateTime segmentEnd = jobEnd < shift.End ? jobEnd : shift.End;

                        if ((segmentEnd - segmentStart).TotalMinutes < 2 && segmentStart != job.DateBegin && segmentEnd != job.DateEnd) continue;

                        string currentShiftKey = $"SHIFT_{shift.Start:yyyyMMdd_HHmm}_{shift.Data.ShiftNum}";
                        EquipmentStaffingPeriodRow shiftDataToSend = shift.Data;

                        if (shift.Data.IsCancelled == 1)
                        {
                            bool hasJobBoundary = filteredJobs.Any(j => (j.DateBegin >= shift.Start && j.DateBegin <= shift.End) || (j.DateEnd >= shift.Start && j.DateEnd <= shift.End));
                            if (hasJobBoundary) currentShiftKey += "_CANCELLED";
                            else { currentJobCursor = segmentEnd; continue; }
                        }

                        AddTimelineRow(rowsToInsert, segmentStart, segmentEnd, job, shiftDataToSend, currentShiftKey, ref isFirstRow);

                        currentJobCursor = segmentEnd;

                        // 🌟 Сдвигаем глобальный курсор времени вслед за обработанным сегментом
                        if (segmentEnd > globalTimelineCursor) globalTimelineCursor = segmentEnd;

                        if (currentJobCursor >= jobEnd) break;
                    }
                }

                dataGridViewPlan.Rows.AddRange(rowsToInsert.ToArray());
                ApplySmartTimelineMerging();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка генерации: {ex.Message}");
            }
            finally
            {
                dataGridViewPlan.ResumeLayout(true);
                this.UseWaitCursor = false;
                Cursor.Current = Cursors.Default;
                dataGridViewPlan.Refresh();
            }
        }


        private void AddTimelineRow(List<DataGridViewRow> list, DateTime start, DateTime end, ProductionJobCard job, EquipmentStaffingPeriodRow shift, string shiftKey, ref bool isFirstRow)
        {
            string staffText = "—";
            if (shift != null)
            {
                string empName = string.IsNullOrEmpty(shift.StaffNames) ? "???" : shift.StaffNames;
                staffText = shift.IsCancelled == 1
                    ? $"{shift.Date:dd.MM.yy}\n{shift.ShiftName}\n{empName}\n(Отменена)"
                    : $"{shift.Date:dd.MM.yy}\n{shift.ShiftName}\n{empName}";
            }

            isFirstRow = false;

            string orderNum = job.IsIdleTime ? "—" : job.OrderNum;
            string customer = job.IsIdleTime ? "—" : job.CustomerName;
            string orderName = job.IsIdleTime ? $"⚙ {job.IdleTimeName}" : job.OrderName;

            string itemName = (job.IsIdleTime || string.IsNullOrEmpty(job.ItemName)) ? "—" : job.ItemName;
            string operProp = (job.IsIdleTime || string.IsNullOrEmpty(job.OperProp)) ? "—" : job.OperProp;
            string materialText = job.IsIdleTime ? "—" : job.FullMaterialText;
            string techNote = (job.IsIdleTime || string.IsNullOrEmpty(job.NoteManagerTech)) ? "—" : job.NoteManagerTech;

            string formattedOrderNum = FormatOrderNumberWithTechNotes(orderNum, itemName, techNote);

            string qty;

            if (!job.IsIdleTime)
            {
                if (job.RunQtyFact <= 0)
                {
                    qty = $"{job.RunQty:N0}";
                }
                else
                {
                    qty = $"{(job.RunQty - job.RunQtyFact):N0}/{job.RunQty:N0}";
                }
            }
            else
            {
                qty = "—";
            }
            

            string durationText = job.IsIdleTime ? job.NormTime : job.NormTime;
            string toolText = job.IsIdleTime ? "—" : job.ShortToolName;

            // Новое поле подрезки листа
            string cuttingText = job.IsIdleTime ? "—" : (job.CuttingPart > 1 ? "Да" : "Нет");

            string orderKey = job.IsIdleTime ? $"IDLE_{job.IdPlanJob}" : $"JOB_{job.IdPlanJob}";

            var row = new DataGridViewRow();
            row.CreateCells(dataGridViewPlan);

            // Заполнение ячеек 0 - 13 (Штамп и Подрезка ушли в самый конец)
            row.Cells[0].Value = staffText;
            row.Cells[1].Value = formattedOrderNum;
            row.Cells[2].Value = customer;
            row.Cells[3].Value = orderName;
            row.Cells[4].Value = itemName;
            row.Cells[5].Value = operProp;
            row.Cells[6].Value = materialText;
            row.Cells[7].Value = techNote;
            row.Cells[8].Value = qty;
            row.Cells[9].Value = $"{job.DateBegin:dd.MM.yy H:mm}";
            row.Cells[10].Value = $"{job.DateEnd:dd.MM.yy H:mm}";
            row.Cells[11].Value = durationText;
            row.Cells[12].Value = toolText;
            row.Cells[13].Value = cuttingText;

            row.Cells[0].Tag = shiftKey;

            if (job.IsIdleTime)
            {
                string horizKey = $"HORIZ_{orderKey}";
                for (int c = 1; c <= 7; c++) row.Cells[c].Tag = horizKey;
                for (int c = 8; c <= 13; c++) row.Cells[c].Tag = horizKey;
            }
            else
            {
                // Прописываем оригинальные COL-теги слияния заказа
                for (int c = 1; c <= 8; c++) row.Cells[c].Tag = $"COL{c}_{orderKey}";
                row.Cells[12].Tag = $"COL12_{orderKey}"; // Штамп
                row.Cells[13].Tag = $"COL13_{orderKey}"; // Подрезка
            }

            row.Cells[9].Tag = $"COL9_{orderKey}";
            row.Cells[10].Tag = $"COL10_{orderKey}";
            row.Cells[11].Tag = $"COL11_{orderKey}";

            if (job.IsIdleTime)
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
                row.DefaultCellStyle.ForeColor = Color.DimGray;
            }

            int baseHeight = 65;
            int nameLength = orderName.Length;
            int estimatedTextLines = (int)Math.Ceiling((double)nameLength / 20);
            if (estimatedTextLines > 2)
            {
                int calculatedHeight = 30 + (estimatedTextLines * 15);
                if (calculatedHeight > baseHeight) baseHeight = calculatedHeight;
            }

            row.Height = baseHeight;
            list.Add(row);
        }

        private void ApplySmartTimelineMerging()
        {
            if (dataGridViewPlan.Rows.Count == 0 || dataGridViewPlan.Columns.Count < 14) return;

            Font boldFont = new Font(dataGridViewPlan.Font, FontStyle.Bold);
            Font regularFont = new Font(dataGridViewPlan.Font, FontStyle.Regular);
            Font fontBig = new Font(new Font("Arial", 14), FontStyle.Regular);

            // -----------------------------------------------------------------
            // ШАГ 1: ВЕРТИКАЛЬНОЕ И ГОРИЗОНТАЛЬНОЕ СЛИЯНИЕ ЗАКАЗОВ (КОЛОНКИ 1 - 13)
            // -----------------------------------------------------------------
            int rIndex = 0;
            while (rIndex < dataGridViewPlan.Rows.Count)
            {
                string cell1Tag = dataGridViewPlan.Rows[rIndex].Cells[1].Tag?.ToString();
                int maxRowsMergedInThisStep = 1;

                if (cell1Tag != null && cell1Tag.StartsWith("HORIZ_"))
                {
                    string idleNameText = dataGridViewPlan.Rows[rIndex].Cells[3].Value?.ToString() ?? "⚙️ Технологический простой";

                    int idleVerticalCount = 1;
                    while (rIndex + idleVerticalCount < dataGridViewPlan.Rows.Count &&
                           dataGridViewPlan.Rows[rIndex + idleVerticalCount].Cells[1].Tag?.ToString() == cell1Tag)
                    {
                        idleVerticalCount++;
                    }

                    GridHelper.MergeCells(dataGridViewPlan, idleNameText, rIndex, 1, idleVerticalCount, 7,
                                         Color.FromArgb(248, 249, 250), Color.DimGray, fontBig, StringAlignment.Center, StringAlignment.Center);

                    int[] extraCols = { 8, 9, 10, 11, 12, 13 };
                    foreach (int col in extraCols)
                    {
                        string orderText = (col == 12 || col == 13) ? "—" : (dataGridViewPlan.Rows[rIndex].Cells[col].Value?.ToString() ?? "");
                        GridHelper.MergeCells(dataGridViewPlan, orderText, rIndex, col, idleVerticalCount, 1,
                                             Color.FromArgb(248, 249, 250), Color.DimGray, regularFont, StringAlignment.Center, StringAlignment.Center);
                    }

                    if (idleVerticalCount > maxRowsMergedInThisStep) maxRowsMergedInThisStep = idleVerticalCount;
                }
                else
                {
                    // Слияние текстовой части, выработки, штампа и подрезки (1-8, 12-13)
                    int[] orderTextCols = { 1, 2, 3, 4, 5, 6, 7, 8, 12, 13 };
                    foreach (int col in orderTextCols)
                    {
                        int startOrderRow = rIndex;
                        string orderTag = dataGridViewPlan.Rows[rIndex].Cells[col].Tag?.ToString();
                        string orderText = dataGridViewPlan.Rows[rIndex].Cells[col].Value?.ToString() ?? "";

                        int count = 1;
                        while (rIndex + count < dataGridViewPlan.Rows.Count && dataGridViewPlan.Rows[rIndex + count].Cells[col].Tag?.ToString() == orderTag)
                        {
                            count++;
                        }

                        GridHelper.MergeCells(dataGridViewPlan, orderText, startOrderRow, col, count, 1, Color.White, Color.Black, regularFont, StringAlignment.Center, StringAlignment.Center);
                        if (count > maxRowsMergedInThisStep) maxRowsMergedInThisStep = count;
                    }

                    // Слияние временной зоны дат (9 - 11)
                    for (int col = 9; col <= 11; col++)
                    {
                        int startOrderRow = rIndex;
                        string orderTag = dataGridViewPlan.Rows[rIndex].Cells[col].Tag?.ToString();
                        string orderText = dataGridViewPlan.Rows[rIndex].Cells[col].Value?.ToString() ?? "";

                        int count = 1;
                        while (rIndex + count < dataGridViewPlan.Rows.Count && dataGridViewPlan.Rows[rIndex + count].Cells[col].Tag?.ToString() == orderTag)
                        {
                            count++;
                        }

                        GridHelper.MergeCells(dataGridViewPlan, orderText, startOrderRow, col, count, 1, Color.White, Color.Black, regularFont, StringAlignment.Center, StringAlignment.Center);
                        if (count > maxRowsMergedInThisStep) maxRowsMergedInThisStep = count;
                    }
                }

                rIndex += maxRowsMergedInThisStep;
            }

            // -----------------------------------------------------------------
            // ШАГ 2: КОРРЕКТНОЕ СЛИЯНИЕ КОЛОНКИ СМЕН С ЗАЩИТОЙ ОТ НАКЛАДОК СТРОК
            // -----------------------------------------------------------------
            int startStaffRow = 0;
            while (startStaffRow < dataGridViewPlan.Rows.Count)
            {
                string currentStaffTag = dataGridViewPlan.Rows[startStaffRow].Cells[0].Tag?.ToString();

                if (string.IsNullOrEmpty(currentStaffTag))
                {
                    startStaffRow++;
                    continue;
                }

                int staffMergedCount = 1;
                string validStaffText = dataGridViewPlan.Rows[startStaffRow].Cells[0].Value?.ToString();

                while (startStaffRow + staffMergedCount < dataGridViewPlan.Rows.Count)
                {
                    string nextStaffTag = dataGridViewPlan.Rows[startStaffRow + staffMergedCount].Cells[0].Tag?.ToString();
                    string nextStaffText = dataGridViewPlan.Rows[startStaffRow + staffMergedCount].Cells[0].Value?.ToString();

                    // 🌟 ТОЧЕЧНАЯ ПРАВКА: Сливаем ячейку смены, только если совпадает код смены 
                    // И ПРИ ЭТОМ в соседней колонке 1 (Номер заказа) находится один и тот же блок!
                    // Это железно блокирует перетекание смены внутрь чужого накладывающегося заказа.
                    if (currentStaffTag == nextStaffTag &&
                        dataGridViewPlan.Rows[startStaffRow].Cells[1].Tag?.ToString() == dataGridViewPlan.Rows[startStaffRow + staffMergedCount].Cells[1].Tag?.ToString())
                    {
                        if ((string.IsNullOrEmpty(validStaffText) || validStaffText == "—") && !string.IsNullOrEmpty(nextStaffText) && nextStaffText != "—")
                        {
                            validStaffText = nextStaffText;
                        }
                        staffMergedCount++;
                    }
                    else
                    {
                        break;
                    }
                }

                if (string.IsNullOrEmpty(validStaffText) || validStaffText == "—")
                {
                    validStaffText = "Дежурная смена\nПерсонал не назначен";
                }

                GridHelper.MergeCells(dataGridViewPlan, validStaffText, startStaffRow, 0, staffMergedCount, 1, Color.White, Color.Black, boldFont, StringAlignment.Center, StringAlignment.Center);
                startStaffRow += staffMergedCount;
            }
        }*/



        private async Task LoadSingleEquipmentPlanAsync(DateTime start, DateTime end, int mySqlEquipmentId, int externalEquipId, WorkAreaVisibleColumns columnsSettings)
        {
            try
            {
                this.UseWaitCursor = true;
                Cursor.Current = Cursors.WaitCursor;

                dataGridViewPlan.SuspendLayout();
                dataGridViewPlan.Rows.Clear();
                dataGridViewPlan.Columns.Clear();

                // Инициализация колонок
                dataGridViewPlan.Columns.Add("Staff", "Исполнитель");              // 0
                dataGridViewPlan.Columns.Add("OrderNum", "Номер заказа");         // 1
                dataGridViewPlan.Columns.Add("Customer", "Заказчик");             // 2
                dataGridViewPlan.Columns.Add("OrderName", "Наименование заказа"); // 3
                dataGridViewPlan.Columns.Add("ItemName", "Элемент");               // 4
                dataGridViewPlan.Columns.Add("OperProp", "Краски");               // 5
                dataGridViewPlan.Columns.Add("Material", "Материал");             // 6
                dataGridViewPlan.Columns.Add("TechNote", "Заметки технолога");    // 7
                dataGridViewPlan.Columns.Add("Qty", "Плановая выработка");        // 8
                dataGridViewPlan.Columns.Add("Start", "Дата и время начала");     // 9
                dataGridViewPlan.Columns.Add("End", "Дата и время окончания");     // 10
                dataGridViewPlan.Columns.Add("Duration", "Длительность");         // 11
                dataGridViewPlan.Columns.Add("ToolName", "Штамп");                // 12
                dataGridViewPlan.Columns.Add("Cutting", "Подрезка листа");        // 13

                foreach (DataGridViewColumn column in dataGridViewPlan.Columns)
                {
                    column.SortMode = DataGridViewColumnSortMode.NotSortable;
                }

                dataGridViewPlan.SelectionMode = DataGridViewSelectionMode.CellSelect;
                dataGridViewPlan.DefaultCellStyle.SelectionBackColor = Color.White;
                dataGridViewPlan.DefaultCellStyle.SelectionForeColor = Color.Black;

                dataGridViewPlan.EnableHeadersVisualStyles = false;
                dataGridViewPlan.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
                dataGridViewPlan.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                dataGridViewPlan.ColumnHeadersDefaultCellStyle.Font = new Font(dataGridViewPlan.Font, FontStyle.Bold);
                dataGridViewPlan.ColumnHeadersHeight = 50;

                dataGridViewPlan.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                dataGridViewPlan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                dataGridViewPlan.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;

                // Настройка ширины
                dataGridViewPlan.Columns["Staff"].Width = 140;
                dataGridViewPlan.Columns["OrderNum"].Width = 110;
                dataGridViewPlan.Columns["Customer"].Width = 120;
                dataGridViewPlan.Columns["OrderName"].Width = 170;
                dataGridViewPlan.Columns["ItemName"].Width = 140;
                dataGridViewPlan.Columns["OperProp"].Width = 140;
                dataGridViewPlan.Columns["Material"].Width = 160;
                dataGridViewPlan.Columns["TechNote"].Width = 140;
                dataGridViewPlan.Columns["Qty"].Width = 80;
                dataGridViewPlan.Columns["Start"].Width = 110;
                dataGridViewPlan.Columns["End"].Width = 110;
                dataGridViewPlan.Columns["Duration"].Width = 110;
                dataGridViewPlan.Columns["ToolName"].Width = 110;
                dataGridViewPlan.Columns["Cutting"].Width = 100;

                // Настройка шаблонов видимости столбцов участка
                var settings = columnsSettings ?? WorkAreaVisibleColumns.GetDefaultSettings();
                dataGridViewPlan.Columns["OrderName"].Visible = settings.OrderName;
                dataGridViewPlan.Columns["ItemName"].Visible = settings.Element;
                dataGridViewPlan.Columns["OperProp"].Visible = settings.Colors;
                dataGridViewPlan.Columns["Material"].Visible = settings.Material;
                dataGridViewPlan.Columns["TechNote"].Visible = settings.TechNotes;
                dataGridViewPlan.Columns["Qty"].Visible = settings.PlannedOutput;
                dataGridViewPlan.Columns["Start"].Visible = settings.DateTimeStart;
                dataGridViewPlan.Columns["End"].Visible = settings.DateTimeEnd;
                dataGridViewPlan.Columns["Duration"].Visible = settings.Duration;
                dataGridViewPlan.Columns["ToolName"].Visible = settings.Stamp;
                dataGridViewPlan.Columns["Cutting"].Visible = settings.SheetTrimming;

                var valueOrders = new ValueOrders();
                var param = new ConnectionParameter();

                // Загружаем исходные данные
                List<ProductionJobCard> jobs = await valueOrders.GetProductionJobsAsync(start, end, param.GetSQLServerConnectionString(), externalEquipId);

                // Очищаем выборку от обедов на дальних подступах
                var filteredJobs = (jobs ?? new List<ProductionJobCard>())
                    .Where(j => j.IdEquip == externalEquipId)
                    .Where(j => !(j.OrderNum?.ToString() ?? "").Contains("***") && !(j.IdleTimeName?.ToString() ?? "").ToLower().Contains("обед"))
                    .OrderBy(j => j.DateBegin)
                    .ToList();

                // 🌟 Вычисляем начальную точку, сжимая пустые дни в начале диапазона
                DateTime effectiveStart = start;
                DateTime today = DateTime.Today;

                if (filteredJobs.Count > 0)
                {
                    DateTime firstJobDate = filteredJobs.Min(j => j.DateBegin).Date;
                    effectiveStart = firstJobDate < today ? firstJobDate : today;
                }
                else
                {
                    effectiveStart = today;
                }

                List<EquipmentStaffingPeriodRow> shifts = await valueOrders.GetEquipmentStaffingForPeriodAsync(effectiveStart.AddDays(-1), end.AddDays(1), mySqlEquipmentId, param.GetMySQLConnectionString());

                var shiftIntervals = (shifts ?? new List<EquipmentStaffingPeriodRow>()).Select(s => new {
                    Start = s.Date.Date.Add(s.TimeStart),
                    End = s.TimeEnd < s.TimeStart ? s.Date.Date.AddDays(1).Add(s.TimeEnd) : s.Date.Date.Add(s.TimeEnd),
                    Data = s
                }).Where(s => s.End > effectiveStart).OrderBy(s => s.Start).ToList();

                var rowsToInsert = new List<DataGridViewRow>();
                bool isFirstRow = true;

                DateTime globalTimelineCursor = effectiveStart;
                var usedShiftKeys = new HashSet<string>();

                // ВАШ РОДНОЙ ЦИКЛ ПО ЗАКАЗАМ
                foreach (var job in filteredJobs)
                {
                    if (job.DateEnd <= effectiveStart) continue;

                    DateTime currentJobCursor = job.DateBegin < globalTimelineCursor ? globalTimelineCursor : job.DateBegin;
                    DateTime jobEnd = job.DateEnd;

                    if (jobEnd <= currentJobCursor)
                    {
                        jobEnd = currentJobCursor.AddMinutes(5);
                    }

                    var crossedShifts = shiftIntervals.Where(s => s.Start < jobEnd && s.End > currentJobCursor).ToList();

                    if (crossedShifts.Count == 0)
                    {
                        var prevShift = shiftIntervals.LastOrDefault(s => s.End <= currentJobCursor);
                        var nextShift = shiftIntervals.FirstOrDefault(s => s.Start >= jobEnd);
                        DateTime gapStart = prevShift != null ? prevShift.End : effectiveStart;
                        DateTime gapEnd = nextShift != null ? nextShift.Start : end.Date.AddDays(1);

                        AddTimelineRow(rowsToInsert, currentJobCursor, jobEnd, job, null, $"GAP_SHIFT_{gapStart:yyyyMMddHHmm}_{gapEnd:yyyyMMmm}", ref isFirstRow);

                        if (jobEnd > globalTimelineCursor) globalTimelineCursor = jobEnd;
                        continue;
                    }

                    foreach (var shift in crossedShifts)
                    {
                        DateTime segmentStart = currentJobCursor > shift.Start ? currentJobCursor : shift.Start;
                        DateTime segmentEnd = jobEnd < shift.End ? jobEnd : shift.End;

                        if ((segmentEnd - segmentStart).TotalMinutes < 2 && segmentStart != job.DateBegin && segmentEnd != job.DateEnd) continue;

                        string currentShiftKey = $"SHIFT_{shift.Start:yyyyMMdd_HHmm}_{shift.Data.ShiftNum}";
                        usedShiftKeys.Add(currentShiftKey);

                        EquipmentStaffingPeriodRow shiftDataToSend = shift.Data;

                        if (shift.Data.IsCancelled == 1)
                        {
                            bool hasJobBoundary = filteredJobs.Any(j => (j.DateBegin >= shift.Start && j.DateBegin <= shift.End) || (j.DateEnd >= shift.Start && j.DateEnd <= shift.End));
                            if (hasJobBoundary) currentShiftKey += "_CANCELLED";
                            else { currentJobCursor = segmentEnd; continue; }
                        }

                        AddTimelineRow(rowsToInsert, segmentStart, segmentEnd, job, shiftDataToSend, currentShiftKey, ref isFirstRow);

                        currentJobCursor = segmentEnd;

                        if (segmentEnd > globalTimelineCursor) globalTimelineCursor = segmentEnd;
                        if (currentJobCursor >= jobEnd) break;
                    }
                }

                // Вывод абсолютно пустых смен диспетчера
                foreach (var shift in shiftIntervals)
                {
                    // Строго отсекаем смены, которые выходят за рамки эффективного диапазона
                    // 🌟 КЛЮЧЕВАЯ ПРАВКА: shift.Start >= effectiveStart гарантирует, 
                    // что пустые смены из "вчерашнего" дня больше не попадут на экран!
                    if (shift.End <= effectiveStart || shift.Start >= end || shift.Start < effectiveStart) continue;

                    string currentShiftKey = $"SHIFT_{shift.Start:yyyyMMdd_HHmm}_{shift.Data.ShiftNum}";

                    if (usedShiftKeys.Contains(currentShiftKey)) continue;
                    if (shift.Data.IsCancelled == 1) continue; // Не выводим отмененные

                    AddTimelineRow(rowsToInsert, shift.Start, shift.End, null, shift.Data, currentShiftKey, ref isFirstRow);
                }

                // Финальная сортировка строк по дате и времени начала (столбец 9)
                rowsToInsert = rowsToInsert.OrderBy(r => {
                    string val = r.Cells[9].Value?.ToString(); // Явно завязали на индекс 9 для надежности
                    if (DateTime.TryParseExact(val, "dd.MM.yy H:mm",
                        System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime parsed))
                    {
                        return parsed;
                    }
                    return DateTime.MaxValue;
                }).ToList();

                dataGridViewPlan.Rows.AddRange(rowsToInsert.ToArray());
                ApplySmartTimelineMerging();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка генерации: {ex.Message}");
            }
            finally
            {
                dataGridViewPlan.ResumeLayout(true);
                this.UseWaitCursor = false;
                Cursor.Current = Cursors.Default;
                dataGridViewPlan.Refresh();
            }
        }

        private void AddTimelineRow(List<DataGridViewRow> list, DateTime start, DateTime end, ProductionJobCard job, EquipmentStaffingPeriodRow shift, string shiftKey, ref bool isFirstRow)
        {
            string staffText = "—";
            if (shift != null)
            {
                string empName = string.IsNullOrEmpty(shift.StaffNames) ? "???" : shift.StaffNames;
                staffText = shift.IsCancelled == 1
                    ? $"{shift.Date:dd.MM.yy}\n{shift.ShiftName}\n{empName}\n(Отменена)"
                    : $"{shift.Date:dd.MM.yy}\n{shift.ShiftName}\n{empName}";
            }

            isFirstRow = false;

            string formattedOrderNum = "—";
            string customer = "—";
            string orderName = "—";
            string itemName = "—";
            string operProp = "—";
            string materialText = "—";
            string techNote = "—";
            string qty = "—";
            string timeStartText = $"{start:dd.MM.yy H:mm}";
            string timeEndText = $"{end:dd.MM.yy H:mm}";
            string durationText = "—";
            string toolText = "—";
            string cuttingText = "—";
            string orderKey = "GAP_" + start.ToString("yyyyMMddHHmm");
            bool isJobIdle = false;

            if (job != null)
            {
                isJobIdle = job.IsIdleTime;
                orderKey = isJobIdle ? $"IDLE_{job.IdPlanJob}" : $"JOB_{job.IdPlanJob}";

                string orderNum = isJobIdle ? "—" : job.OrderNum;
                customer = isJobIdle ? "—" : job.CustomerName;
                orderName = isJobIdle ? $"⚙ {job.IdleTimeName}" : job.OrderName;

                itemName = (isJobIdle || string.IsNullOrEmpty(job.ItemName)) ? "—" : job.ItemName;
                operProp = (isJobIdle || string.IsNullOrEmpty(job.OperProp)) ? "—" : job.OperProp;
                materialText = isJobIdle ? "—" : job.FullMaterialText;
                techNote = (isJobIdle || string.IsNullOrEmpty(job.NoteManagerTech)) ? "—" : job.NoteManagerTech;

                formattedOrderNum = FormatOrderNumberWithTechNotes(orderNum, itemName, techNote);

                if (!isJobIdle)
                {
                    if (job.RunQtyFact <= 0)
                    {
                        qty = $"{job.RunQty:N0}";
                    }
                    else
                    {
                        qty = $"{(job.RunQty - job.RunQtyFact):N0}/{job.RunQty:N0}";
                    }
                }

                // 🌟 ВОЗВРАЩАЕМ РОДНОЕ СТАРЕЙШЕЕ ОТОБРАЖЕНИЕ ВРЕМЕНИ ДЛЯ ЗАКАЗОВ ИЗ БАЗЫ
                timeStartText = $"{job.DateBegin:dd.MM.yy H:mm}";
                timeEndText = $"{job.DateEnd:dd.MM.yy H:mm}";
                durationText = job.NormTime;
                toolText = isJobIdle ? "—" : job.ShortToolName;
                cuttingText = isJobIdle ? "—" : (job.CuttingPart > 1 ? "Да" : "Нет");
            }
            else
            {
                // Сценарий: Пустая смена персонала без заказов
                formattedOrderNum = "❌ НЕТ ЗАДАНИЯ";
                orderName = "Заказы не распределены диспетчером";

                TimeSpan gapDuration = end - start;
                durationText = $"{(int)gapDuration.TotalHours:D2}:{gapDuration.Minutes:D2}";
            }

            var row = new DataGridViewRow();
            row.CreateCells(dataGridViewPlan);

            // Заполнение ячеек 0 - 13
            row.Cells[0].Value = staffText;
            row.Cells[1].Value = formattedOrderNum;
            row.Cells[2].Value = customer;
            row.Cells[3].Value = orderName;
            row.Cells[4].Value = itemName;
            row.Cells[5].Value = operProp;
            row.Cells[6].Value = materialText;
            row.Cells[7].Value = techNote;
            row.Cells[8].Value = qty;
            row.Cells[9].Value = timeStartText;
            row.Cells[10].Value = timeEndText;
            row.Cells[11].Value = durationText;
            row.Cells[12].Value = toolText;
            row.Cells[13].Value = cuttingText;

            row.Cells[0].Tag = shiftKey;

            if (job != null && isJobIdle)
            {
                string horizKey = $"HORIZ_{orderKey}";
                for (int c = 1; c <= 7; c++) row.Cells[c].Tag = horizKey;
                for (int c = 8; c <= 13; c++) row.Cells[c].Tag = horizKey;
            }
            else
            {
                for (int c = 1; c <= 8; c++) row.Cells[c].Tag = $"COL{c}_{orderKey}";
                row.Cells[12].Tag = $"COL12_{orderKey}";
                row.Cells[13].Tag = $"COL13_{orderKey}";
            }

            row.Cells[9].Tag = $"COL9_{orderKey}";
            row.Cells[10].Tag = $"COL10_{orderKey}";
            row.Cells[11].Tag = $"COL11_{orderKey}";

            if (job == null)
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(253, 253, 253);
                row.DefaultCellStyle.ForeColor = Color.Gray;
            }
            else if (isJobIdle)
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
                row.DefaultCellStyle.ForeColor = Color.DimGray;
            }

            int baseHeight = 65;
            int nameLength = orderName.Length;
            int estimatedTextLines = (int)Math.Ceiling((double)nameLength / 20);
            if (estimatedTextLines > 2)
            {
                int calculatedHeight = 30 + (estimatedTextLines * 15);
                if (calculatedHeight > baseHeight) baseHeight = calculatedHeight;
            }

            row.Height = baseHeight;
            list.Add(row);
        }



        private void ApplySmartTimelineMerging()
        {
            if (dataGridViewPlan.Rows.Count == 0 || dataGridViewPlan.Columns.Count < 14) return;

            Font boldFont = new Font(dataGridViewPlan.Font, FontStyle.Bold);
            Font regularFont = new Font(dataGridViewPlan.Font, FontStyle.Regular);
            Font fontBig = new Font(new Font("Arial", 14), FontStyle.Regular);

            // -----------------------------------------------------------------
            // ШАГ 1: ВЕРТИКАЛЬНОЕ И ГОРИЗОНТАЛЬНОЕ СЛИЯНИЕ ЗАКАЗОВ (КОЛОНКИ 1 - 13)
            // -----------------------------------------------------------------
            int rIndex = 0;
            while (rIndex < dataGridViewPlan.Rows.Count)
            {
                string cell1Tag = dataGridViewPlan.Rows[rIndex].Cells[1].Tag?.ToString();
                int maxRowsMergedInThisStep = 1;

                if (cell1Tag != null && cell1Tag.StartsWith("HORIZ_"))
                {
                    string idleNameText = dataGridViewPlan.Rows[rIndex].Cells[3].Value?.ToString() ?? "⚙️ Технологический простой";

                    int idleVerticalCount = 1;
                    while (rIndex + idleVerticalCount < dataGridViewPlan.Rows.Count &&
                           dataGridViewPlan.Rows[rIndex + idleVerticalCount].Cells[1].Tag?.ToString() == cell1Tag)
                    {
                        idleVerticalCount++;
                    }

                    // Пул слияния текстовой части
                    GridHelper.MergeCells(dataGridViewPlan, idleNameText, rIndex, 1, idleVerticalCount, 7,
                                         dataGridViewPlan.Rows[rIndex].DefaultCellStyle.BackColor, dataGridViewPlan.Rows[rIndex].DefaultCellStyle.ForeColor, fontBig, StringAlignment.Center, StringAlignment.Center);

                    int[] extraCols = { 8, 9, 10, 11, 12, 13 };
                    foreach (int col in extraCols)
                    {
                        string orderText = (col == 12 || col == 13) ? "—" : (dataGridViewPlan.Rows[rIndex].Cells[col].Value?.ToString() ?? "");
                        GridHelper.MergeCells(dataGridViewPlan, orderText, rIndex, col, idleVerticalCount, 1,
                                             dataGridViewPlan.Rows[rIndex].DefaultCellStyle.BackColor, dataGridViewPlan.Rows[rIndex].DefaultCellStyle.ForeColor, regularFont, StringAlignment.Center, StringAlignment.Center);
                    }

                    if (idleVerticalCount > maxRowsMergedInThisStep) maxRowsMergedInThisStep = idleVerticalCount;
                }
                else
                {
                    // Слияние текстовой части, выработки, штампа и подрезки (1-8, 12-13)
                    int[] orderTextCols = { 1, 2, 3, 4, 5, 6, 7, 8, 12, 13 };
                    foreach (int col in orderTextCols)
                    {
                        int startOrderRow = rIndex;
                        string orderTag = dataGridViewPlan.Rows[rIndex].Cells[col].Tag?.ToString();
                        string orderText = dataGridViewPlan.Rows[rIndex].Cells[col].Value?.ToString() ?? "";

                        int count = 1;
                        while (rIndex + count < dataGridViewPlan.Rows.Count && dataGridViewPlan.Rows[rIndex + count].Cells[col].Tag?.ToString() == orderTag)
                        {
                            count++;
                        }

                        GridHelper.MergeCells(dataGridViewPlan, orderText, startOrderRow, col, count, 1, Color.White, Color.Black, regularFont, StringAlignment.Center, StringAlignment.Center);
                        if (count > maxRowsMergedInThisStep) maxRowsMergedInThisStep = count;
                    }

                    // Слияние временной зоны дат (9 - 11)
                    for (int col = 9; col <= 11; col++)
                    {
                        int startOrderRow = rIndex;
                        string orderTag = dataGridViewPlan.Rows[rIndex].Cells[col].Tag?.ToString();
                        string orderText = dataGridViewPlan.Rows[rIndex].Cells[col].Value?.ToString() ?? "";

                        int count = 1;
                        while (rIndex + count < dataGridViewPlan.Rows.Count && dataGridViewPlan.Rows[rIndex + count].Cells[col].Tag?.ToString() == orderTag)
                        {
                            count++;
                        }

                        GridHelper.MergeCells(dataGridViewPlan, orderText, startOrderRow, col, count, 1, Color.White, Color.Black, regularFont, StringAlignment.Center, StringAlignment.Center);
                        if (count > maxRowsMergedInThisStep) maxRowsMergedInThisStep = count;
                    }
                }

                rIndex += maxRowsMergedInThisStep;
            }

            // -----------------------------------------------------------------
            // ШАГ 2: КОРРЕКТНОЕ СЛИЯНИЕ КОЛОНКИ СМЕН И ИСПОЛНИТЕЛЕЙ (СТОЛБЕЦ 0)
            // -----------------------------------------------------------------
            int startStaffRow = 0;
            while (startStaffRow < dataGridViewPlan.Rows.Count)
            {
                string currentStaffTag = dataGridViewPlan.Rows[startStaffRow].Cells[0].Tag?.ToString();

                if (string.IsNullOrEmpty(currentStaffTag))
                {
                    startStaffRow++;
                    continue;
                }

                int staffMergedCount = 1;
                string validStaffText = dataGridViewPlan.Rows[startStaffRow].Cells[0].Value?.ToString();

                while (startStaffRow + staffMergedCount < dataGridViewPlan.Rows.Count)
                {
                    string nextStaffTag = dataGridViewPlan.Rows[startStaffRow + staffMergedCount].Cells[0].Tag?.ToString();
                    string nextStaffText = dataGridViewPlan.Rows[startStaffRow + staffMergedCount].Cells[0].Value?.ToString();

                    // 🌟 ИСПРАВЛЕНО: Сливаем ячейку смены исключительно по совпадению тега смены currentStaffTag.
                    // Теперь колонка исполнителя станет единым красивым монолитным блоком на всю длину смены!
                    if (currentStaffTag == nextStaffTag)
                    {
                        if ((string.IsNullOrEmpty(validStaffText) || validStaffText == "—") && !string.IsNullOrEmpty(nextStaffText) && nextStaffText != "—")
                        {
                            validStaffText = nextStaffText;
                        }
                        staffMergedCount++;
                    }
                    else
                    {
                        break;
                    }
                }

                if (string.IsNullOrEmpty(validStaffText) || validStaffText == "—")
                {
                    validStaffText = "Дежурная смена\nПерсонал не назначен";
                }

                GridHelper.MergeCells(dataGridViewPlan, validStaffText, startStaffRow, 0, staffMergedCount, 1, Color.White, Color.Black, boldFont, StringAlignment.Center, StringAlignment.Center);
                startStaffRow += staffMergedCount;
            }
        }



        private string FormatOrderNumberWithTechNotes(string originalOrderNum, string elementText, string techNotesText)
        {
            if (string.IsNullOrWhiteSpace(originalOrderNum))
                return originalOrderNum;

            string suffix = "";
            string elementLower = elementText?.ToLower() ?? "";
            string notesLower = techNotesText?.ToLower() ?? "";

            // 1. Проверка поля "Элемент" (пакет или коробка)
            if (elementLower.Contains("пакет"))
            {
                suffix += "\nпакет";
            }
            else if (elementLower.Contains("коробка") || elementLower.Contains("коробочн"))
            {
                suffix += "\nкоробка";
            }

            // 2. Универсальный поиск прогонов через регулярное выражение
            // Шаблон ищет: одну или несколько цифр (\d+), за которыми могут идти дефисы, буквы (й, ой, ый) и пробелы,
            // а затем обязательно идет корень "прогон"
            var runMatch = Regex.Match(notesLower, @"(\d+)(?:\s*[-—–]?\s*[а-яисмтекхў]*\s*)?прогон");

            if (runMatch.Success)
            {
                // Вытаскиваем только чистую цифру из первой группы захвата
                string runNumber = runMatch.Groups[1].Value;
                suffix += $"\n{runNumber} прогон";
            }
            // 3. Если прогона нет, но есть отметка о присутствии технолога
            else if (notesLower.Contains("с технологом"))
            {
                suffix += "\nтехнолог";
            }

            return $"{originalOrderNum.Trim()}{suffix}";
        }

        private string PrepareCellText(ShiftInfo s)
        {
            var sb = new StringBuilder();

            // 1 строка: План (с причинами отсутствия, если есть в данных)
            if (s.PlannedStaff.Any())
                sb.AppendLine(string.Join("\n", s.PlannedStaff));

            // 2 строка: На согласовании (Черновики)
            if (s.Drafts.Any())
                sb.AppendLine(/*"📝 " + */string.Join("\n", s.Drafts));

            // 3 строка: Утвержденные (Факт)
            if (s.Assignments.Any())
            {
                if (s.PlannedStaff.Any())
                {
                    sb.Append(/*"✅ " + */string.Join("\n", s.Assignments));
                }
                else
                {
                    sb.AppendLine(/*"✅ " + */string.Join("\n", s.Assignments));
                }
            }

            return sb.ToString();
        }


        private async Task StartLoadingStaffPlanningAsync()
        {
            cancelTokenSource?.Cancel();

            cancelTokenSource = new CancellationTokenSource();

            if (planComboBoxYear.SelectedIndex < 0 || planComboBoxMonth.SelectedIndex < 0 || planComboBoxAreas.SelectedIndex < 0) return;

            int year = Convert.ToInt32(planComboBoxYear.Text);
            int month = planComboBoxMonth.SelectedIndex + 1;
            int idArea = workAreaInfo[planComboBoxAreas.SelectedIndex].Id;

            DateTime startDate = new DateTime(year, month, 1);

            //Task task = new Task(() => LoadStaffPlanningAsync(cancelTokenSource.Token, startDate, endDate, idArea), cancelTokenSource.Token);
            //task.Start();

            //await LoadStaffPlanningAsync(cancelTokenSource.Token, startDate, endDate, idArea);
            await BuildPivotGrid(startDate, idArea);
        }

        public async Task BuildPivotGrid(DateTime monthStart, int areaId)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            Console.WriteLine("=== СТАРТ ДИАГНОСТИКИ ОБНОВЛЕНИЯ СЕТКИ ===");

            var service = new ReportStaffing(parameter.GetMySQLConnectionString());

            DateTime monthEnd = monthStart.AddMonths(1).AddDays(-1);
            
            long stepStart = sw.ElapsedMilliseconds;

            var reportData = await service.GetStaffingReportAsync(monthStart, monthEnd, areaId);

            long mysqlTime = sw.ElapsedMilliseconds - stepStart;
            Console.WriteLine($"Шаг 1.1: Запрос кадрового отчета (MySQL) занял: {mysqlTime} мс");


            // 1. ПЕРЕД СТАРТОМ foreach-циклов СКАЧИВАЕМ ЗАКАЗЫ ИЗ ВНЕШНЕЙ БАЗЫ С ТАЙМАУТОМ:
            var servicePlanning = new ValueOrders();

            string extConnStr = parameter.GetSQLServerConnectionString();

            stepStart = sw.ElapsedMilliseconds;
            List<ProductionJobCard> productionJobsList = await servicePlanning.GetProductionJobsForAllEquipsAsync(monthStart, monthEnd, extConnStr);
            long mssqlTime = sw.ElapsedMilliseconds - stepStart;
            Console.WriteLine($"Шаг 1.2: Запрос планов заказов (MS SQL) занял: {mssqlTime} мс");

            stepStart = sw.ElapsedMilliseconds;
            // Группируем заказы по оборудованию в Lookup для моментального поиска в памяти
            ILookup<int, ProductionJobCard> ordersLookup = productionJobsList != null
                ? productionJobsList.ToLookup(j => j.IdEquip)
                : null;
            Console.WriteLine($"Шаг 1.3: Группировка заказов в Lookup в памяти заняла: {sw.ElapsedMilliseconds - stepStart} мс");

            stepStart = sw.ElapsedMilliseconds;

            dataGridPlanning.SuspendLayout();

            dataGridPlanning.Columns.Clear();
            dataGridPlanning.Rows.Clear();

            Console.WriteLine($"Шаг 2: Очистка таблицы и SuspendLayout заняли: {sw.ElapsedMilliseconds - stepStart} мс");

            // Переменные для счетчиков тяжелых операций
            long totalCellAddAndTextTime = 0;
            long totalMergeCellsTime = 0;
            int totalCellsProcessed = 0;

            // 1. Создаем фиксированные столбцы
            dataGridPlanning.Columns.Add("Equip", "Оборудование");
            dataGridPlanning.Columns.Add("Shift", "Смена");

            dataGridPlanning.Columns["Shift"].Frozen = true;

            dataGridPlanning.Columns["Equip"].Width = 180;
            dataGridPlanning.Columns["Shift"].Width = 20;

            int columnFirst = dataGridPlanning.Rows.Add();
            int columnSecond = dataGridPlanning.Rows.Add();

            dataGridPlanning.Rows[columnSecond].Frozen = true;

            dataGridPlanning.Rows[columnFirst].MinimumHeight = 40;
            dataGridPlanning.Rows[columnSecond].MinimumHeight = 40;

            dataGridPlanning.Rows[columnFirst].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridPlanning.Rows[columnSecond].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            GridHelper.MergeCells(dataGridPlanning, "Рабочее место", 0, 0, 2, 1, Color.Gray, Color.White, dataGridPlanning.Font, StringAlignment.Center, StringAlignment.Center);
            GridHelper.MergeCells(dataGridPlanning, "Смена", 0, 1, 2, 1, Color.Gray, Color.White, dataGridPlanning.Font, StringAlignment.Center, StringAlignment.Center);

            dataGridPlanning.Rows[columnFirst].Cells[0].Value = "Рабочее место";
            dataGridPlanning.Rows[columnSecond].Cells[1].Value = "Смена";

            stepStart = sw.ElapsedMilliseconds;
            // 2. Создаем динамические столбцы для дней месяца (1, 2, 3...)
            for (int d = 1; d <= monthEnd.Day; d++)
            {
                DateTime headerDate = new DateTime(monthStart.Year, monthStart.Month, d);
                string headerText = headerDate.ToString("dd.MM.yyyy");

                var col = new DataGridViewTextBoxColumn();
                col.Name = $"day_{d}";
                col.HeaderText = headerText;
                col.Width = 300;
                col.DefaultCellStyle.WrapMode = DataGridViewTriState.True; // Разрешаем перенос строк
                dataGridPlanning.Columns.Add(col);

                int curCol = dataGridPlanning.Rows[columnFirst].Cells[$"day_{d}"].ColumnIndex;

                string fullDayName = headerDate.ToString("dddd", new CultureInfo("ru-RU"));
                string capitalizedDay = char.ToUpper(fullDayName[0]) + fullDayName.Substring(1);

                int russianIndex = ((int)headerDate.DayOfWeek == 0) ? 7 : (int)headerDate.DayOfWeek;

                Color color = Color.White;

                if (russianIndex >= 6)
                {
                    color = Color.DarkRed;
                }

                dataGridPlanning.Rows[columnFirst].Cells[curCol].Value = headerText;
                dataGridPlanning.Rows[columnSecond].Cells[curCol].Value = capitalizedDay;

                dataGridPlanning.Rows[columnFirst].Cells[curCol].Style.BackColor = Color.Gray;
                dataGridPlanning.Rows[columnFirst].Cells[curCol].Style.ForeColor = color;
                dataGridPlanning.Rows[columnFirst].Cells[curCol].Style.Font = new Font("Arial", 10, FontStyle.Bold);

                dataGridPlanning.Rows[columnSecond].Cells[curCol].Style.BackColor = Color.Gray;
                dataGridPlanning.Rows[columnSecond].Cells[curCol].Style.ForeColor = color;
                dataGridPlanning.Rows[columnSecond].Cells[curCol].Style.Font = new Font("Arial", 10, FontStyle.Bold);
            }

            Console.WriteLine($"Шаг 2.1: Добавление столбцов заняло: {sw.ElapsedMilliseconds - stepStart} мс");

            stepStart = sw.ElapsedMilliseconds;
            // 3. Заполняем строки (по 2 на каждую смену)
            var allEquip = reportData.SelectMany(d => d.Equipments)
                                     .GroupBy(e => new { e.Id, e.Name, e.Code })
                                     .ToList();

            Console.WriteLine($"Шаг 2.2: Группировка оборудования: {sw.ElapsedMilliseconds - stepStart} мс");

            stepStart = sw.ElapsedMilliseconds;

            // ===================================================================
            // 🌟 ОПТИМИЗАЦИЯ 1: ЖЕСТКО ВЫКЛЮЧАЕМ АВТОМАТИЧЕСКИЙ РАСЧЕТ РАЗМЕРОВ 🌟
            // ===================================================================
            dataGridPlanning.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dataGridPlanning.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dataGridPlanning.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;

            // Подготавливаем дефолтный стиль для строки заказов r2 один раз, чтобы не создавать его в цикле
            var r2Style = new DataGridViewCellStyle();
            r2Style.BackColor = Color.FromArgb(245, 245, 245);
            r2Style.Font = new Font(dataGridPlanning.Font.FontFamily, 8f, FontStyle.Italic);
            r2Style.ForeColor = Color.DarkSlateGray;

            // Списки для накопления строк перед добавлением (работает в десятки раз быстрее индивидуальных Rows.Add)
            var rowsToInsert = new List<DataGridViewRow>();

            // Структура для постобработки ячеек и мержинга, чтобы не дергать контрол во время создания строк
            var cellProcessingQueue = new List<Action>();

            foreach (var eq in allEquip)
            {
                // 🌟 ИСПРАВЛЕНО: Выбираем уникальные пары Id и Number для смен, чтобы разные графики не пересекались
                var shiftPairs = eq.SelectMany(s => s.Shifts)
                                   .Select(s => new { s.Id, s.Number })
                                   .Distinct()
                                   .ToList();

                int activeShiftsCount = shiftPairs.Count(x => x.Number != 0);
                int currentShiftNumber = 1;

                foreach (var shift in shiftPairs)
                {
                    if (shift.Number != 0)
                    {
                        // Создаем полноценные объекты строк WinForms в памяти БЕЗ обращения к контролу
                        var row1 = new DataGridViewRow();
                        row1.HeaderCell.Value = eq.Key.Id;

                        var row2 = new DataGridViewRow();
                        row2.HeaderCell.Value = eq.Key.Id;
                        row2.MinimumHeight = 40;

                        // Добавляем пустые ячейки согласно количеству колонок в таблице
                        row1.CreateCells(dataGridPlanning);
                        row2.CreateCells(dataGridPlanning);

                        // Заполняем базовые данные смены
                        row1.Cells[1].Value = shift.Number; // Колонка "Shift"
                        row2.Cells[1].Value = shift.Number; // Колонка "Shift"

                        row2.DefaultCellStyle = r2Style; // Присваиваем готовый Shared-стиль строке заказов

                        // Запоминаем текущие локальные переменные для лямбды
                        int currentShiftNumLocal = currentShiftNumber;
                        int sNumberLocal = shift.Number;
                        ulong sIdLocal = shift.Id; // 🌟 Локальный уникальный ID смены для замыкания
                        var currentEqKey = eq.Key;

                        // Помещаем логику заполнения данных по дням в очередь отложенной обработки
                        cellProcessingQueue.Add(() =>
                        {
                            int r1Index = row1.Index;
                            int r2Index = row2.Index;

                            if (activeShiftsCount == currentShiftNumLocal)
                            {
                                // Слияние ячеек по имени оборудования
                                GridHelper.MergeCells(dataGridPlanning, currentEqKey.Name, r1Index - (activeShiftsCount - 1) * 2, 0, activeShiftsCount * 2, 1, Color.Gray, Color.White, dataGridPlanning.Font, StringAlignment.Center, StringAlignment.Center);
                                row2.Tag = "LastEquipRow"; // Маркируем нижнюю строку станка для оранжевой линии
                            }

                            GridHelper.MergeCells(dataGridPlanning, sNumberLocal.ToString(), r1Index, 1, 2, 1, Color.Gray, Color.White, dataGridPlanning.Font, StringAlignment.Center, StringAlignment.Center);

                            // Цикл по дням месяца
                            foreach (var dayData in reportData)
                            {
                                totalCellsProcessed++;
                                int dayNum = dayData.Date.Day;
                                string colName = $"day_{dayNum}";

                                // 🌟 СИНХРОНИЗАЦИЯ: Ищем смену строго по уникальному Id (shift.Id) вместо номера
                                var currentShiftData = dayData.Equipments
                                    .FirstOrDefault(e => e.Id == currentEqKey.Id)?
                                    .Shifts.FirstOrDefault(s => s.Id == sIdLocal);

                                if (currentShiftData != null)
                                {
                                    var cellTag = Tuple.Create((ulong)currentEqKey.Id, (ulong)sIdLocal);

                                    // =================================================================
                                    // СТРОКА 1: Сотрудники + комментарий к персоналу
                                    // =================================================================
                                    var cell1 = dataGridPlanning.Rows[r1Index].Cells[colName];
                                    string staffText = PrepareCellText(currentShiftData);

                                    if (!string.IsNullOrWhiteSpace(currentShiftData.StaffComment))
                                    {
                                        staffText = string.IsNullOrWhiteSpace(staffText)
                                            ? $"💬 {currentShiftData.StaffComment}"
                                            : $"{staffText}💬 {currentShiftData.StaffComment}";
                                        cell1.ToolTipText = currentShiftData.StaffComment;
                                    }

                                    cell1.Value = staffText;
                                    cell1.Tag = cellTag;

                                    if (_sharedStyles.TryGetValue(currentShiftData.StatusCode, out DataGridViewCellStyle targetStyle))
                                    {
                                        cell1.Style = targetStyle;
                                    }

                                    // =================================================================
                                    // СТРОКА 2: Заказы MES + комментарий к заказам/смене
                                    // =================================================================
                                    var orderCell = dataGridPlanning.Rows[r2Index].Cells[colName];
                                    orderCell.Tag = cellTag; // Сохраняем тот же Tag, чтобы клик по строке заказов знал станок и смену!

                                    string orderDisplayText = "—";

                                    if (productionJobsList == null)
                                    {
                                        orderDisplayText = "";
                                        orderCell.Style.ForeColor = Color.IndianRed;
                                    }
                                    else if (!string.IsNullOrEmpty(currentEqKey.Code) && int.TryParse(currentEqKey.Code, out int externalEquipId))
                                    {
                                        DateTime shiftStartDT = dayData.Date.Date.Add(currentShiftData.TimeStart);
                                        DateTime shiftEndDT = currentShiftData.TimeEnd < currentShiftData.TimeStart
                                            ? dayData.Date.Date.AddDays(1).Add(currentShiftData.TimeEnd)
                                            : dayData.Date.Date.Add(currentShiftData.TimeEnd);

                                        var equipJobs = ordersLookup[externalEquipId];
                                        var activeJobsInShift = equipJobs
                                            .Where(j => j.DateBegin < shiftEndDT && j.DateEnd > shiftStartDT)
                                            .Select(j => new ShortOrderView(j).DisplayText)
                                            .ToList();

                                        if (activeJobsInShift.Count > 0)
                                            orderDisplayText = string.Join("\n", activeJobsInShift);
                                    }

                                    // Если есть комментарий к второй строке (заказам) — добавляем его!
                                    if (!string.IsNullOrWhiteSpace(currentShiftData.OrderComment))
                                    {
                                        orderDisplayText = (orderDisplayText == "—" || string.IsNullOrWhiteSpace(orderDisplayText))
                                            ? $"💬 {currentShiftData.OrderComment}"
                                            : $"{orderDisplayText}\n💬 {currentShiftData.OrderComment}";
                                        orderCell.ToolTipText = currentShiftData.OrderComment;
                                    }

                                    orderCell.Value = orderDisplayText;
                                }
                            }
                        });

                        // Добавляем подготовленные строки в промежуточный список
                        rowsToInsert.Add(row1);
                        rowsToInsert.Add(row2);

                        currentShiftNumber++;
                    }
                }
            }


            // 🌟 ОПТИМИЗАЦИЯ 2: МАССИВНЫЙ ОДНОКРАТНЫЙ ВПРЫСК СТРОК В ТАБЛИЦУ (Rows.AddRange) 🌟
            // Это ускоряет работу в потоке UI примерно в 5 раз!
            dataGridPlanning.Rows.AddRange(rowsToInsert.ToArray());

            // Выполняем заполнение текстов, раскраску и MergeCells для уже добавленных строк
            long mergeStart = sw.ElapsedMilliseconds;
            foreach (var processAction in cellProcessingQueue)
            {
                processAction();
            }
            totalMergeCellsTime = sw.ElapsedMilliseconds - mergeStart;

            long loopTime = sw.ElapsedMilliseconds - stepStart;
            Console.WriteLine($"Шаг 3.1: Всего ячеек обработано: {totalCellsProcessed} шт.");
            Console.WriteLine($"Шаг 3.2: Суммарное время прохода всех ячеек, ФИО и Заказов: {loopTime - totalMergeCellsTime} мс");
            Console.WriteLine($"Шаг 3.3: Суммарное время работы GridHelper.MergeCells: {totalMergeCellsTime} мс");
            Console.WriteLine($"Шаг 3.4: Полный проход циклов занял: {loopTime} мс");

            // 🌟 ОПТИМИЗАЦИЯ 3: ВОЗВРАЩАЕМ ОТРИСОВКУ ЕДИНЫМ КАДРОМ 🌟
            dataGridPlanning.ResumeLayout(true);

            long resumeTime = sw.ElapsedMilliseconds - stepStart - loopTime;
            Console.WriteLine($"Шаг 4: Метод ResumeLayout(true) (Рендеринг Windows) занял: {resumeTime} мс");

            sw.Stop();
            Console.WriteLine($"=== ИТОГО: Полное время выполнения метода: {sw.ElapsedMilliseconds:F1} мс ===");

            // Автоматическая высота строк под контент
            //dataGridPlanning.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            dataGridPlanning.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridPlanning.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dataGridPlanning.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;

            if (_editShift)
            {
                RestoreLastSelectedCell();

                _editShift = false;
            }
            else
            {
                ScrollToCurrentDay();
            }
        }


        





        public async Task BuildPivotGrid1111111(DateTime monthStart, int areaId)
        {
            //ConnectionParameter parameter = new ConnectionParameter();

            var service = new ReportStaffing(parameter.GetMySQLConnectionString());

            DateTime monthEnd = monthStart.AddMonths(1).AddDays(-1);

            var reportData = await service.GetStaffingReportAsync(monthStart, monthEnd, areaId);

            dataGridPlanning.SuspendLayout();

            dataGridPlanning.Columns.Clear();
            dataGridPlanning.Rows.Clear();

            // 1. Создаем фиксированные столбцы
            dataGridPlanning.Columns.Add("Equip", "Оборудование");
            dataGridPlanning.Columns.Add("Shift", "Смена");

            dataGridPlanning.Columns["Shift"].Frozen = true;

            dataGridPlanning.Columns["Equip"].Width = 180;
            dataGridPlanning.Columns["Shift"].Width = 20;

            //dataGridPlanning.Columns["Equip"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomCenter;
            //dataGridPlanning.Columns["Shift"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomCenter;

            int columnFirst = dataGridPlanning.Rows.Add();
            int columnSecond = dataGridPlanning.Rows.Add();

            dataGridPlanning.Rows[columnSecond].Frozen = true;

            dataGridPlanning.Rows[columnFirst].MinimumHeight = 40;
            dataGridPlanning.Rows[columnSecond].MinimumHeight = 40;

            dataGridPlanning.Rows[columnFirst].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridPlanning.Rows[columnSecond].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            GridHelper.MergeCells(dataGridPlanning, "Рабочее место", 0, 0, 2, 1, Color.Gray, Color.White, dataGridPlanning.Font, StringAlignment.Center, StringAlignment.Center);
            GridHelper.MergeCells(dataGridPlanning, "Смена", 0, 1, 2, 1, Color.Gray, Color.White, dataGridPlanning.Font, StringAlignment.Center, StringAlignment.Center);

            dataGridPlanning.Rows[columnFirst].Cells[0].Value = "Рабочее место";
            dataGridPlanning.Rows[columnSecond].Cells[1].Value = "Смена";

            // 2. Создаем динамические столбцы для дней месяца (1, 2, 3...)
            for (int d = 1; d <= monthEnd.Day; d++)
            {
                DateTime headerDate = new DateTime(monthStart.Year, monthStart.Month, d);
                string headerText = headerDate.ToString("dd.MM.yyyy");

                var col = new DataGridViewTextBoxColumn();
                col.Name = $"day_{d}";
                col.HeaderText = headerText;
                col.Width = 300;
                col.DefaultCellStyle.WrapMode = DataGridViewTriState.True; // Разрешаем перенос строк
                dataGridPlanning.Columns.Add(col);

                int curCol = dataGridPlanning.Rows[columnFirst].Cells[$"day_{d}"].ColumnIndex;

                //GridHelper.MergeCells(dataGridPlanning, "Смена", 0, curCol, 1, 1, Color.Gray);
                //GridHelper.MergeCells(dataGridPlanning, "Смена", 1, curCol, 1, 1, Color.Gray);

                string fullDayName = headerDate.ToString("dddd", new CultureInfo("ru-RU"));
                string capitalizedDay = char.ToUpper(fullDayName[0]) + fullDayName.Substring(1);

                int russianIndex = ((int)headerDate.DayOfWeek == 0) ? 7 : (int)headerDate.DayOfWeek;

                Color color = Color.White;

                if (russianIndex >= 6)
                {
                    color = Color.DarkRed;
                }

                dataGridPlanning.Rows[columnFirst].Cells[curCol].Value = headerText;
                dataGridPlanning.Rows[columnSecond].Cells[curCol].Value = capitalizedDay;

                dataGridPlanning.Rows[columnFirst].Cells[curCol].Style.BackColor = Color.Gray;
                dataGridPlanning.Rows[columnFirst].Cells[curCol].Style.ForeColor = color;
                dataGridPlanning.Rows[columnFirst].Cells[curCol].Style.Font = new Font("Arial", 10, FontStyle.Bold);

                dataGridPlanning.Rows[columnSecond].Cells[curCol].Style.BackColor = Color.Gray;
                dataGridPlanning.Rows[columnSecond].Cells[curCol].Style.ForeColor = color;
                dataGridPlanning.Rows[columnSecond].Cells[curCol].Style.Font = new Font("Arial", 10, FontStyle.Bold);
            }

            // 3. Заполняем строки (по 2 на каждую смену)
            // Группируем всё оборудование, чтобы знать список смен
            var allEquip = reportData.SelectMany(d => d.Equipments)
                                     .GroupBy(e => new { e.Id, e.Name })
                                     .ToList();

            foreach (var eq in allEquip)
            {
                // Для каждой смены оборудования создаем 2 строки
                var shiftNames = eq.SelectMany(s => s.Shifts).Select(s => s.Number).Distinct().ToList();
                int activeShiftsCount = shiftNames.Count(x => x != 0);
                int currentShiftNumber = 1;

                int firstRow = 0;

                foreach (var sName in shiftNames)
                {
                    if (sName != 0)
                    {
                        // Строка 1: Инфо о сотрудниках
                        int r1 = dataGridPlanning.Rows.Add(eq.Key.Id);
                        dataGridPlanning.Rows[r1].HeaderCell.Value = eq.Key.Id;
                        //dataGridPlanning.Rows[r1].HeaderCell.Tag = eq.SelectMany(s => s.Shifts).Select(s => s.Number);
                        
                        // Строка 2: Пустая (для будущего)
                        int r2 = dataGridPlanning.Rows.Add(eq.Key.Id);
                        dataGridPlanning.Rows[r2].HeaderCell.Value = eq.Key.Id;

                        dataGridPlanning.Rows[r2].MinimumHeight = 2;

                        if (currentShiftNumber == 1)
                        {
                            firstRow = r1;
                        }

                        if (activeShiftsCount == currentShiftNumber)
                        {
                            GridHelper.MergeCells(dataGridPlanning, eq.Key.Name, firstRow, 0, shiftNames.Count(x => x != 0) * 2, 1, Color.Gray, Color.White, dataGridPlanning.Font, StringAlignment.Center, StringAlignment.Center);

                            dataGridPlanning.Rows[r2].Tag = "LastEquipRow";
                        }

                        GridHelper.MergeCells(dataGridPlanning, sName.ToString(), r1, 1, 2, 1, Color.Gray, Color.White, dataGridPlanning.Font, StringAlignment.Center, StringAlignment.Center);

                        //dataGridPlanning.Rows[r1].Cells["Equip"].Value = eq.Key.Name;
                        dataGridPlanning.Rows[r1].Cells["Shift"].Value = sName;
                        //dataGridPlanning.Rows[r1].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 255);

                        //dataGridPlanning.Rows[r2].Cells["Equip"].Value = eq.Key.Name;
                        dataGridPlanning.Rows[r2].Cells["Shift"].Value = sName;
                        dataGridPlanning.Rows[r2].DefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);

                        // Заполняем данные по дням для этой смены
                        foreach (var dayData in reportData)
                        {
                            int dayNum = dayData.Date.Day;
                            var currentEq = dayData.Equipments.FirstOrDefault(e => e.Id == eq.Key.Id);
                            var currentShift = currentEq?.Shifts.FirstOrDefault(s => s.Number == sName);

                            if (currentShift != null)
                            {
                                var cell = dataGridPlanning.Rows[r1].Cells[$"day_{dayNum}"];

                                cell.Value = PrepareCellText(currentShift);

                                int statusCode = currentShift.StatusCode;

                                if (_cellStyles.TryGetValue(statusCode, out DataGridViewCellStyle targetStyle))
                                {
                                    cell.Style = targetStyle;
                                }
                            }
                        }

                        currentShiftNumber++;
                    }
                }
            }

            dataGridPlanning.ResumeLayout(true);

            //dataGridPlanning.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            if (_editShift)
            {
                RestoreLastSelectedCell();

                _editShift = false;
            }
            else
            {
                ScrollToCurrentDay();
            }
        }

        private async Task UpdateShiftsDefinitionAsync()
        {
            ConnectionParameter parameter = new ConnectionParameter();

            shiftDefinitions?.Clear();

            ShiftService shiftsDefinitionService = new ShiftService(parameter.GetMySQLConnectionString());

            shiftDefinitions = await shiftsDefinitionService.GetAllShiftsAsync();

            await AddShiftsDefinitionToListView();

            listViewShiftsDef.SelectedItems.Clear();
            listViewShiftsDef.FocusedItem = null;
        }

        private void AdjustColumnWidths(MaterialListView listView)
        {
            if (listView.Columns.Count == 0) return;

            listView.BeginUpdate();

            // Подстраиваем все колонки по содержимому и заголовкам
            /*foreach (ColumnHeader column in listView.Columns)
            {
                column.Width = -1;
            }*/

            //listView.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);

            /*for (int i = 0; i < listView.Columns.Count; i++)
            {
                listView.Columns[i].Width = -1;
            }*/

            // Растягиваем последнюю колонку на оставшуюся ширину
            listView.Columns[listView.Columns.Count - 1].Width = -2;

            listView.EndUpdate();
        }


        private async Task AddShiftsDefinitionToListView()
        {
            if (shiftDefinitions == null) return;

            listViewShiftsDef.Items.Clear();

            int index = 1;

            foreach (var shift in shiftDefinitions)
            {
                ListViewItem lvItem = new ListViewItem();

                string startTime = (shift.ShiftNumber == 0) ? "" : shift.StartTime.ToString(@"hh\:mm");
                string endTime = (shift.ShiftNumber == 0) ? "" : shift.EndTime.ToString(@"hh\:mm");

                TimeSpan duration = (shift.ShiftNumber == 0) ? TimeSpan.Zero : (shift.EndTime - shift.StartTime);

                if (duration < TimeSpan.Zero)
                {
                    duration += TimeSpan.FromDays(1); // Прибавляем 24 часа
                }

                string durationStr = (shift.ShiftNumber == 0) ? "" : "Продолжительность  смены: " + duration.ToString(@"hh\:mm");

                lvItem.Text = index.ToString();
                lvItem.SubItems.Add(shift.ShiftNumber.ToString());
                lvItem.SubItems.Add(shift.Name);
                lvItem.SubItems.Add(startTime);
                lvItem.SubItems.Add(endTime);
                lvItem.SubItems.Add(durationStr);

                listViewShiftsDef.Items.Add(lvItem);

                index++;
            }


            AdjustColumnWidths(listViewShiftsDef);
        }

        private async Task UpdateScheduleCycle()
        {
            ConnectionParameter parameter = new ConnectionParameter();

            scheduleCycles?.Clear();

            ScheduleTemplateService scheduleTemplate = new ScheduleTemplateService(parameter.GetMySQLConnectionString());

            scheduleCycles = await scheduleTemplate.GetAllCyclesAsync();

            await AddScheduleCycleToListView();
        }

        private async Task AddScheduleCycleToListView()
        {
            if (scheduleCycles == null) return;

            listViewShiftCycle.Items.Clear();

            int index = 1;

            foreach (var cycle in scheduleCycles)
            {
                ListViewItem lvItem = new ListViewItem();

                string template = string.Empty;

                foreach (var item in cycle.Items)
                {
                    template += item.DayNumber + ": " + item.ShiftName.Substring(0, 1) + "; ";
                }

                lvItem.Text = index.ToString();
                lvItem.SubItems.Add(cycle.Name);
                lvItem.SubItems.Add(cycle.CycleLength.ToString());
                lvItem.SubItems.Add(template);

                listViewShiftCycle.Items.Add(lvItem);

                index++;
            }

            AdjustColumnWidths(listViewShiftCycle);

        }

        private async Task UpdateScheduleTemplate()
        {
            ConnectionParameter parameter = new ConnectionParameter();

            scheduleTemplates?.Clear();

            ScheduleTemplateService scheduleTemplate = new ScheduleTemplateService(parameter.GetMySQLConnectionString());

            scheduleTemplates = await scheduleTemplate.GetAllTemplatesAsync();

            await AddScheduleTemplateToListView();
        }

        private string GetTargetTypeDisplayName(ScheduleTargetType targetType)
        {
            var pair = _targetTypeMapping.FirstOrDefault(x => x.Value == targetType);
            if (!string.IsNullOrEmpty(pair.Key))
            {
                return pair.Key;
            }

            // Если вдруг в базе пришло что-то нестандартное, возвращаем как есть
            return null;
        }


        private async Task AddScheduleTemplateToListView()
        {
            if (scheduleTemplates == null) return;

            listViewShiftTemplate.Items.Clear();

            int index = 1;

            foreach (var template in scheduleTemplates)
            {
                ListViewItem lvItem = new ListViewItem();

                lvItem.Text = index.ToString();
                lvItem.SubItems.Add(template.Name);
                lvItem.SubItems.Add(template.CycleName);
                lvItem.SubItems.Add(template.BaseDate.ToString("dd.MM.yyyy"));
                //lvItem.SubItems.Add(template.TargetTypeRaw);
                lvItem.SubItems.Add(GetTargetTypeDisplayName(template.TargetType));

                listViewShiftTemplate.Items.Add(lvItem);

                index++;
            }

            AdjustColumnWidths(listViewShiftTemplate);
        }

        private async void materialTabControl1_SelectedIndexChangedAsync(object sender, EventArgs e)
        {
            TabPage page = materialTabControl1.SelectedTab;

            string namePage = page.Text;

            this.Text = "Производственный план - " + namePage/* + " (" + index + ")"*/;

            await UpdateWorkAreasAsync();

            //if (index == 0)
            if (page == tabPage1)
            {
                dataGridPlanning.Rows.Clear();
                dataGridPlanning.Columns.Clear();
                
                planComboBoxAreas.SelectedIndexChanged -= planComboBoxAreas_SelectedIndexChanged;

                planComboBoxAreas.DataSource = null;
                planComboBoxAreas.Items.Clear();

                planComboBoxAreas.DataSource = workAreaInfo;
                planComboBoxAreas.DisplayMember = "Name";
                planComboBoxAreas.ValueMember = "Id";

                planComboBoxAreas.SelectedIndex = -1;

                planComboBoxAreas.SelectedIndexChanged += planComboBoxAreas_SelectedIndexChanged;

                /*for (int i = 0; i < workAreaInfo.Count; i++)
                {
                    planComboBoxAreas.Items.Add(workAreaInfo[i].Name);
                }*/
            }

            if (page == tabPage2)
            {
                dataGridViewPlan.Rows.Clear();
                dataGridViewPlan.Columns.Clear();

                workPlanEquipComboBox.SelectedIndexChanged -= workPlanEquipComboBox_SelectedIndexChanged;
                //workPlanAreaComboBox.Items.Clear();
                workPlanEquipComboBox.DataSource = null;
                workPlanEquipComboBox.Items.Clear();

                workPlanAreaComboBox.DataSource = null;
                workPlanAreaComboBox.Items.Clear();

                workPlanAreaComboBox.DataSource = workAreaInfo;
                workPlanAreaComboBox.DisplayMember = "Name";
                workPlanAreaComboBox.ValueMember = "Id";

                workPlanAreaComboBox.SelectedIndex = -1;

                workPlanEquipComboBox.SelectedIndexChanged += workPlanEquipComboBox_SelectedIndexChanged;

                /*for (int i = 0; i < workAreaInfo.Count; i++)
                {
                    workPlanAreaComboBox.Items.Add(workAreaInfo[i].Name);
                }*/
            }

            if (page == tabPage4)
            {
                SetVisibleButtonsEmployeePage();
                await UpdateUsersShortInfo();
                await LoadPositions();
                await LoadUserListToListBox();
            }

            if (page == tabPage5)
            {
                await LoadAreaListToListBox();
            }

            if (page == tabPage6)
            {
                await UpdateDataTab();
            }

            if (page == tabPage7)
            {
                await LoadUsersModerationGridAsync();
            }

            if (page == tabPage8)
            {
                await LoadDraftsGridAsync();
            }

            if (page == tabPage9)
            {
                await LoadMyProfileTabAsync();
            }
        }

        

        private async void materialButton2_ClickAsync(object sender, EventArgs e)
        {
            await StartLoadingStaffPlanningAsync();
        }

        private void dataGridPlanning_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            // Игнорируем заголовки строк и столбцов
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            // Проверяем, выделена ли ячейка в данный момент
            if (e.State.HasFlag(DataGridViewElementStates.Selected))
            {
                // 1. Получаем текущий цвет ячейки (или цвет по умолчанию для этого столбца/таблицы)
                Color cellColor = e.CellStyle.BackColor;
                if (cellColor.IsEmpty || cellColor == Color.Empty)
                {
                    cellColor = dataGridPlanning.DefaultCellStyle.BackColor;
                }

                // 2. Создаем временную кисть с оригинальным цветом ячейки для закрашивания фона
                using (SolidBrush bgBrush = new SolidBrush(cellColor))
                {
                    // Закрашиваем фон, чтобы скрыть стандартное синее выделение
                    e.Graphics.FillRectangle(bgBrush, e.CellBounds);
                }

                // 3. Отрисовываем только содержимое (текст, иконки), исключая стандартный фон и рамку
                e.Paint(e.CellBounds, DataGridViewPaintParts.ContentForeground | DataGridViewPaintParts.Focus);

                // 4. Рисуем кастомный контур выделения
                using (Pen strokePen = new Pen(Color.DarkOrange, 2))
                {
                    Rectangle rect = e.CellBounds;
                    rect.Width -= 1;
                    rect.Height -= 1;

                    e.Graphics.DrawRectangle(strokePen, rect);
                }

                // Сообщаем системе, что ячейка отрисована полностью
                e.Handled = true;
            }
        }

        private void dataGridPlanning_SelectionChanged(object sender, EventArgs e)
        {
            // Проверяем каждую ячейку, которую пытается выделить пользователь
            foreach (DataGridViewCell cell in dataGridPlanning.SelectedCells)
            {
                // Условие: индекс строки меньше 2 ИЛИ индекс столбца меньше 2
                if (cell.RowIndex < 2 || cell.ColumnIndex < 2)
                {
                    // Мгновенно снимаем выделение
                    cell.Selected = false;
                }
            }
        }

        private void workPlanAreaComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            workPlanEquipComboBox.SelectedIndexChanged -= workPlanEquipComboBox_SelectedIndexChanged;

            workPlanEquipComboBox.DataSource = null;
            workPlanEquipComboBox.Items.Clear();

            if (workPlanAreaComboBox.SelectedItem is WorkAreaInfo workArea)
            {
                List<EquipmentShortInfo> equipments = workArea.Equipments.Where(equipment => equipment.Code != "" && (equipment.DecommissionedAt == null || equipment.DecommissionedAt > DateTime.Now)).ToList();

                workPlanEquipComboBox.DataSource = equipments;
                workPlanEquipComboBox.DisplayMember = "Name";
                workPlanEquipComboBox.ValueMember = "Id";

                workPlanEquipComboBox.SelectedIndex = -1;

                workPlanEquipComboBox.SelectedIndexChanged += workPlanEquipComboBox_SelectedIndexChanged;
            }

            /*int areaID = workPlanAreaComboBox.SelectedIndex;

            for (int i = 0; i < workAreaInfo[areaID].Equipments.Count; i++)
            {
                workPlanEquipComboBox.Items.Add(workAreaInfo[areaID].Equipments[i].Name);
            }*/
        }

        private async void workPlanEquipComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            await ViewPlanForEquipAsync();
        }

        private async void planComboBoxAreas_SelectedIndexChanged(object sender, EventArgs e)
        {
            await StartLoadingStaffPlanningAsync();
        }

        private async void planComboBoxMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            await StartLoadingStaffPlanningAsync();
        }

        private async void planComboBoxYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            await StartLoadingStaffPlanningAsync();
        }

        private void ScrollToCurrentDay()
        {
            // 1. Проверяем, что выбранный в фильтре месяц и год совпадают с текущей датой [2026-09-12]
            // Замените cmbMonth и cmbYear на ваши элементы управления (или переменные) фильтра дат
            int selectedMonth = planComboBoxMonth.SelectedIndex + 1;
            int selectedYear = Convert.ToInt32(planComboBoxYear.Text);

            DateTime now = DateTime.Now; // [2026-09-12]

            if (selectedMonth == now.Month && selectedYear == now.Year)
            {
                // 2. Формируем имя колонки для текущего дня (например, "day_12")
                string currentDayColumnName = $"day_{now.Day}";

                if (dataGridPlanning.Columns.Contains(currentDayColumnName))
                {
                    int columnIndex = dataGridPlanning.Columns[currentDayColumnName].Index;

                    // 3. Гарантируем, что ячейка видна на экране (прокрутка по горизонтали)
                    dataGridPlanning.FirstDisplayedScrollingColumnIndex = columnIndex;
                }
            }
        }
        private void RestoreLastSelectedCell()
        {
            // Замораживаем отрисовку формы, чтобы скрыть переходные процессы скролла
            dataGridPlanning.SuspendLayout();

            try
            {
                // 1. ВОССТАНАВЛИВАЕМ ВЕРТИКАЛЬНЫЙ СКРОЛЛ СТРОК
                if (_firstVisibleRowIndex >= 0 && _firstVisibleRowIndex < dataGridPlanning.Rows.Count)
                {
                    dataGridPlanning.FirstDisplayedScrollingRowIndex = _firstVisibleRowIndex;
                }

                // 2. 🌟 ВОССТАНАВЛИВАЕМ ГОРИЗОНТАЛЬНЫЙ СКРОЛЛ ТОЧНО В ПИКСЕЛЯХ 🌟
                // Это железно вернет левый край таблицы на то же самое место без микро-прыжков!
                if (_horizontalPixelOffset >= 0)
                {
                    dataGridPlanning.HorizontalScrollingOffset = _horizontalPixelOffset;
                }

                // 3. ВОССТАНАВЛИВАЕМ ВЫДЕЛЕНИЕ НА РЕДАКТИРУЕМУЮ ЯЧЕЙКУ
                if (_lastSelectedRowIndex >= 0 && _lastSelectedRowIndex < dataGridPlanning.Rows.Count &&
                    _lastSelectedColumnIndex >= 0 && _lastSelectedColumnIndex < dataGridPlanning.Columns.Count)
                {
                    dataGridPlanning.ClearSelection();

                    dataGridPlanning.CurrentCell = dataGridPlanning.Rows[_lastSelectedRowIndex].Cells[_lastSelectedColumnIndex];
                    dataGridPlanning.Rows[_lastSelectedRowIndex].Cells[_lastSelectedColumnIndex].Selected = true;
                }
            }
            catch (Exception)
            {
                // Страховочный блок на случай изменения размеров колонок динамически
            }
            finally
            {
                // Возвращаем отрисовку сетки
                dataGridPlanning.ResumeLayout();
            }
        }


        private async void dataGridPlanning_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!UserSession.CanAssignStaff)
            {
                /*MessageBox.Show(
                    "Просмотр и редактирование карточки смены доступны только Мастеру, Начальнику или Диспетчеру.\n" +
                    "Пожалуйста, авторизуйтесь под соответствующей учётной записью.",
                    "Доступ ограничен",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);*/
                return;
            }

            if (e.RowIndex >= 2 && e.ColumnIndex >= 2)
            {
                var cell = dataGridPlanning.Rows[e.RowIndex].Cells[e.ColumnIndex];

                // Проверяем, что в Tag лежит наш Tuple
                if (cell.Tag is Tuple<ulong, ulong> targetIds)
                {
                    int targetRow = e.RowIndex;
                    int targetCol = e.ColumnIndex;

                    _lastSelectedRowIndex = e.RowIndex;
                    _lastSelectedColumnIndex = e.ColumnIndex;

                    _firstVisibleRowIndex = dataGridPlanning.FirstDisplayedScrollingRowIndex;
                    //_firstVisibleColumnIndex = dataGridPlanning.FirstDisplayedScrollingColumnIndex;
                    _horizontalPixelOffset = dataGridPlanning.HorizontalScrollingOffset;

                    ulong equipmentId = targetIds.Item1; // ID выбранного станка
                    ulong shiftId = targetIds.Item2;      // Точный уникальный ID (индекс) смены

                    string columnNameDate = dataGridPlanning.Columns[targetCol].HeaderText;

                    // Вызываем процедуру карточки смены, передавая точный shiftId!
                    DialogResult result = DialogResult.Cancel;

                    await Task.Delay(100);

                    EditShiftForm form = new EditShiftForm(Convert.ToDateTime(columnNameDate), shiftId, equipmentId);
                    result = form.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        _editShift = true;

                        await StartLoadingStaffPlanningAsync();
                        Thread.Sleep(200);
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private ContextMenuStrip _gridContextMenu;

        private void InitGridContextMenu()
        {
            _gridContextMenu = new ContextMenuStrip();

            var openShiftCard = new ToolStripMenuItem("Открыть");
            openShiftCard.Click += async (s, e) => await EditCurrentCellCommentAsync();
            _gridContextMenu.Items.Add(openShiftCard);

            var itemComment = new ToolStripMenuItem("💬 Комментарий");
            itemComment.Click += async (s, e) => await EditCurrentCellCommentAsync();
            _gridContextMenu.Items.Add(itemComment);

            dataGridPlanning.ContextMenuStrip = _gridContextMenu;
        }
        private void dataGridPlanning_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 2 && e.ColumnIndex >= 2)
            {
                if (_gridContextMenu == null) InitGridContextMenu();

                dataGridPlanning.ClearSelection();
                dataGridPlanning.CurrentCell = dataGridPlanning.Rows[e.RowIndex].Cells[e.ColumnIndex];
                dataGridPlanning.Rows[e.RowIndex].Cells[e.ColumnIndex].Selected = true;

                _gridContextMenu.Enabled = UserSession.CanAssignStaff;
            }
        }
        private async Task EditCurrentCellCommentAsync()
        {
            if (!UserSession.CanAssignStaff) return;

            var cell = dataGridPlanning.CurrentCell;
            if (cell == null || cell.RowIndex < 2 || cell.ColumnIndex < 2) return;
            if (!(cell.Tag is Tuple<ulong, ulong> tag)) return;

            ulong equipId = tag.Item1;
            ulong shiftId = tag.Item2;

            // Берём дату прямо из HeaderText выбранной колонки (как при открытии EditShiftForm)
            string columnNameDate = dataGridPlanning.Columns[cell.ColumnIndex].HeaderText;
            DateTime targetDate = Convert.ToDateTime(columnNameDate).Date;

            // Чётные строки (2, 4, 6...) — верхняя строка персонала, нечётные (3, 5, 7...) — нижняя строка заказов
            string rowType = (cell.RowIndex % 2 == 0) ? "staff" : "order";
            string title = rowType == "staff" ? "Комментарий к персоналу" : "Комментарий к заказам / смене";

            string currentComment = cell.ToolTipText ?? "";
            string newComment = Microsoft.VisualBasic.Interaction.InputBox(
                $"Введите комментарий на {targetDate:dd.MM.yyyy}:\n(Оставьте поле пустым и нажмите ОК, чтобы удалить комментарий)",
                title,
                currentComment);

            // Если пользователь нажал "Отмена" или ничего не менял — выходим
            if (newComment == currentComment) return;

            var service = new ReportStaffing(parameter.GetMySQLConnectionString());
            await service.SaveCellCommentAsync(targetDate, equipId, shiftId, rowType, newComment);

            // Перестраиваем сетку шахматки для месяца из этой колонки и текущего участка
            DateTime monthStart = new DateTime(targetDate.Year, targetDate.Month, 1);
            int areaId = Convert.ToInt32(planComboBoxAreas.SelectedValue); // Подставьте ваш способ получения ID участка
            await BuildPivotGrid(monthStart, areaId);
        }






        private async Task EditSiftDefinition()
        {
            DialogResult result = DialogResult.Cancel;

            if (listViewShiftsDef.SelectedIndices.Count > 0)
            {
                int clickedIndex = listViewShiftsDef.SelectedIndices[0];

                FormAddShift formAdd = new FormAddShift(shiftDefinitions[clickedIndex]);
                result = formAdd.ShowDialog();
            }

            await Task.Delay(100);

            if (result == DialogResult.OK)
            {
                await UpdateShiftsDefinitionAsync();
            }
        }

        private async Task DeleteSiftDefinition()
        {
            if (listViewShiftsDef.SelectedIndices.Count > 0)
            {
                ConnectionParameter parameter = new ConnectionParameter();

                int clickedIndex = listViewShiftsDef.SelectedIndices[0];

                DialogResult dialogResult = MessageBox.Show($"Вы действительно хотите удалить запись: {clickedIndex + 1}: {shiftDefinitions[clickedIndex].Name}", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                    var shiftService = new ShiftService(parameter.GetMySQLConnectionString());

                    DeleteResult result = await shiftService.DeleteShiftAsync((int)shiftDefinitions[clickedIndex].Id);

                    if (!result.IsSuccess)
                    {
                        MessageBox.Show($"Смена не была удалена \n{result.ErrorMessage}", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        listViewShiftsDef.Items.Remove(listViewShiftsDef.SelectedItems[0]);

                        await Task.Delay(100);

                        await UpdateShiftsDefinitionAsync();
                    }
                }
            }
        }

        private async void listViewShiftsDef_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            await EditSiftDefinition();
        }
        private async void buttonShiftAdd_Click(object sender, EventArgs e)
        {
            FormAddShift formAddShift = new FormAddShift();
            DialogResult result = formAddShift.ShowDialog();

            await Task.Delay(100);

            if (result == DialogResult.OK)
            {
                await UpdateShiftsDefinitionAsync();
            }
        }
        private async void buttonShiftEdit_Click(object sender, EventArgs e)
        {
            await EditSiftDefinition();
        }

        private async void buttonShiftDelete_Click(object sender, EventArgs e)
        {
            await DeleteSiftDefinition();
        }





        private async Task EditSiftCycle()
        {
            DialogResult result = DialogResult.Cancel;

            if (listViewShiftCycle.SelectedIndices.Count > 0)
            {
                int clickedIndex = listViewShiftCycle.SelectedIndices[0];

                FormAddCycle form = new FormAddCycle(scheduleCycles[clickedIndex]);
                result = form.ShowDialog();
            }

            await Task.Delay(100);

            if (result == DialogResult.OK)
            {
                await UpdateScheduleCycle();
            }
        }
        private async Task DeleteSiftCycle()
        {
            if (listViewShiftCycle.SelectedIndices.Count > 0)
            {
                ConnectionParameter parameter = new ConnectionParameter();

                int clickedIndex = listViewShiftCycle.SelectedIndices[0];

                DialogResult dialogResult = MessageBox.Show($"Вы действительно хотите удалить запись: {clickedIndex + 1}: {scheduleCycles[clickedIndex].Name}", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                    var templateService = new ScheduleTemplateService(parameter.GetMySQLConnectionString());

                    DeleteResult result = await templateService.DeleteScheduleCycleAsync((int)scheduleCycles[clickedIndex].Id);

                    if (!result.IsSuccess)
                    {
                        MessageBox.Show($"Шаблон не был удален \n{result.ErrorMessage}", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        listViewShiftCycle.Items.Remove(listViewShiftCycle.SelectedItems[0]);

                        await Task.Delay(100);

                        await UpdateScheduleCycle();
                    }
                }
            }
        }
        private async void listViewShiftCycle_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            await EditSiftCycle();
        }
        private async void buttonTemplateAdd_Click(object sender, EventArgs e)
        {
            FormAddCycle form = new FormAddCycle();
            DialogResult result = form.ShowDialog();

            await Task.Delay(100);

            if (result == DialogResult.OK)
            {
                await UpdateScheduleCycle();
            }
        }
        private async void buttonTemplateEdit_Click(object sender, EventArgs e)
        {
            await EditSiftCycle();
        }

        private async void buttonTemplateDelete_Click(object sender, EventArgs e)
        {
            await DeleteSiftCycle();
        }





        private async Task EditTemplate()
        {
            DialogResult result = DialogResult.Cancel;

            if (listViewShiftTemplate.SelectedIndices.Count > 0)
            {
                int clickedIndex = listViewShiftTemplate.SelectedIndices[0];

                FormAddBrigade form = new FormAddBrigade(scheduleTemplates[clickedIndex]);
                result = form.ShowDialog();
            }

            await Task.Delay(100);

            if (result == DialogResult.OK)
            {
                await UpdateScheduleTemplate();
            }
        }
        private async Task DeleteTemplate()
        {
            if (listViewShiftTemplate.SelectedIndices.Count > 0)
            {
                ConnectionParameter parameter = new ConnectionParameter();

                int clickedIndex = listViewShiftTemplate.SelectedIndices[0];

                DialogResult dialogResult = MessageBox.Show($"Вы действительно хотите удалить запись: {clickedIndex + 1}: {scheduleTemplates[clickedIndex].Name}", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                    var templateService = new ScheduleTemplateService(parameter.GetMySQLConnectionString());

                    DeleteResult result = await templateService.DeleteTemplateBindingAsync((int)scheduleTemplates[clickedIndex].Id);

                    if (!result.IsSuccess)
                    {
                        MessageBox.Show($"График не был удален \n{result.ErrorMessage}", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        listViewShiftTemplate.Items.Remove(listViewShiftTemplate.SelectedItems[0]);

                        await Task.Delay(100);

                        await UpdateScheduleTemplate();
                    }
                }
            }
        }
        private async void listViewShiftTemplate_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            await EditTemplate();
        }
        private async void buttonBrigadeAdd_Click(object sender, EventArgs e)
        {
            FormAddBrigade form = new FormAddBrigade();
            DialogResult result = form.ShowDialog();

            await Task.Delay(100);

            if (result == DialogResult.OK)
            {
                await UpdateScheduleTemplate();
            }
        }
        private async void buttonBrigadeEdit_Click(object sender, EventArgs e)
        {
            await EditTemplate();
        }

        private async void buttonBrigadeDelete_Click(object sender, EventArgs e)
        {
            await DeleteTemplate();
        }






        private void listViewShiftsDef_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool status = listViewShiftsDef.SelectedItems.Count > 0;

            buttonShiftEdit.Enabled = status;
            buttonShiftDelete.Enabled = status;
        }

        private void listViewShiftCycle_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool status = listViewShiftCycle.SelectedItems.Count > 0;

            buttonTemplateEdit.Enabled = status;
            buttonTemplateDelete.Enabled = status;
        }

        private void listViewShiftTemplate_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool status = listViewShiftTemplate.SelectedItems.Count > 0;

            buttonBrigadeEdit.Enabled = status;
            buttonBrigadeDelete.Enabled = status;
        }







        //Работа с производственными участками
        private async Task UpdateWorkAreasAsync()
        {
            try
            {
                workAreaInfo?.Clear();

                ConnectionParameter parameter = new ConnectionParameter();

                var service = new WorkAreaService(parameter.GetMySQLConnectionString());

                workAreaInfo = await service.GetWorkAreasWithEquipmentAsync();
            }
            catch
            {

            }
            
        }
        private async Task LoadAreaListToListBox()
        {
            listBoxAreas.Items.Clear();
            //MaterialListBoxItem item = new MaterialListBoxItem();

            for (int i = 0; i < workAreaInfo.Count; i++)
            {
                MaterialListBoxItem item = new MaterialListBoxItem
                {
                    Text = workAreaInfo[i].Name
                };

                listBoxAreas.Items.Add(item);
            }
        }
        private async Task LoadEquipListToListView()
        {
            listViewEquips.Items.Clear();

            //buttonEquipAdd.Enabled = false;
            buttonEquipEdit.Enabled = false;
            buttonEquipDelete.Enabled = false;
            buttonEquipMoveUp.Enabled = false;
            buttonEquipMoveDown.Enabled = false;

            int index = listBoxAreas.SelectedIndex;
            bool status = index >= 0;

            if (status)
            {
                foreach (EquipmentShortInfo shortInfo in workAreaInfo[index].Equipments)
                {
                    ListViewItem viewItem = new ListViewItem();

                    viewItem.Text = (listViewEquips.Items.Count + 1).ToString();
                    viewItem.SubItems.Add(shortInfo.Name);
                    viewItem.SubItems.Add(shortInfo.TemplateName);
                    viewItem.SubItems.Add(shortInfo.StaffingModeRus);
                    viewItem.SubItems.Add(shortInfo.IsActive ? "Активен" : "Остановлен");

                    listViewEquips.Items.Add(viewItem);
                }
            }
        }
        private async Task WorkAreaEdit()
        {
            int index = listBoxAreas.SelectedIndex;

            if (index >= 0)
            {
                FormAddArea form = new FormAddArea(workAreaInfo[index]);
                DialogResult result = form.ShowDialog();

                await Task.Delay(100);

                if (result == DialogResult.OK)
                {
                    await UpdateWorkAreasAsync();
                    await LoadAreaListToListBox();
                }
            }
        }
        private async Task WorkAreaDelete()
        {
            int index = listBoxAreas.SelectedIndex;

            if (index >= 0)
            {
                ConnectionParameter parameter = new ConnectionParameter();

                DialogResult dialogResult = MessageBox.Show($"Вы действительно хотите удалить запись: {index + 1}: {workAreaInfo[index].Name}", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                    var workAreaService = new WorkAreaService(parameter.GetMySQLConnectionString());

                    DeleteResult result = await workAreaService.DeleteWorkAreaAsync(workAreaInfo[index].Id);

                    if (!result.IsSuccess)
                    {
                        MessageBox.Show($"Производственный участок не был удален \n{result.ErrorMessage}", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        listBoxAreas.Items.Remove(listBoxAreas.SelectedItem);

                        await Task.Delay(100);

                        await UpdateWorkAreasAsync();
                        await LoadAreaListToListBox();
                    }
                }
            }
        }
        private async void listBoxAreas_SelectedIndexChanged(object sender, MaterialListBoxItem selectedItem)
        {
            await LoadEquipListToListView();

            bool status = listBoxAreas.SelectedIndex >= 0;

            buttonAreaEdit.Enabled = status;
            buttonAreaDelete.Enabled = status;
            //сот=ртировку добавить

            buttonEquipAdd.Enabled = status;
        }
        private async void buttonAreaAdd_Click(object sender, EventArgs e)
        {
            FormAddArea form = new FormAddArea();
            DialogResult result = form.ShowDialog();

            await Task.Delay(100);

            if (result == DialogResult.OK)
            {
                await UpdateWorkAreasAsync();
                await LoadAreaListToListBox();
            }
        }
        private async void buttonAreaEdit_Click(object sender, EventArgs e)
        {
            await WorkAreaEdit();
        }
        private async void buttonAreaDelete_Click(object sender, EventArgs e)
        {
            await WorkAreaDelete();
        }
        private void buttonAreaMoveUp_Click(object sender, EventArgs e)
        {

        }
        private void buttonAreaMoveDown_Click(object sender, EventArgs e)
        {

        }




        private async Task EditEquip()
        {
            int index = listViewEquips.SelectedIndices[0];

            if (index >= 0)
            {
                FormAddEquip form = new FormAddEquip(workAreaInfo[listBoxAreas.SelectedIndex].Id, workAreaInfo[listBoxAreas.SelectedIndex].Equipments[index].Id);
                DialogResult result = form.ShowDialog();

                await Task.Delay(100);

                if (result == DialogResult.OK)
                {
                    await UpdateWorkAreasAsync();
                    //await LoadAreaListToListBox();
                    await LoadEquipListToListView();
                }
            }
        }
        private async void buttonEquipAdd_Click(object sender, EventArgs e)
        {
            int areaID = workAreaInfo[listBoxAreas.SelectedIndex].Id;

            FormAddEquip form = new FormAddEquip(areaID);
            DialogResult result = form.ShowDialog();

            await Task.Delay(100);

            if (result == DialogResult.OK)
            {
                await UpdateWorkAreasAsync();
                await LoadEquipListToListView();
            }
        }

        private async void listViewEquips_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            await EditEquip();
        }

        private void listViewEquips_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool status = listViewEquips.SelectedItems.Count > 0;

            buttonEquipEdit.Enabled = status;
            buttonEquipDelete.Enabled = status;
            buttonEquipMoveUp.Enabled = status;
            buttonEquipMoveDown.Enabled = status;

            buttonEquipAdd.Enabled = listBoxAreas.SelectedIndex >= 0;
        }

        private async void buttonEquipEdit_Click(object sender, EventArgs e)
        {
            await EditEquip();
        }

        private async void buttonEquipDelete_Click(object sender, EventArgs e)
        {
            if (listViewEquips.SelectedIndices.Count > 0)
            {
                ConnectionParameter parameter = new ConnectionParameter();

                int clickedIndex = listViewEquips.SelectedIndices[0];

                DialogResult dialogResult = MessageBox.Show($"Вы действительно хотите удалить запись: {clickedIndex + 1}: {workAreaInfo[listBoxAreas.SelectedIndex].Equipments[clickedIndex].Name}", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                    var workAreaService = new WorkAreaService(parameter.GetMySQLConnectionString());

                    DeleteResult result = await workAreaService.DeleteEquipmentAsync(workAreaInfo[listBoxAreas.SelectedIndex].Equipments[clickedIndex].Id);

                    if (!result.IsSuccess)
                    {
                        MessageBox.Show($"График не был удален \n{result.ErrorMessage}", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        listViewEquips.Items.Remove(listViewEquips.SelectedItems[0]);

                        await Task.Delay(100);

                        await UpdateWorkAreasAsync();
                        await LoadEquipListToListView();
                    }
                }
            }
        }

        private async void buttonEquipMoveUp_Click(object sender, EventArgs e)
        {
            if (listViewEquips.SelectedIndices.Count > 0)
            {
                ConnectionParameter parameter = new ConnectionParameter();

                int clickedIndex = listViewEquips.SelectedIndices[0];

                var workAreaService = new WorkAreaService(parameter.GetMySQLConnectionString());

                await workAreaService.MoveEquipmentUpAsync(workAreaInfo[listBoxAreas.SelectedIndex].Equipments[clickedIndex].Id, workAreaInfo[listBoxAreas.SelectedIndex].Id);

                await UpdateWorkAreasAsync();
                await LoadEquipListToListView();
            }
        }

        private async void buttonEquipMoveDown_Click(object sender, EventArgs e)
        {
            if (listViewEquips.SelectedIndices.Count > 0)
            {
                ConnectionParameter parameter = new ConnectionParameter();

                int clickedIndex = listViewEquips.SelectedIndices[0];

                var workAreaService = new WorkAreaService(parameter.GetMySQLConnectionString());

                await workAreaService.MoveEquipmentDownAsync(workAreaInfo[listBoxAreas.SelectedIndex].Equipments[clickedIndex].Id, workAreaInfo[listBoxAreas.SelectedIndex].Id);

                await UpdateWorkAreasAsync();
                await LoadEquipListToListView();
            }
        }

        private async Task UpdateUsersShortInfo()
        {
            employeeShorts?.Clear();

            ConnectionParameter parameter = new ConnectionParameter();

            try
            {
                var service = new EmployeeManagementService(parameter.GetMySQLConnectionString());

                employeeShorts = await service.GetEmployeeShortListAsync();
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Ошибка получения списка сотрудников:\n {ex}");
            }
        }

        private async Task LoadPositions()
        {
            ConnectionParameter parameter = new ConnectionParameter();

            _positionsList?.Clear();

            PositionService employeeService = new PositionService(parameter.GetMySQLConnectionString());

            try
            {
                _positionsList = await employeeService.GetPositionsAsync(true);

                comboBoxUserPosition.Items.Clear();

                foreach (PositionModel position in _positionsList)
                {
                    comboBoxUserPosition.Items.Add(position.Name);
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void SetVisibleButtonsEmployeePage()
        {
            materialButtonUserAdd.Visible = UserSession.IsChief;
            materialButtonUserViewFullCard.Visible = UserSession.IsChief;
            buttonUserAbsenceAdd.Visible = UserSession.IsChief;

            btnToggleOverrideAdd.Visible = UserSession.CanAssignStaff;
        }
        private async Task LoadUserListToListBox()
        {
            listBoxUsers.Items.Clear();
            _employeeShortsIndexes?.Clear();

            //MaterialListBoxItem item = new MaterialListBoxItem();

            if (comboBoxUserPosition.SelectedIndex != -1)
            {
                for (int i = 0; i < employeeShorts?.Count; i++)
                {
                    if (employeeShorts[i].CurrentPositionID == _positionsList[comboBoxUserPosition.SelectedIndex].Id)
                    {
                        string status = "";
                        status += employeeShorts[i].IsActive == 0 ? "⚪ " : "";
                        status += employeeShorts[i].CurrentAbsence != null ? "⏳ " : "";

                        _employeeShortsIndexes.Add(i);

                        MaterialListBoxItem item = new MaterialListBoxItem
                        {
                            Text = status + employeeShorts[i].FullName
                        };
                        

                        listBoxUsers.Items.Add(item);
                    }
                }

                listBoxUsers.SelectedIndex = -1;
                listBoxUsers.Refresh();

                materialButtonUserViewFullCard.Enabled = false;
                buttonUserAbsenceAdd.Enabled = false;

                btnEmployeeCalendarPreview.Enabled = false;
                btnEmployeeCalendarCurrent.Enabled = false;
                btnEmployeeCalendarNext.Enabled = false;
            }

            ClearUserShortInfo();
            InitCalendarGrid();
            InitOverridesGrid();
        }

        private async Task EditUser()
        {
            if (listBoxUsers.SelectedIndex == -1 || comboBoxUserPosition.SelectedIndex == -1) return;
            int index = _employeeShortsIndexes[listBoxUsers.SelectedIndex];
            ulong userId = employeeShorts[index].Id;

            await OpenUserCardAsync(userId);
        }


        /// <summary>
        /// Календарь смен в карточке сотрудника
        /// </summary>
        private DateTime _currentCalendarMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

        private void InitCalendarGrid()
        {
            gridEmployeeCalendar.DefaultCellStyle.SelectionBackColor = Color.FromArgb(245, 245, 245);
            gridEmployeeCalendar.DefaultCellStyle.SelectionForeColor = Color.Black;

            gridEmployeeCalendar.Columns.Clear();
            gridEmployeeCalendar.Rows.Clear();

            string[] daysOfWeek = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };

            foreach (var day in daysOfWeek)
            {
                var col = new DataGridViewTextBoxColumn
                {
                    HeaderText = day,
                    SortMode = DataGridViewColumnSortMode.NotSortable,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                };
                gridEmployeeCalendar.Columns.Add(col);
            }

            gridEmployeeCalendar.RowHeadersVisible = false;
            gridEmployeeCalendar.AllowUserToAddRows = false;
            gridEmployeeCalendar.AllowUserToResizeRows = false;
            gridEmployeeCalendar.AllowUserToResizeColumns = false;
            gridEmployeeCalendar.ReadOnly = true;
            gridEmployeeCalendar.MultiSelect = false;
            gridEmployeeCalendar.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            gridEmployeeCalendar.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridEmployeeCalendar.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            gridEmployeeCalendar.AlternatingRowsDefaultCellStyle.Font = gridEmployeeCalendar.DefaultCellStyle.Font;

            // Убираем синее выделение при клике
            gridEmployeeCalendar.DefaultCellStyle.SelectionBackColor = Color.Transparent;
            gridEmployeeCalendar.DefaultCellStyle.SelectionForeColor = Color.Black;

            int rowFirst = gridEmployeeCalendar.Rows.Add();

            gridEmployeeCalendar.Rows[rowFirst].Height = 40;

            for (int i = 0; i < 7; i++)
            {
                GridHelper.MergeCells(gridEmployeeCalendar, daysOfWeek[i], rowFirst, i, 1, 1, Color.Gray, Color.White, gridEmployeeCalendar.Font, StringAlignment.Center, StringAlignment.Center);
            }

            // Добавляем ровно 6 строк (максимальное количество недель в месяце)
            for (int i = 0; i < 6; i++)
            {
                int idx = gridEmployeeCalendar.Rows.Add();
                gridEmployeeCalendar.Rows[idx].Height = 60;
            }
        }

        private async Task LoadEmployeeCalendarAsync(ulong employeeId, DateTime monthDate)
        {
            labelEmployeeCalendar.Text = monthDate.ToString("MMMM yyyy", new System.Globalization.CultureInfo("ru-RU"));

            // Получаем данные из БД через Dapper
            ConnectionParameter parameter = new ConnectionParameter();

            EmployeeManagementService employeeService = new EmployeeManagementService(parameter.GetMySQLConnectionString());
            var daysData = await employeeService.GetEmployeeMonthCalendarFromDbAsync(employeeId, monthDate);

            // Очищаем ячейки перед заполнением
            for (int r = 1; r < 7; r++)
            {
                for (int c = 0; c < 7; c++)
                {
                    var cell = gridEmployeeCalendar.Rows[r].Cells[c];
                    cell.Value = "";
                    cell.Style.BackColor = Color.FromArgb(245, 245, 245); // Пустые дни до/после месяца
                    cell.Style.ForeColor = Color.Black;
                    cell.ToolTipText = "";
                    cell.Tag = null;
                }
            }

            if (daysData.Count == 0) return;

            // Вычисляем день недели первого числа месяца (Пн = 0 ... Вс = 6)
            int firstDayOfWeek = ((int)daysData[0].DayDate.DayOfWeek + 6) % 7;

            int currentRow = 1;
            int currentCol = firstDayOfWeek;

            foreach (var day in daysData)
            {
                var cell = gridEmployeeCalendar.Rows[currentRow].Cells[currentCol];

                cell.Tag = day.DayDate;

                //cell.ToolTipText = $"{day.AbsenceName} (По графику: {(day.ShiftNumber == 0 ? "Выходной" : day.ShiftNumber.ToString() + " смена")})";

                if (!day.IsEmployed)
                {
                    cell.Value = $"{day.DayNumber}\n—";
                    cell.Style.BackColor = Color.White;
                    cell.Style.ForeColor = Color.LightGray;
                }
                else if (!string.IsNullOrEmpty(day.AbsenceName))
                {
                    // 1. ОТСУТСТВИЕ (Больничный, отпуск, отгул)
                    var lines = new List<string> { day.DayNumber.ToString() };

                    // Убираем стрелку ➔ для чистой подписи графика в скобках
                    string cleanPlan = day.PlanDisplayText?.Replace(" ➔", "");

                    if (!string.IsNullOrEmpty(cleanPlan))
                    {
                        lines.Add($"({cleanPlan.Replace("\n", ", ")})");
                    }

                    if (!string.IsNullOrEmpty(day.ManualOverridesText))
                    {
                        lines.Add(day.ManualOverridesText);
                    }

                    cell.Value = string.Join("\n", lines);

                    string purePlanTip = string.IsNullOrEmpty(cleanPlan) ? "выходной" : cleanPlan.Replace("\n", ", ");
                    cell.ToolTipText = !string.IsNullOrEmpty(day.OverrideInfo)
                        ? $"{day.AbsenceName} (По графику: {purePlanTip})\n{day.OverrideInfo}"
                        : $"{day.AbsenceName} (По графику: {purePlanTip})";

                    try
                    {
                        Color absColor = ColorTranslator.FromHtml(day.AbsenceColor);
                        cell.Style.BackColor = absColor;
                        cell.Style.ForeColor = absColor.GetBrightness() < 0.5 ? Color.White : Color.Black;
                    }
                    catch
                    {
                        cell.Style.BackColor = Color.LightCoral;
                    }
                }
                else
                {
                    // 2. ОБЫЧНЫЕ ДНИ, ПЕРЕВОДЫ, СВЕРХУРОЧНЫЕ И ОТМЕНЫ
                    var lines = new List<string> { day.DayNumber.ToString() };

                    if (string.IsNullOrEmpty(day.PlanDisplayText) && string.IsNullOrEmpty(day.ManualOverridesText))
                    {
                        lines.Add("");
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(day.PlanDisplayText))
                        {
                            lines.Add(day.PlanDisplayText);
                        }
                        if (!string.IsNullOrEmpty(day.ManualOverridesText))
                        {
                            lines.Add(day.ManualOverridesText);
                        }
                    }

                    cell.Value = string.Join("\n", lines);

                    // Подсказка
                    if (!string.IsNullOrEmpty(day.OverrideInfo))
                    {
                        string cleanPlanTip = string.IsNullOrEmpty(day.PlanDisplayText) ? "выходной" : day.PlanDisplayText.Replace(" ➔", "").Replace("\n", ", ");
                        cell.ToolTipText = (day.IsShiftChanged || day.IsCancelled)
                            ? $"{day.OverrideInfo}\nПо графику: {cleanPlanTip}"
                            : day.OverrideInfo;
                    }
                    else
                    {
                        cell.ToolTipText = string.IsNullOrEmpty(day.PlanDisplayText) ? "Выходной по графику" : "Работа по штатному графику";
                    }

                    // Раскраска ячейки
                    if (day.IsCancelled && !day.IsShiftChanged)
                    {
                        // Смена отменена
                        cell.Style.BackColor = Color.FromArgb(255, 235, 238);
                        cell.Style.ForeColor = Color.FromArgb(183, 28, 28);
                    }
                    else if (day.IsDoubleShift)
                    {
                        // Реальная двойная смена / сверхурочный выход — желтый акцент
                        cell.Style.BackColor = Color.FromArgb(255, 249, 196);
                        cell.Style.ForeColor = Color.Black;
                    }
                    else if (day.IsShiftChanged)
                    {
                        // Разовый перевод в другую смену или выход в свой выходной — голубой
                        cell.Style.BackColor = Color.FromArgb(227, 242, 253);
                        cell.Style.ForeColor = Color.FromArgb(13, 71, 161);
                    }
                    else if (!string.IsNullOrEmpty(day.PlanDisplayText))
                    {
                        // Обычная смена по графику — зеленый
                        cell.Style.BackColor = Color.FromArgb(232, 245, 233);
                        cell.Style.ForeColor = Color.Black;
                    }
                    else
                    {
                        // Выходной
                        cell.Style.BackColor = Color.White;
                        cell.Style.ForeColor = Color.Gray;
                    }
                }



                // Выделяем сегодняшний день жирным шрифтом
                // Выделяем сегодняшний день жирным, а для остальных принудительно ставим обычный шрифт
                if (day.DayDate.Date == DateTime.Today)
                {
                    cell.Style.Font = new Font(gridEmployeeCalendar.Font, FontStyle.Bold);
                }
                else
                {
                    cell.Style.Font = gridEmployeeCalendar.DefaultCellStyle.Font;
                }


                // Переход к следующей ячейке календаря
                currentCol++;
                if (currentCol > 6)
                {
                    currentCol = 0;
                    currentRow++;
                }
            }

            gridEmployeeCalendar.ClearSelection();
        }

        private async void btnEmployeeCalendarPreview_Click(object sender, EventArgs e)
        {
            try
            {
                int cacheIndex = _employeeShortsIndexes[listBoxUsers.SelectedIndex];
                ulong currentUserId = employeeShorts[cacheIndex].Id;

                _currentCalendarMonth = _currentCalendarMonth.AddMonths(-1);

                await LoadEmployeeOverridesAsync(currentUserId, _currentCalendarMonth);
                await LoadEmployeeCalendarAsync(currentUserId, _currentCalendarMonth); // Обновляем календарь
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnEmployeeCalendarNext_Click(object sender, EventArgs e)
        {
            try
            {
                int cacheIndex = _employeeShortsIndexes[listBoxUsers.SelectedIndex];
                ulong currentUserId = employeeShorts[cacheIndex].Id;

                _currentCalendarMonth = _currentCalendarMonth.AddMonths(1);

                await LoadEmployeeOverridesAsync(currentUserId, _currentCalendarMonth);
                await LoadEmployeeCalendarAsync(currentUserId, _currentCalendarMonth); // Обновляем календарь
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnEmployeeCalendarCurrent_Click(object sender, EventArgs e)
        {
            try
            {
                int cacheIndex = _employeeShortsIndexes[listBoxUsers.SelectedIndex];
                ulong currentUserId = employeeShorts[cacheIndex].Id;

                _currentCalendarMonth = DateTime.Now;

                await LoadEmployeeOverridesAsync(currentUserId, _currentCalendarMonth);
                await LoadEmployeeCalendarAsync(currentUserId, _currentCalendarMonth); // Обновляем календарь
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void gridEmployeeCalendar_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex <= 0) return;
            // Игнорируем клики по шапке таблицы (индекс -1)
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var grid = (DataGridView)sender;

            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var cell = gridEmployeeCalendar.Rows[e.RowIndex].Cells[e.ColumnIndex];

            // Если ячейка пустая (не относится к текущему месяцу) — запрещаем её выделять
            if (cell.Tag == null)
            {
                grid.ClearSelection();
            }

            grid.Invalidate();
        }

        private void gridEmployeeCalendar_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            // Если ячейка выделена и содержит дату текущего месяца
            if (e.State.HasFlag(DataGridViewElementStates.Selected) && e.Value != null && !string.IsNullOrEmpty(e.Value.ToString()))
            {
                // 1. Берем родной цвет заливки ячейки (смен, выходных или больничного)
                Color cellColor = e.CellStyle.BackColor;
                if (cellColor.IsEmpty || cellColor == Color.Empty || cellColor == Color.Transparent)
                {
                    cellColor = Color.White;
                }

                // 2. Закрашиваем фон родным цветом вместо системного синего выделения
                using (SolidBrush bgBrush = new SolidBrush(cellColor))
                {
                    e.Graphics.FillRectangle(bgBrush, e.CellBounds);
                }

                // 3. Рисуем только текст (без стандартной рамки фокуса)
                e.Paint(e.CellBounds, DataGridViewPaintParts.ContentForeground);

                // 4. Рисуем четкий контур вокруг выделенной ячейки
                using (Pen borderPen = new Pen(Color.DarkOrange, 2))
                {
                    Rectangle rect = e.CellBounds;
                    rect.Width -= 1;
                    rect.Height -= 1;
                    e.Graphics.DrawRectangle(borderPen, rect);
                }

                e.Handled = true;
            }
        }

        private void gridEmployeeCalendar_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            /*if (e.RowIndex == 0) return;

            var grid = (DataGridView)sender;

            // ПРОВЕРКА №2: Проверяем, является ли текущая рисуемая строка АКТИВНОЙ (выбранной пользователем)
            if (grid.CurrentRow != null && grid.CurrentRow.Index == e.RowIndex)
            {
                // Берем границы строки с небольшим отступом внутрь, чтобы линия не обрезалась
                Rectangle bounds = new Rectangle(
                    e.RowBounds.Left + 0,
                    e.RowBounds.Top + 0,
                    e.RowBounds.Width - 1,
                    e.RowBounds.Height - 1
                );

                // Рисуем рамку ярким цветом для теста
                using (Pen pen = new Pen(Color.Orange, 2))
                {
                    e.Graphics.DrawRectangle(pen, bounds);
                }
            }*/
        }
        private void gridEmployeeCalendar_SelectionChanged(object sender, EventArgs e)
        {
            if (gridEmployeeCalendar.CurrentCell != null && gridEmployeeCalendar.CurrentCell.Tag == null)
            {
                gridEmployeeCalendar.ClearSelection();
                gridEmployeeCalendar.CurrentCell = null;
            }
        }


        /// <summary>
        /// Список назначений сотрудника в карточке
        /// </summary>
        /// <returns></returns>
        private List<EmployeeOverrideItemModel> _currentMonthOverrides = new List<EmployeeOverrideItemModel>();

        private void InitOverridesGrid()
        {
            gridEmployeeOverrides.Columns.Clear();
            gridEmployeeOverrides.Columns.Add("Num", "№");
            gridEmployeeOverrides.Columns.Add("Date", "Дата");
            gridEmployeeOverrides.Columns.Add("Shift", "Смена");
            gridEmployeeOverrides.Columns.Add("Equip", "Рабочее место");
            gridEmployeeOverrides.Columns.Add("Type", "Тип");
            gridEmployeeOverrides.Columns.Add("Status", "Статус");
            gridEmployeeOverrides.Columns.Add("Comment", "Комментарий");

            gridEmployeeOverrides.Columns["Num"].Width = 25;
            gridEmployeeOverrides.Columns["Date"].Width = 85;
            gridEmployeeOverrides.Columns["Shift"].Width = 120;
            gridEmployeeOverrides.Columns["Equip"].Width = 200;
            gridEmployeeOverrides.Columns["Type"].Width = 160;
            gridEmployeeOverrides.Columns["Status"].Width = 110;
            gridEmployeeOverrides.Columns["Comment"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            gridEmployeeOverrides.RowHeadersVisible = false;
            gridEmployeeOverrides.AllowUserToAddRows = false;
            gridEmployeeOverrides.AllowUserToResizeRows = false;
            gridEmployeeOverrides.ReadOnly = true;
            gridEmployeeOverrides.MultiSelect = false;
            gridEmployeeOverrides.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            gridEmployeeOverrides.AlternatingRowsDefaultCellStyle.Font = gridEmployeeOverrides.DefaultCellStyle.Font;
        }

        private async Task LoadEmployeeOverridesAsync(ulong employeeId, DateTime monthDate)
        {
            ConnectionParameter parameter = new ConnectionParameter();

            EmployeeManagementService employeeService = new EmployeeManagementService(parameter.GetMySQLConnectionString());
            _currentMonthOverrides = await employeeService.GetEmployeeMonthOverridesAsync(employeeId, monthDate);

            gridEmployeeOverrides.Rows.Clear();

            int rowFirst = gridEmployeeOverrides.Rows.Add();

            gridEmployeeOverrides.Rows[rowFirst].Height = 40;

            GridHelper.MergeCells(gridEmployeeOverrides, "№", rowFirst, 0, 1, 1, Color.Gray, Color.White, gridEmployeeCalendar.Font, StringAlignment.Center, StringAlignment.Center);
            GridHelper.MergeCells(gridEmployeeOverrides, "Дата", rowFirst, 1, 1, 1, Color.Gray, Color.White, gridEmployeeCalendar.Font, StringAlignment.Center, StringAlignment.Center);
            GridHelper.MergeCells(gridEmployeeOverrides, "Смена", rowFirst, 2, 1, 1, Color.Gray, Color.White, gridEmployeeCalendar.Font, StringAlignment.Center, StringAlignment.Center);
            GridHelper.MergeCells(gridEmployeeOverrides, "Рабочее место", rowFirst, 3, 1, 1, Color.Gray, Color.White, gridEmployeeCalendar.Font, StringAlignment.Center, StringAlignment.Center);
            GridHelper.MergeCells(gridEmployeeOverrides, "Тип", rowFirst, 4, 1, 1, Color.Gray, Color.White, gridEmployeeCalendar.Font, StringAlignment.Center, StringAlignment.Center);
            GridHelper.MergeCells(gridEmployeeOverrides, "Статус", rowFirst, 5, 1, 1, Color.Gray, Color.White, gridEmployeeCalendar.Font, StringAlignment.Center, StringAlignment.Center);
            GridHelper.MergeCells(gridEmployeeOverrides, "Комментарий", rowFirst, 6, 1, 1, Color.Gray, Color.White, gridEmployeeCalendar.Font, StringAlignment.Center, StringAlignment.Center);

            foreach (var item in _currentMonthOverrides)
            {
                int idx = gridEmployeeOverrides.Rows.Add();
                var row = gridEmployeeOverrides.Rows[idx];

                row.Tag = item.Id;
                //row.Cells["Num"].Value = idx;
                GridHelper.MergeCells(gridEmployeeOverrides, idx.ToString(), idx, 0, 1, 1, Color.Gray, Color.White, gridEmployeeCalendar.Font, StringAlignment.Center, StringAlignment.Center);
                row.Cells["Date"].Value = item.OverrideDate.ToString("dd.MM.yyyy");
                row.Cells["Shift"].Value = item.ShiftName;
                row.Cells["Equip"].Value = item.EquipmentName;
                row.Cells["Type"].Value = item.ActionTypeDisplay;
                row.Cells["Status"].Value = item.StatusDisplay;
                row.Cells["Comment"].Value = item.Comment;

                // Подсвечиваем черновики мягким желтым фоном
                if (item.Status < 2)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 253, 231);
                }
            }

            gridEmployeeOverrides.ClearSelection();
            UpdateOverrideActionButton();
        }
        private void UpdateOverrideActionButton()
        {
            if (gridEmployeeOverrides.CurrentRow?.Tag == null)
            {
                btnToggleOverrideStatus.Enabled = false;
                btnToggleOverrideStatus.Text = "Выберите запись";
                return;
            }

            ulong id = (ulong)gridEmployeeOverrides.CurrentRow.Tag;
            var selected = _currentMonthOverrides.Find(x => x.Id == id);

            if (selected == null)
            {
                btnToggleOverrideStatus.Enabled = false;
                return;
            }

            bool isDraft = selected.Status < 2;

            if (UserSession.IsChief)
            {
                // Начальник / Диспетчер может и утверждать черновики, и отменять утверждённые назначения
                btnToggleOverrideStatus.Enabled = true;
                btnToggleOverrideStatus.Text = isDraft ? "Утвердить назначение" : "Отменить назначение";
            }
            else if (UserSession.IsMaster)
            {
                // Мастер может отменить ТОЛЬКО неутверждённый черновик (status < 2)
                btnToggleOverrideStatus.Enabled = isDraft;
                btnToggleOverrideStatus.Text = isDraft ? "Отменить черновик" : "Утверждено (нет прав)";
            }
            else
            {
                // Для остальных ролей кнопка заблокирована
                btnToggleOverrideStatus.Enabled = false;
                btnToggleOverrideStatus.Text = "Нет прав";
            }
        }
        private void gridEmployeeOverrides_SelectionChanged(object sender, EventArgs e)
        {
            UpdateOverrideActionButton();
        }

        private async void btnToggleOverrideStatus_Click(object sender, EventArgs e)
        {
            if (gridEmployeeOverrides.CurrentRow?.Tag == null) return;

            ConnectionParameter parameter = new ConnectionParameter();
            EmployeeManagementService employeeService = new EmployeeManagementService(parameter.GetMySQLConnectionString());

            ulong id = (ulong)gridEmployeeOverrides.CurrentRow.Tag;
            var selected = _currentMonthOverrides.Find(x => x.Id == id);
            if (selected == null) return;

            // Получаем ID текущего выбранного сотрудника
            int cacheIndex = _employeeShortsIndexes[listBoxUsers.SelectedIndex];
            ulong currentUserId = employeeShorts[cacheIndex].Id;

            bool isDraft = selected.Status < 2;

            if (UserSession.IsChief)
            {
                if (isDraft)
                {
                    // Начальник / Диспетчер утверждает черновик
                    if (await employeeService.ApproveOverrideAsync(id))
                    {
                        await LoadEmployeeOverridesAsync(currentUserId, _currentCalendarMonth);
                        await LoadEmployeeCalendarAsync(currentUserId, _currentCalendarMonth);
                    }
                }
                else
                {
                    // Начальник / Диспетчер отменяет утвержденное назначение
                    var confirm = MessageBox.Show(
                        $"Вы уверены, что хотите отменить утвержденную запись на {selected.OverrideDate:dd.MM.yyyy} ({selected.ShiftName})?",
                        "Отмена назначения",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirm == DialogResult.Yes)
                    {
                        if (await employeeService.DeleteOverrideByIdAsync(id))
                        {
                            await LoadEmployeeOverridesAsync(currentUserId, _currentCalendarMonth);
                            await LoadEmployeeCalendarAsync(currentUserId, _currentCalendarMonth);
                        }
                    }
                }
            }
            else if (UserSession.IsMaster && isDraft)
            {
                // Мастер может удалить ТОЛЬКО неутверждённый черновик
                var confirm = MessageBox.Show(
                    $"Вы уверены, что хотите отменить черновик на {selected.OverrideDate:dd.MM.yyyy} ({selected.ShiftName})?",
                    "Отмена черновика",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    if (await employeeService.DeleteOverrideByIdAsync(id))
                    {
                        await LoadEmployeeOverridesAsync(currentUserId, _currentCalendarMonth);
                        await LoadEmployeeCalendarAsync(currentUserId, _currentCalendarMonth);
                    }
                }
            }
        }
        private async void btnToggleOverrideAdd_Click(object sender, EventArgs e)
        {
            /*// Получаем ID текущего выбранного сотрудника
            int cacheIndex = _employeeShortsIndexes[listBoxUsers.SelectedIndex];
            ulong currentUserId = employeeShorts[cacheIndex].Id;

            using (var selectEquipForm = new FormSelectAssignmentEquipUser(DateTime.Now, 0, currentUserId, "", 0))
            {
                // Если в дочернем окне нажали "ОК" и инсерт в БД прошел успешно
                if (selectEquipForm.ShowDialog() == DialogResult.OK)
                {
                    await LoadEmployeeOverridesAsync(currentUserId, _currentCalendarMonth);
                    await LoadEmployeeCalendarAsync(currentUserId, _currentCalendarMonth); // Обновляем календарь
                }
            }*/

            if (listBoxUsers.SelectedIndex == -1)
            {
                MessageBox.Show("Сначала выберите сотрудника из списка!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. Получаем ID выбранного сотрудника
            int cacheIndex = _employeeShortsIndexes[listBoxUsers.SelectedIndex];
            ulong selectedUserId = employeeShorts[cacheIndex].Id;

            // 2. Определяем целевую дату: берем из выделенной ячейки календаря, либо сегодняшнюю
            DateTime targetDate = DateTime.Today;
            if (gridEmployeeCalendar.CurrentCell != null && gridEmployeeCalendar.CurrentCell.Tag is DateTime cellDate)
            {
                targetDate = cellDate;
            }

            // 3. Открываем форму в режиме назначения из карточки сотрудника (передаем shiftId = 0)
            using (var form = new FormSelectAssignmentEquipUser(targetDate, 0, selectedUserId, "", 0))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    // Обновляем сетку календаря и нижнюю таблицу назначений за выбранный месяц
                    await LoadEmployeeCalendarAsync(selectedUserId, _currentCalendarMonth);
                    await LoadEmployeeOverridesAsync(selectedUserId, _currentCalendarMonth);
                }
            }
        }
        


        private async Task OpenUserCardAsync(ulong userId = 0)
        {
            try
            {
                bool isNewUser = (userId == 0);
                ulong currentSelectedPositionId = 0;

                // Если это редактирование, запоминаем текущую открытую должность
                if (!isNewUser)
                {
                    if (listBoxUsers.SelectedIndex == -1 || comboBoxUserPosition.SelectedIndex == -1) return;
                    currentSelectedPositionId = _positionsList[comboBoxUserPosition.SelectedIndex].Id;
                }

                // Открываем универсальную форму (передаем 0 для нового или ID для редактирования)
                FormAddUser form = new FormAddUser(userId);
                DialogResult result = form.ShowDialog();

                if (result == DialogResult.OK)
                {
                    // Получаем актуальный ID (для нового сотрудника берем из свойства формы, для старого оставляем прежний)
                    ulong targetUserId = isNewUser ? form.SavedUserId : userId;

                    // 1. Обновляем общий список сотрудников и должностей из базы данных
                    await UpdateUsersShortInfo();
                    await LoadPositions();

                    if (isNewUser)
                    {
                        // СЦЕНАРИЙ А: ДОБАВЛЕН НОВЫЙ СОТРУДНИК
                        // Ищем созданного сотрудника в обновленном кэше, чтобы узнать его должность
                        var createdUser = employeeShorts.Find(u => u.Id == targetUserId);

                        if (createdUser != null)
                        {
                            // Переключаем комбобокс на должность нового сотрудника
                            int newPosIndex = _positionsList.FindIndex(p => p.Id == createdUser.CurrentPositionID);
                            if (newPosIndex != -1)
                            {
                                comboBoxUserPosition.SelectedIndex = newPosIndex;
                            }
                        }
                    }
                    else
                    {
                        // СЦЕНАРИЙ Б: РЕДАКТИРОВАНИЕ СУЩЕСТВУЮЩЕГО СОТРУДНИКА
                        // Остаемся в той должности, которая была открыта до редактирования
                        int targetPosIndex = _positionsList.FindIndex(p => p.Id == currentSelectedPositionId);
                        if (targetPosIndex != -1)
                        {
                            comboBoxUserPosition.SelectedIndex = targetPosIndex;
                        }
                        else if (comboBoxUserPosition.Items.Count > 0)
                        {
                            comboBoxUserPosition.SelectedIndex = 0;
                        }
                    }

                    // 2. Перегружаем список сотрудников для активной в комбобоксе должности
                    await LoadUserListToListBox();

                    // 3. Ищем сотрудника в списке ListBox по targetUserId
                    int targetUserListBoxIndex = -1;
                    for (int i = 0; i < _employeeShortsIndexes.Count; i++)
                    {
                        int cacheIndex = _employeeShortsIndexes[i];
                        if (employeeShorts[cacheIndex].Id == targetUserId)
                        {
                            targetUserListBoxIndex = i;
                            break;
                        }
                    }

                    // 4. Выделяем сотрудника и обновляем правую панель с краткой информацией
                    if (targetUserListBoxIndex != -1)
                    {
                        listBoxUsers.SelectedIndex = targetUserListBoxIndex;
                        listBoxUsers_SelectedIndexChanged(listBoxUsers, listBoxUsers.SelectedItem);
                    }
                    else
                    {
                        // Если при редактировании сотрудника перевели на другую должность, остаемся в текущей и сбрасываем выбор
                        listBoxUsers.SelectedIndex = -1;
                        ClearUserShortInfo();
                    }

                    listBoxUsers.Refresh();
                    comboBoxUserPosition.Refresh();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при работе с карточкой сотрудника:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearUserShortInfo()
        {
            textBoxUserLastName.Text = "";
            textBoxUserFirstName.Text = "";
            textBoxUserPatronymic.Text = "";
            textBoxUserContactPhone.Text = "";

            textBoxUserStatus.Text = "";
            textBoxUserPosition.Text = "";
            textBoxUserAssigmentArea.Text = "";
            textBoxUserAssigmentEquip.Text = "";
            textBoxUserSchedule.Text = "";
        }

        private async void listBoxUsers_SelectedIndexChanged(object sender, MaterialListBoxItem selectedItem)
        {
            try
            {
                if (listBoxUsers.SelectedIndex >= 0)
                {
                    int index = _employeeShortsIndexes[listBoxUsers.SelectedIndex];

                    textBoxUserLastName.Text = employeeShorts[index].LastName;
                    textBoxUserFirstName.Text = employeeShorts[index].FirstName;
                    textBoxUserPatronymic.Text = employeeShorts[index].Patronymic;
                    textBoxUserContactPhone.Text = employeeShorts[index].PrimaryPhone;

                    textBoxUserStatus.Text = employeeShorts[index].CurrentStatus;
                    textBoxUserPosition.Text = employeeShorts[index].CurrentPosition;
                    textBoxUserAssigmentArea.Text = employeeShorts[index].CurrentWorkArea;
                    textBoxUserAssigmentEquip.Text = employeeShorts[index].CurrentEquipment;
                    textBoxUserSchedule.Text = employeeShorts[index].CurrentSchedule;

                    materialButtonUserViewFullCard.Enabled = true;

                    btnEmployeeCalendarPreview.Enabled = true;
                    btnEmployeeCalendarCurrent.Enabled = true;
                    btnEmployeeCalendarNext.Enabled = true;

                    if (employeeShorts[index].IsActive == 1)
                    {
                        buttonUserAbsenceAdd.Enabled = true;
                    }
                    else
                    {
                        buttonUserAbsenceAdd.Enabled = false;
                    }

                    // Берем первый день текущего месяца
                    DateTime currentMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                    _currentCalendarMonth = DateTime.Now;
                    // Загружаем данные из БД и раскрашиваем ячейки
                    await LoadEmployeeCalendarAsync(employeeShorts[index].Id, _currentCalendarMonth);
                    await LoadEmployeeOverridesAsync(employeeShorts[index].Id, _currentCalendarMonth);
                }
                else
                {
                    materialButtonUserViewFullCard.Enabled = false;
                    buttonUserAbsenceAdd.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка получения краткой информации сотрудника:\n {ex}");
            }
        }

        private async void materialButtonUserViewFullCard_Click(object sender, EventArgs e)
        {
            //await ViewFullUserCard();
            await EditUser();
        }

        private async void materialButtonUserAdd_Click(object sender, EventArgs e)
        {
            await OpenUserCardAsync();
        }

        private async void comboBoxUserPosition_SelectedIndexChanged(object sender, EventArgs e)
        {
            await LoadUserListToListBox();
        }

        private async void listBoxUsers_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (!UserSession.IsChief) return;

            //await ViewFullUserCard();
            await EditUser();
        }

        ///Блок отображения, заполнения и редактирования отсутствий
        ///
        public List<AbsenceGridRow> PrepareDataForGrid(List<EmployeeAbsenceExtendedRow> dbRows, DateTime targetMonth)
        {
            // 1. Узнаем, сколько дней в выбранном месяце (28, 29, 30 или 31)
            int daysInMonth = DateTime.DaysInMonth(targetMonth.Year, targetMonth.Month);
            var gridRows = new List<AbsenceGridRow>();

            foreach (var dbRow in dbRows)
            {
                var gridRow = new AbsenceGridRow(daysInMonth)
                {
                    Id = dbRow.Id,
                    EmployeeFullName = dbRow.EmployeeFullName,
                    AbsenceTypeName = dbRow.AbsenceTypeName,
                    PeriodText = dbRow.PeriodText,
                    StatusColor = dbRow.StatusColor
                };

                // 2. Проверяем каждый день месяца
                for (int day = 1; day <= daysInMonth; day++)
                {
                    DateTime currentDate = new DateTime(targetMonth.Year, targetMonth.Month, day);

                    // Используем ваш готовый метод проверки активности даты!
                    if (dbRow.IsActiveOn(currentDate))
                    {
                        gridRow.Days[day - 1] = true; // Отмечаем, что в этот день человек отсутствовал
                    }
                }

                gridRows.Add(gridRow);
            }

            return gridRows;
        }

        public void FillAndColorGrid(DataGridView grid, List<AbsenceGridRow> gridData, DateTime targetMonth)
        {
            // Очищаем старые данные и колонки
            grid.Columns.Clear();
            grid.Rows.Clear();

            // 1. Создаем базовые колонки
            grid.Columns.Add("Number", "Number");
            grid.Columns.Add("FullName", "Сотрудник");
            grid.Columns.Add("AbsenceType", "Причина");
            grid.Columns.Add("Period", "Период");

            // 2. Динамически создаем колонки для дней месяца
            int daysInMonth = DateTime.DaysInMonth(targetMonth.Year, targetMonth.Month);

            int rowFirst = grid.Rows.Add();

            grid.Rows[rowFirst].Height = 40;

            GridHelper.MergeCells(grid, "№", rowFirst, 0, 1, 1, Color.Gray, Color.White, grid.Font, StringAlignment.Center, StringAlignment.Center);
            GridHelper.MergeCells(grid, "Сотрудник", rowFirst, 1, 1, 1, Color.Gray, Color.White, grid.Font, StringAlignment.Center, StringAlignment.Center);
            GridHelper.MergeCells(grid, "Причина", rowFirst, 2, 1, 1, Color.Gray, Color.White, grid.Font, StringAlignment.Center, StringAlignment.Center);
            GridHelper.MergeCells(grid, "Период, продолжительность", rowFirst, 3, 1, 1, Color.Gray, Color.White, grid.Font, StringAlignment.Center, StringAlignment.Center);

            grid.Columns[0].Width = 20;
            grid.Columns[1].Width = 220;
            grid.Columns[2].Width = 200;
            grid.Columns[3].Width = 280;

            for (int day = 1; day <= daysInMonth; day++)
            {
                // Имя колонки будет "Day1", "Day2" и т.д., а заголовок просто "1", "2"..."31"
                int colIndex = grid.Columns.Add($"Day{day}", day.ToString());
                grid.Columns[colIndex].Width = 30; // Делаем колонки дней узкими и аккуратными

                GridHelper.MergeCells(grid, day.ToString(), rowFirst, day + 3, 1, 1, Color.Gray, Color.White, grid.Font, StringAlignment.Center, StringAlignment.Center);
            }

            int colLastIndex = grid.Columns.Add($"DayCount", "sum");
            grid.Columns[colLastIndex].Width = 80;

            GridHelper.MergeCells(grid, "Дней", rowFirst, colLastIndex, 1, 1, Color.Gray, Color.White, grid.Font, StringAlignment.Center, StringAlignment.Center);

            // 3. Заполняем строки данными и красим ячейки
            foreach (var rowData in gridData)
            {
                // Создаем массив объектов для добавления строки (Сотрудник, Причина, Период)


                /*var rowValues = new List<object> { rowData.EmployeeFullName, rowData.AbsenceTypeName, rowData.PeriodText };

                // Добавляем пустые значения для ячеек-дней (чтобы текст там не писался)
                for (int i = 0; i < daysInMonth; i++) rowValues.Add("");

                // Добавляем строку в GridView и получаем её индекс
                int rowIndex = grid.Rows.Add(rowValues.ToArray());
                DataGridViewRow gridRow = grid.Rows[rowIndex];*/

                int rowIndex = grid.Rows.Add();

                grid.Rows[rowIndex].Tag = rowData.Id;
                grid.Rows[rowIndex].Height = 30;

                DataGridViewRow gridRow = grid.Rows[rowIndex];

                GridHelper.MergeCells(grid, rowIndex.ToString(), rowIndex, 0, 1, 1, Color.Gray, Color.White, grid.Font, StringAlignment.Center, StringAlignment.Center);

                gridRow.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 10, FontStyle.Regular);

                gridRow.Cells[1].Value = rowData.EmployeeFullName;
                gridRow.Cells[2].Value = rowData.AbsenceTypeName;
                gridRow.Cells[3].Value = rowData.PeriodText;

                gridRow.Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                gridRow.Cells[2].Style.Alignment = DataGridViewContentAlignment.MiddleLeft;

                // 4. КРАСИМ ЯЧЕЙКИ: Идем по колонкам дней (они начинаются с индекса 3)
                Color customColor = ColorTranslator.FromHtml(rowData.StatusColor);

                int days = 0;

                for (int i = 0; i < daysInMonth; i++)
                {
                    int cellIndex = 4 + i; // Смещение, так как первые 3 колонки — это текст

                    gridRow.Cells[cellIndex].Value = "";

                    if (rowData.Days[i] == true)
                    {
                        days++;

                        /*
                         // Превращаем "#4CAF50" в Color объект для C#
                        Color customColor = ColorTranslator.FromHtml(rowData.StatusColor);
                        e.CellStyle.BackColor = customColor;
                        e.CellStyle.SelectionBackColor = customColor;

                         */
                        // Закрашиваем ячейку, если в этот день человек отсутствует
                        gridRow.Cells[cellIndex].Style.BackColor = customColor;//Color.Tomato; // Красный цвет (можно Color.Orange)
                        gridRow.Cells[cellIndex].ToolTipText = rowData.AbsenceTypeName; // Подсказка при наведении
                    }
                }

                gridRow.Cells[colLastIndex].Value = days.ToString("N0");
            }
        }

        private async void OnMonthSelected(DateTime selectedMonth)
        {
            ConnectionParameter parameter = new ConnectionParameter();
            EmployeeManagementService employeeService = new EmployeeManagementService(parameter.GetMySQLConnectionString());

            // 1. Вычисляем начало и конец выбранного месяца для SQL-запроса
            DateTime startOfMonth = new DateTime(selectedMonth.Year, selectedMonth.Month, 1);
            DateTime endOfMonth = new DateTime(selectedMonth.Year, selectedMonth.Month, DateTime.DaysInMonth(selectedMonth.Year, selectedMonth.Month));

            // 2. Получаем данные из вашей БД через созданный ранее метод
            List<EmployeeAbsenceExtendedRow> dbData = await employeeService.GetActiveAbsencesInPeriodAsync(startOfMonth, endOfMonth);

            // 3. Пересобираем данные в удобную для сетки структуру
            List<AbsenceGridRow> gridData = PrepareDataForGrid(dbData, selectedMonth);

            // 4. Отображаем и красим в DataGridView
            FillAndColorGrid(gridViewAbsence, gridData, selectedMonth);
            SetupColumnsFlexibility(gridViewAbsence);
        }

        private void DateChange()
        {
            if (comboBoxAbsenceMonth.SelectedIndex != -1 && comboBoxAbsenceYear.SelectedIndex != -1)
            {
                DateTime date = new DateTime(Convert.ToInt32(comboBoxAbsenceYear.Text), comboBoxAbsenceMonth.SelectedIndex + 1, 1);

                OnMonthSelected(date);
            }
        }

        private void comboBoxAbsenceYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateChange();
        }

        private void comboBoxAbsenceMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateChange();
        }

        public void SetupColumnsFlexibility(DataGridView grid)
        {
            // Обязательно отключаем этот режим для всей таблицы, 
            // так как мы будем настраивать каждую колонку индивидуально
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            int totalColumns = grid.Columns.Count;

            for (int i = 0; i < totalColumns; i++)
            {
                // 1. Первые 4 колонки (индексы 0, 1, 2, 3)
                if (i < 4)
                {
                    grid.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    //grid.Columns[i].Width = 120; // Задайте нужную вам фиксированную ширину
                }
                // 2. Самая последняя колонка
                else if (i == totalColumns - 1)
                {
                    grid.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    grid.Columns[i].Width = 60; // Фиксированная ширина для последней колонки
                }
                // 3. Все остальные колонки (дни месяца между ними)
                else
                {
                    // Режим Fill заставляет колонки равномерно растягиваться, 
                    // чтобы занять всё оставшееся свободное пространство
                    grid.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                    // Задаем минимальную ширину ячейки дня, чтобы сетка не сжималась слишком сильно
                    grid.Columns[i].MinimumWidth = 25;
                }
            }
        }


        private void gridViewAbsence_SelectionChanged(object sender, EventArgs e)
        {
            // Отключаем обработку, если таблица пустая
            if (gridViewAbsence.Rows.Count == 0) return;

            // ЗАЩИТА: Если пользователь умудрился выделить самую первую строку (индекс 0)
            if (gridViewAbsence.Rows[0].Selected)
            {
                // Просто снимаем с нее выделение, НЕ трогая остальные строки!
                gridViewAbsence.Rows[0].Selected = false;
            }

            // 1. Проверяем, есть ли вообще выбранная строка
            if (gridViewAbsence.CurrentRow == null)
            {
                gridViewAbsence.Enabled = false;
                return;
            }

            int currentIndex = gridViewAbsence.CurrentRow.Index;

            // 2. БИЗНЕС-ПРАВИЛО: Кнопка активна только если выбрана строка сотрудника.
            // Если индекс равен 0 (наша первая строка с числами месяца), кнопку активировать НЕЛЬЗЯ.
            if (currentIndex > 0)
            {
                buttonAbsenceDelete.Enabled = true; // Активируем кнопку удаления
            }
            else
            {
                buttonAbsenceDelete.Enabled = false; // Блокируем для первой строки
            }
        }

        private void gridViewAbsence_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex <= 0) return;
            // Игнорируем клики по шапке таблицы (индекс -1)
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var grid = (DataGridView)sender;

            // 1. Если кликнули по первой строке (индекс 0) — запрещаем её выделять
            if (e.RowIndex == 0)
            {
                grid.ClearSelection();
                return;
            }

            grid.Invalidate();
        }
        private void gridViewAbsence_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            if (e.RowIndex == 0) return;

            var grid = (DataGridView)sender;

            // ПРОВЕРКА №2: Проверяем, является ли текущая рисуемая строка АКТИВНОЙ (выбранной пользователем)
            if (grid.CurrentRow != null && grid.CurrentRow.Index == e.RowIndex)
            {
                // Берем границы строки с небольшим отступом внутрь, чтобы линия не обрезалась
                Rectangle bounds = new Rectangle(
                    e.RowBounds.Left + 0,
                    e.RowBounds.Top + 0,
                    e.RowBounds.Width - 1,
                    e.RowBounds.Height - 1
                );

                // Рисуем рамку ярким цветом для теста
                using (Pen pen = new Pen(Color.Orange, 2))
                {
                    e.Graphics.DrawRectangle(pen, bounds);
                }
            }
        }
        private void gridViewAbsence_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            // Игнорируем шапку таблицы и пустые строки
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            // Находим ячейки, у которых задан кастомный цвет (например, колонка "Цвет индикатора" или дни в плане)
            // Укажите здесь индекс или имя вашей цветной колонки (например, "Color" или индекс >= 4 для дней)
            if (e.ColumnIndex == 3 || e.ColumnIndex >= 4)
            {
                // 🌟 ГЛАВНЫЙ СЕКРЕТ: Если ячейка выделена, мы принудительно заставляем WinForms
                // использовать её оригинальный BackColor вместо системного SelectionBackColor!
                if ((e.State & DataGridViewElementStates.Selected) != 0)
                {
                    // Задаем цвет фона выделения равным её собственному цвету ячейки
                    e.CellStyle.SelectionBackColor = e.CellStyle.BackColor;

                    // Цвет текста выделения делаем контрастным (черным)
                    e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
                }
            }
        }

        private void buttonAbsenceNew_Click(object sender, EventArgs e)
        {
            FormAddAbsence form = new FormAddAbsence();
            DialogResult = form.ShowDialog();

            if (DialogResult == DialogResult.OK)
            {
                DateChange();
            }
        }

        private void buttonAbsenceCurrentMonth_Click(object sender, EventArgs e)
        {
            comboBoxAbsenceYear.SelectedIndex = comboBoxAbsenceYear.Items.Count - 1;
            comboBoxAbsenceMonth.SelectedIndex = DateTime.Now.Month - 1;

            comboBoxAbsenceYear.Refresh();
            comboBoxAbsenceMonth.Refresh();

            DateChange();
        }

        private async void buttonAbsenceDelete_Click(object sender, EventArgs e)
        {
            // 1. Защитная проверка: есть ли выделенная строка и лежит ли в её Tag наш ulong ID
            if (gridViewAbsence.CurrentRow == null || !(gridViewAbsence.CurrentRow.Tag is ulong absenceId))
            {
                MessageBox.Show("Не удалось определить ID выбранного отсутствия.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. Запрашиваем подтверждение удаления, чтобы пользователь не нажал кнопку случайно
            var confirmResult = MessageBox.Show(
                "Вы уверены, что хотите безвозвратно удалить этот период отсутствия сотрудника?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirmResult == DialogResult.Yes)
            {
                try
                {
                    // Блокируем элементы на время запроса к БД
                    buttonAbsenceDelete.Enabled = false;

                    // 3. Вызываем метод репозитория
                    ConnectionParameter parameter = new ConnectionParameter();
                    EmployeeManagementService employeeService = new EmployeeManagementService(parameter.GetMySQLConnectionString());
                    bool isDeleted = await employeeService.DeleteAbsenceAsync(absenceId);

                    if (isDeleted)
                    {
                        MessageBox.Show("Период отсутствия успешно удален.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // 4. ОБНОВЛЕНИЕ ЭКРАНА: вызываем ваш метод загрузки данных, 
                        // чтобы таблица мгновенно перерисовалась уже без удаленного сотрудника
                        DateChange();
                    }
                    else
                    {
                        MessageBox.Show("Запись не найдена в базе данных. Возможно, она уже была удалена.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении из базы данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void buttonUserAbsenceAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int selecredIndex = listBoxUsers.SelectedIndex;
                int index = _employeeShortsIndexes[selecredIndex];

                FormAddAbsence form = new FormAddAbsence(2, (int)employeeShorts[index].Id);
                DialogResult = form.ShowDialog();

                if (DialogResult == DialogResult.OK)
                {
                    await LoadUserListToListBox();

                    listBoxUsers.SelectedIndex = -1;
                    listBoxUsers.Update();
                    listBoxUsers.Refresh();
                    listBoxUsers.SelectedIndex = selecredIndex;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления периода:\n {ex}");
            }
        }

        private void dataGridPlanning_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridPlanning_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            // Проверяем, что это не шапка и строка содержит наш маркер последней строки станка
            if (e.RowIndex >= 0 && dataGridPlanning.Rows[e.RowIndex].Tag?.ToString() == "LastEquipRow")
            {
                // Вычисляем координаты для линии (под текущей строкой по всей ширине таблицы)
                int rowBottom = e.RowBounds.Bottom - 1;
                int leftCoord = e.RowBounds.Left;
                int rightCoord = e.RowBounds.Right;

                // Создаем оранжевое перо толщиной в 2 пикселя (можете настроить толщину и оттенок)
                using (Pen orangePen = new Pen(Color.DarkOrange, 2))
                {
                    // Рисуем разделительную линию под ячейками
                    e.Graphics.DrawLine(orangePen, leftCoord, rowBottom, rightCoord, rowBottom);
                }
            }
        }

        private async void materialTabControl2_SelectedIndexChanged(object sender, EventArgs e)
        {
            await UpdateDataTab();
        }

        private async Task UpdateDataTab()
        {
            int index = materialTabControl2.SelectedIndex;

            if (index == 0)
            {
                await UpdateShiftsDefinitionAsync();
                await UpdateScheduleCycle();
                await UpdateScheduleTemplate();
            }

            if (index == 1)
            {
                await LoadAbsenceTypesGridAsync();
                dataGridViewAbsences_SelectionChanged(null, null);
            }

            if (index == 2)
            {
                await LoadPositionsGridAsync();
                dataGridViewPositions_SelectionChanged(null, null);
            }

            if (index == 3)
            {
                await LoadContactTypesGridAsync();
                dataGridViewContact_SelectionChanged(null, null);
            }

            if (index == 4)
            {
                await LoadTabPermissionsMatrixAsync();
                //dataGridViewContact_SelectionChanged(null, null);
            }
            
        }

        // =========================================================================
        // МОДУЛЬ УПРАВЛЕНИЯ ТИПАМИ ОТСУТСТВИЙ (ABSENCES)
        // =========================================================================
        private async Task LoadAbsenceTypesGridAsync()
        {
            try
            {
                var param = new ConnectionParameter();
                var service = new EmployeeManagementService(param.GetMySQLConnectionString());

                // Читаем положение переключателя MaterialSwitch "отображать все"
                bool showAll = materialSwitchAbsencesTypeShowAll.Checked;

                _absenceTypes = await service.GetAbsenceTypesAsync(showAll);

                DataGridView grid = dataGridViewAbsences;

                grid.DefaultCellStyle.SelectionBackColor = grid.DefaultCellStyle.BackColor;
                grid.DefaultCellStyle.SelectionForeColor = grid.DefaultCellStyle.ForeColor;
                grid.AllowUserToResizeRows = false;
                grid.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;

                grid.SuspendLayout();
                grid.Rows.Clear();
                grid.Columns.Clear();

                // Настройка колонок
                grid.Columns.Add("Id", "ID");
                grid.Columns.Add("Number", "№");
                grid.Columns.Add("Name", "Наименование");
                grid.Columns.Add("EndDateReq", "Обязательность даты окончания");
                grid.Columns.Add("Color", "Цвет индикатора");
                grid.Columns.Add("Status", "Статус");
                grid.Columns.Add("Description", "Описание / Примечание");

                grid.Columns["Id"].Visible = false; // Прячем системный ID

                int rowFirst = grid.Rows.Add();

                grid.Rows[rowFirst].Height = 40;

                GridHelper.MergeCells(grid, "№", rowFirst, 1, 1, 1, Color.Gray, Color.White, grid.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(grid, "Наименование", rowFirst, 2, 1, 1, Color.Gray, Color.White, grid.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(grid, "Обязательность даты окончания", rowFirst, 3, 1, 1, Color.Gray, Color.White, grid.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(grid, "Цвет индикатора", rowFirst, 4, 1, 1, Color.Gray, Color.White, grid.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(grid, "Статус", rowFirst, 5, 1, 1, Color.Gray, Color.White, grid.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(grid, "Описание / Примечание", rowFirst, 6, 1, 1, Color.Gray, Color.White, grid.Font, StringAlignment.Center, StringAlignment.Center);

                grid.Columns[1].Width = 20;
                grid.Columns[2].Width = 220;
                grid.Columns[3].Width = 200;
                grid.Columns[4].Width = 280;
                grid.Columns[5].Width = 280;

                grid.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                grid.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                grid.Columns[6].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                grid.Columns[6].DefaultCellStyle.WrapMode = DataGridViewTriState.True;

                foreach (var item in _absenceTypes)
                {
                    int rowIndex = dataGridViewAbsences.Rows.Add();
                    var row = dataGridViewAbsences.Rows[rowIndex];

                    grid.Rows[rowIndex].Height = 30;

                    GridHelper.MergeCells(grid, rowIndex.ToString(), rowIndex, 1, 1, 1, Color.Gray, Color.White, grid.Font, StringAlignment.Center, StringAlignment.Center);

                    row.Tag = item.Id; // Запоминаем ID в Tag строки
                    row.Cells["Name"].Value = item.Name;
                    row.Cells["EndDateReq"].Value = item.IsEndDateRequired ? "Да" : "Нет";
                    row.Cells["Color"].Value = item.StatusColor;
                    row.Cells["Status"].Value = item.IsActive ? "Активен" : "Деактивирован";
                    row.Cells["Description"].Value = item.Description;

                    // Выполняем раскраску ячейки или текста цветом из базы данных
                    try
                    {
                        Color parseColor = ColorTranslator.FromHtml(item.StatusColor);
                        row.Cells["Color"].Style.BackColor = parseColor;
                        row.Cells["Color"].Style.ForeColor = parseColor.GetBrightness() < 0.5 ? Color.White : Color.Black;
                    }
                    catch { /* Защита от некорректного HEX в БД */ }

                    // Визуально приглушаем деактивированные строки
                    if (!item.IsActive)
                    {
                        row.DefaultCellStyle.ForeColor = Color.Gray;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочника: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                dataGridViewAbsences.ResumeLayout();
            }
        }
        private async void materialButtonAbsencesTypeAdd_Click(object sender, EventArgs e)
        {
            using (var form = new FormAddAbsenceType())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var param = new ConnectionParameter();
                    var service = new EmployeeManagementService(param.GetMySQLConnectionString());

                    await service.CreateAbsenceTypeAsync(form.ResultModel);
                    await LoadAbsenceTypesGridAsync(); // Обновляем Grid
                }
            }
        }

        private async void materialButtonAbsencesTypeEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewAbsences.CurrentRow == null || dataGridViewAbsences.CurrentRow.Tag == null) return;

            ulong id = (ulong)dataGridViewAbsences.CurrentRow.Tag;
            var selectedItem = _absenceTypes.Find(x => x.Id == id);
            if (selectedItem == null) return;

            using (var form = new FormAddAbsenceType(selectedItem))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var param = new ConnectionParameter();
                    var service = new EmployeeManagementService(param.GetMySQLConnectionString());

                    await service.UpdateAbsenceTypeAsync(form.ResultModel);
                    await LoadAbsenceTypesGridAsync();
                }
            }
        }

        private async void materialButtonAbsencesTypeDeactivate_Click(object sender, EventArgs e)
        {
            if (dataGridViewAbsences.CurrentRow == null || dataGridViewAbsences.CurrentRow.Tag == null)
            {
                MessageBox.Show("Выберите строку для изменения статуса!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ulong id = (ulong)dataGridViewAbsences.CurrentRow.Tag;
            var currentItem = _absenceTypes.FirstOrDefault(x => x.Id == id);

            if (currentItem == null) return;

            var param = new ConnectionParameter();
            var service = new EmployeeManagementService(param.GetMySQLConnectionString());

            // Инвертируем текущее состояние активности
            bool newStatus = !currentItem.IsActive;

            bool success = await service.UpdateAbsenceTypeStatusAsync(id, newStatus);
            if (success)
            {
                await LoadAbsenceTypesGridAsync();
            }
        }

        private async void materialButtonAbsencesTypeDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewAbsences.CurrentRow == null || dataGridViewAbsences.CurrentRow.Tag == null) return;

            ulong id = (ulong)dataGridViewAbsences.CurrentRow.Tag;
            var selectedItem = _absenceTypes.Find(x => x.Id == id);
            if (selectedItem == null) return;

            var param = new ConnectionParameter();
            var service = new EmployeeManagementService(param.GetMySQLConnectionString());

            // 1. Проверяем, используется ли запись в системе
            bool isUsed = await service.IsAbsenceTypeUsedAsync(id);

            if (isUsed)
            {
                // 🔒 Запись используется: блокируем удаление и предлагаем деактивацию
                var result = MessageBox.Show(
                    $"Невозможно удалить причину \"{selectedItem.Name}\", так как она уже закреплена за сотрудниками в архиве расстановок!\n\n" +
                    "Хотите деактивировать её? Она останется в старых отчетах, но исчезнет из списков выбора для новых документов.",
                    "Защита целостности данных",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    await service.UpdateAbsenceTypeStatusAsync(id, false); // Деактивируем
                    await LoadAbsenceTypesGridAsync();
                }
            }
            else
            {
                // Запись чистая: можно безопасно удалить окончательно
                var result = MessageBox.Show(
                    $"Вы уверены, что хотите навсегда удалить причину \"{selectedItem.Name}\"? Эту операцию нельзя будет отменить.",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    await service.DeleteAbsenceTypeAsync(id);
                    await LoadAbsenceTypesGridAsync();
                }
            }
        }

        private async void materialSwitchAbsencesTypeShowAll_CheckedChanged(object sender, EventArgs e)
        {
            await LoadAbsenceTypesGridAsync();
        }

        private void dataGridViewAbsences_SelectionChanged(object sender, EventArgs e)
        {
            // 1. Проверяем, выбрана ли хоть одна строка в таблице
            bool isRowSelected = dataGridViewAbsences.CurrentRow != null && dataGridViewAbsences.CurrentRow.Tag != null;

            // Управляем доступностью кнопок
            materialButtonAbsencesTypeEdit.Enabled = isRowSelected;
            materialButtonAbsencesTypeDelete.Enabled = isRowSelected;
            materialButtonAbsencesTypeDeactivate.Enabled = isRowSelected;

            if (isRowSelected)
            {
                // 2. Получаем ID выбранной строки и находим объект в нашем кэш-списке
                ulong selectedId = (ulong)dataGridViewAbsences.CurrentRow.Tag;
                var selectedItem = _absenceTypes.Find(x => x.Id == selectedId);

                if (selectedItem != null)
                {
                    // 3. 🌟 УМНАЯ СМЕНА НАДПИСИ: Меняем текст кнопки в зависимости от текущего состояния IsActive
                    if (selectedItem.IsActive)
                    {
                        materialButtonAbsencesTypeDeactivate.Text = "Деактивировать";
                        materialButtonAbsencesTypeDeactivate.UseAccentColor = true;
                        // Опционально: можно задать цвет предупреждения, если библиотека поддерживает
                    }
                    else
                    {
                        materialButtonAbsencesTypeDeactivate.Text = "Активировать";
                        materialButtonAbsencesTypeDeactivate.UseAccentColor = false;
                    }
                }
            }
            else
            {
                // Дефолтное состояние, если в таблице пусто
                materialButtonAbsencesTypeDeactivate.Text = "Деактивировать";
                materialButtonAbsencesTypeDeactivate.UseAccentColor = true;
            }
        }

        /*private void dataGridViewAbsences_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex <= 0) return;
            // Игнорируем клики по шапке таблицы (индекс -1)
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var grid = (DataGridView)sender;

            // 1. Если кликнули по первой строке (индекс 0) — запрещаем её выделять
            if (e.RowIndex == 0)
            {
                grid.ClearSelection();
                return;
            }

            *//*// 2. Если кликнули по ячейкам дней (индекс столбца >= 4)
            if (e.ColumnIndex >= 4)
            {
                // Очищаем старое выделение
                grid.ClearSelection();

                // Принудительно выделяем ТОЛЬКО текстовую часть КЛИКНУТОЙ строки (e.RowIndex)
                for (int i = 0; i < 4; i++)
                {
                    grid.Rows[e.RowIndex].Cells[i].Selected = true;
                }
            }*//*

            grid.Invalidate();
        }*/
        private void dataGridViewAbsences_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex <= 0) return;
            // Игнорируем клики по шапке таблицы (индекс -1)
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var grid = (DataGridView)sender;

            // 1. Если кликнули по первой строке (индекс 0) — запрещаем её выделять
            if (e.RowIndex == 0)
            {
                grid.ClearSelection();
                return;
            }

            grid.Invalidate();
        }

        private void dataGridViewAbsences_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            if (e.RowIndex == 0) return;

            var grid = (DataGridView)sender;

            // ПРОВЕРКА №2: Проверяем, является ли текущая рисуемая строка АКТИВНОЙ (выбранной пользователем)
            if (grid.CurrentRow != null && grid.CurrentRow.Index == e.RowIndex)
            {
                // Берем границы строки с небольшим отступом внутрь, чтобы линия не обрезалась
                Rectangle bounds = new Rectangle(
                    e.RowBounds.Left + 0,
                    e.RowBounds.Top + 0,
                    e.RowBounds.Width - 1,
                    e.RowBounds.Height - 1
                );

                // Рисуем рамку ярким цветом для теста
                using (Pen pen = new Pen(Color.Orange, 2))
                {
                    e.Graphics.DrawRectangle(pen, bounds);
                }
            }
        }

        private void dataGridViewAbsences_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            // Игнорируем шапку таблицы и пустые строки
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            // Находим ячейки, у которых задан кастомный цвет (например, колонка "Цвет индикатора" или дни в плане)
            // Укажите здесь индекс или имя вашей цветной колонки (например, "Color" или индекс >= 4 для дней)
            if (e.ColumnIndex == 3 || e.ColumnIndex >= 4)
            {
                // 🌟 ГЛАВНЫЙ СЕКРЕТ: Если ячейка выделена, мы принудительно заставляем WinForms
                // использовать её оригинальный BackColor вместо системного SelectionBackColor!
                if ((e.State & DataGridViewElementStates.Selected) != 0)
                {
                    // Задаем цвет фона выделения равным её собственному цвету ячейки
                    e.CellStyle.SelectionBackColor = e.CellStyle.BackColor;

                    // Цвет текста выделения делаем контрастным (черным)
                    e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
                }
            }
        }

        private async void dataGridViewAbsences_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 1)
            {
                var grid = (DataGridView)sender;

                if (grid.CurrentRow == null || grid.CurrentRow.Tag == null) return;

                ulong id = (ulong)grid.CurrentRow.Tag;
                var selectedItem = _absenceTypes.Find(x => x.Id == id);

                if (selectedItem == null) return;

                using (var form = new FormAddAbsenceType(selectedItem))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        var param = new ConnectionParameter();
                        var service = new EmployeeManagementService(param.GetMySQLConnectionString());

                        await service.UpdateAbsenceTypeAsync(form.ResultModel);
                        await LoadAbsenceTypesGridAsync();
                    }
                }
            }
        }


        // =========================================================================
        // МОДУЛЬ УПРАВЛЕНИЯ ДОЛЖНОСТЯМИ
        // =========================================================================
        private async Task LoadPositionsGridAsync()
        {
            DataGridView gridPositions = dataGridViewPositions;

            try
            {
                var param = new ConnectionParameter();
                var service = new PositionService(param.GetMySQLConnectionString());

                bool showAll = materialSwitchShowAllPositions.Checked;
                _positionsList = await service.GetPositionsAsync(showAll);

                gridPositions.DefaultCellStyle.SelectionBackColor = gridPositions.DefaultCellStyle.BackColor;
                gridPositions.DefaultCellStyle.SelectionForeColor = gridPositions.DefaultCellStyle.ForeColor;
                gridPositions.AllowUserToResizeRows = false;
                gridPositions.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;

                gridPositions.SuspendLayout();
                gridPositions.Rows.Clear();
                gridPositions.Columns.Clear();

                // Настройка колонок
                gridPositions.Columns.Add("Id", "ID");
                gridPositions.Columns.Add("Number", "№");
                gridPositions.Columns.Add("Name", "Наименование должности");
                gridPositions.Columns.Add("Role", "Уровень доступа");
                gridPositions.Columns.Add("Status", "Статус");
                gridPositions.Columns.Add("Description", "Описание / Примечание");

                int rowFirst = gridPositions.Rows.Add();

                gridPositions.Rows[rowFirst].Height = 40;

                GridHelper.MergeCells(gridPositions, "№", rowFirst, 1, 1, 1, Color.Gray, Color.White, gridPositions.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridPositions, "Наименование должности", rowFirst, 2, 1, 1, Color.Gray, Color.White, gridPositions.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridPositions, "Уровень доступа", rowFirst, 3, 1, 1, Color.Gray, Color.White, gridPositions.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridPositions, "Статус", rowFirst, 4, 1, 1, Color.Gray, Color.White, gridPositions.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridPositions, "Описание / Примечание", rowFirst, 5, 1, 1, Color.Gray, Color.White, gridPositions.Font, StringAlignment.Center, StringAlignment.Center);
                
                gridPositions.Columns["Id"].Visible = false;
                gridPositions.Columns["Number"].Width = 20;
                gridPositions.Columns["Name"].Width = 340;
                gridPositions.Columns["Role"].Width = 300;
                gridPositions.Columns["Status"].Width = 140;

                gridPositions.Columns["Status"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                // Динамическое растягивание последнего столбца
                gridPositions.Columns["Description"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                gridPositions.Columns["Description"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;

                foreach (var item in _positionsList)
                {
                    int rowIndex = gridPositions.Rows.Add();
                    var row = gridPositions.Rows[rowIndex];

                    gridPositions.Rows[rowIndex].Height = 30;

                    GridHelper.MergeCells(gridPositions, rowIndex.ToString(), rowIndex, 1, 1, 1, Color.Gray, Color.White, gridPositions.Font, StringAlignment.Center, StringAlignment.Center);

                    row.Tag = item.Id;
                    row.Cells["Name"].Value = item.Name;
                    row.Cells["Role"].Value = item.SystemRoleDisplay;
                    row.Cells["Status"].Value = item.IsActive ? "Активна" : "В архиве";
                    row.Cells["Description"].Value = item.Description;

                    if (!item.IsActive)
                    {
                        row.DefaultCellStyle.ForeColor = Color.Gray;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки должностей: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                gridPositions.ResumeLayout();
                dataGridViewPositions_SelectionChanged(null, null); // Обновляем доступность кнопок
            }
        }
        private async void materialButtonPositionAdd_Click(object sender, EventArgs e)
        {
            using (var form = new FormAddPosition())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var param = new ConnectionParameter();
                    var service = new PositionService(param.GetMySQLConnectionString());

                    if (await service.CreatePositionAsync(form.ResultModel))
                    {
                        await LoadPositionsGridAsync();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось добавить должность в базу данных.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private async void materialButtonPositionEdit_Click(object sender, EventArgs e)
        {
            DataGridView gridPositions = dataGridViewPositions;

            if (gridPositions.CurrentRow?.Tag == null) return;

            ulong id = (ulong)gridPositions.CurrentRow.Tag;
            var current = _positionsList.Find(x => x.Id == id);
            if (current == null) return;

            using (var form = new FormAddPosition(current))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var param = new ConnectionParameter();
                    var service = new PositionService(param.GetMySQLConnectionString());

                    if (await service.UpdatePositionAsync(form.ResultModel))
                    {
                        await LoadPositionsGridAsync();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось сохранить изменения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
            }
        }

        private async void materialButtonPositionDeactivate_Click(object sender, EventArgs e)
        {
            if (dataGridViewPositions.CurrentRow?.Tag == null) return;

            ulong id = (ulong)dataGridViewPositions.CurrentRow.Tag;
            var current = _positionsList.Find(x => x.Id == id);
            if (current == null) return;

            var param = new ConnectionParameter();
            var service = new PositionService(param.GetMySQLConnectionString());

            if (await service.UpdatePositionStatusAsync(id, !current.IsActive))
            {
                await LoadPositionsGridAsync();
            }
        }

        private async void materialButtonPositionDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewPositions.CurrentRow?.Tag == null) return;

            ulong id = (ulong)dataGridViewPositions.CurrentRow.Tag;
            var current = _positionsList.Find(x => x.Id == id);
            if (current == null) return;

            var param = new ConnectionParameter();
            var service = new PositionService(param.GetMySQLConnectionString());

            if (await service.IsPositionUsedAsync(id))
            {
                var ask = MessageBox.Show(
                    $"Должность «{current.Name}» привязана к сотрудникам в базе данных, поэтому её полное удаление невозможно.\n\n" +
                    "Перенести её в архив? Она сохранится в истории, но исчезнет из списков для новых назначений.",
                    "Защита данных", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (ask == DialogResult.Yes)
                {
                    await service.UpdatePositionStatusAsync(id, false);
                    await LoadPositionsGridAsync();
                }
            }
            else
            {
                var ask = MessageBox.Show(
                    $"Вы уверены, что хотите навсегда удалить должность «{current.Name}»?",
                    "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (ask == DialogResult.Yes)
                {
                    await service.DeletePositionAsync(id);
                    await LoadPositionsGridAsync();
                }
            }
        }

        private async void materialSwitchShowAllPositions_CheckedChanged(object sender, EventArgs e)
        {
            await LoadPositionsGridAsync();
        }

        private void dataGridViewPositions_SelectionChanged(object sender, EventArgs e)
        {
            bool isSelected = dataGridViewPositions.CurrentRow != null && dataGridViewPositions.CurrentRow.Tag != null;

            materialButtonPositionEdit.Enabled = isSelected;
            materialButtonPositionDelete.Enabled = isSelected;
            materialButtonPositionDeactivate.Enabled = isSelected;

            if (isSelected)
            {
                ulong id = (ulong)dataGridViewPositions.CurrentRow.Tag;
                var current = _positionsList.Find(x => x.Id == id);
                if (current != null)
                {
                    materialButtonPositionDeactivate.Text = current.IsActive ? "В архив" : "Восстановить";
                    return;
                }
            }

            materialButtonPositionDeactivate.Text = "В архив";
        }

        private void dataGridViewPositions_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex <= 0) return;
            // Игнорируем клики по шапке таблицы (индекс -1)
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var grid = (DataGridView)sender;

            // 1. Если кликнули по первой строке (индекс 0) — запрещаем её выделять
            if (e.RowIndex == 0)
            {
                grid.ClearSelection();
                return;
            }

            grid.Invalidate();
        }

        private void dataGridViewPositions_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            if (e.RowIndex == 0) return;

            var grid = (DataGridView)sender;

            // ПРОВЕРКА №2: Проверяем, является ли текущая рисуемая строка АКТИВНОЙ (выбранной пользователем)
            if (grid.CurrentRow != null && grid.CurrentRow.Index == e.RowIndex)
            {
                // Берем границы строки с небольшим отступом внутрь, чтобы линия не обрезалась
                Rectangle bounds = new Rectangle(
                    e.RowBounds.Left + 0,
                    e.RowBounds.Top + 0,
                    e.RowBounds.Width - 1,
                    e.RowBounds.Height - 1
                );

                // Рисуем рамку ярким цветом для теста
                using (Pen pen = new Pen(Color.Orange, 2))
                {
                    e.Graphics.DrawRectangle(pen, bounds);
                }
            }
        }

        private void dataGridViewPositions_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            // Игнорируем шапку таблицы и пустые строки
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            // Находим ячейки, у которых задан кастомный цвет (например, колонка "Цвет индикатора" или дни в плане)
            // Укажите здесь индекс или имя вашей цветной колонки (например, "Color" или индекс >= 4 для дней)
            if (e.ColumnIndex == 3 || e.ColumnIndex >= 4)
            {
                // 🌟 ГЛАВНЫЙ СЕКРЕТ: Если ячейка выделена, мы принудительно заставляем WinForms
                // использовать её оригинальный BackColor вместо системного SelectionBackColor!
                if ((e.State & DataGridViewElementStates.Selected) != 0)
                {
                    // Задаем цвет фона выделения равным её собственному цвету ячейки
                    e.CellStyle.SelectionBackColor = e.CellStyle.BackColor;

                    // Цвет текста выделения делаем контрастным (черным)
                    e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
                }
            }
        }

        private async void dataGridViewPositions_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            /*
          ulong id = (ulong)gridPositions.CurrentRow.Tag;
            var current = _positionsList.Find(x => x.Id == id);
            if (current == null) return;

            using (var form = new FormAddPosition(current))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var param = new ConnectionParameter();
                    var service = new PositionService(param.GetMySQLConnectionString());

                    if (await service.UpdatePositionAsync(form.ResultModel))
                    {
                        await LoadPositionsGridAsync();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось сохранить изменения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
            }
          */
            if (e.RowIndex >= 1)
            {
                var gridPositions = (DataGridView)sender;

                if (gridPositions.CurrentRow == null || gridPositions.CurrentRow.Tag == null) return;

                ulong id = (ulong)gridPositions.CurrentRow.Tag;
                var selectedItem = _positionsList.Find(x => x.Id == id);

                if (selectedItem == null) return;

                using (var form = new FormAddPosition(selectedItem))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        var param = new ConnectionParameter();
                        var service = new PositionService(param.GetMySQLConnectionString());

                        if (await service.UpdatePositionAsync(form.ResultModel))
                        {
                            await LoadPositionsGridAsync();
                        }
                        else
                        {
                            MessageBox.Show("Не удалось сохранить изменения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        // =========================================================================
        // МОДУЛЬ УПРАВЛЕНИЯ ПОЛЯМИ КАРТОЧКИ СОТРУДНИКА
        // =========================================================================
        private async void materialButtonContactAdd_Click(object sender, EventArgs e)
        {
            using (var form = new FormAddContactType())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var param = new ConnectionParameter();
                    var service = new EmployeeManagementService(param.GetMySQLConnectionString());

                    if (await service.CreateContactTypeAsync(form.ResultModel))
                    {
                        await LoadContactTypesGridAsync();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось добавить поле в базу данных.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private async void materialButtonContactEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewContact.CurrentRow?.Tag == null) return;

            ulong id = (ulong)dataGridViewContact.CurrentRow.Tag;
            var current = _contactTypesList.Find(x => x.Id == id);
            if (current == null) return;

            using (var form = new FormAddContactType(current))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var param = new ConnectionParameter();
                    var service = new EmployeeManagementService(param.GetMySQLConnectionString());

                    if (await service.UpdateContactTypeAsync(form.ResultModel))
                    {
                        await LoadContactTypesGridAsync();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось сохранить изменения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private async void materialButtonContactDeactivate_Click(object sender, EventArgs e)
        {
            if (dataGridViewContact.CurrentRow?.Tag == null) return;

            ulong id = (ulong)dataGridViewContact.CurrentRow.Tag;
            var current = _contactTypesList.Find(x => x.Id == id);
            if (current == null) return;

            // Защита системного телефона от случайного отключения
            if (current.Code == "phone" && current.IsActive)
            {
                MessageBox.Show("Поле «Телефон» является системным и используется в основной карточке. Его нельзя отправить в архив.",
                    "Системное поле", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var param = new ConnectionParameter();
            var service = new EmployeeManagementService(param.GetMySQLConnectionString());

            if (await service.UpdateContactTypeStatusAsync(id, !current.IsActive))
            {
                await LoadContactTypesGridAsync();
            }
        }

        private async void materialButtonContactDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewContact.CurrentRow?.Tag == null) return;

            ulong id = (ulong)dataGridViewContact.CurrentRow.Tag;
            var current = _contactTypesList.Find(x => x.Id == id);
            if (current == null) return;

            if (current.Code == "phone")
            {
                MessageBox.Show("Системное поле «Телефон» защищено от удаления.", "Защита данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var param = new ConnectionParameter();
            var service = new EmployeeManagementService(param.GetMySQLConnectionString());

            if (await service.IsContactTypeUsedAsync(id))
            {
                var ask = MessageBox.Show(
                    $"Поле «{current.Name}» уже заполнено в карточках сотрудников, поэтому его полное удаление невозможно.\n\n" +
                    "Перенести его в архив? Данные у текущих сотрудников сохранятся, но поле исчезнет из списка для новых записей.",
                    "Защита данных", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (ask == DialogResult.Yes)
                {
                    await service.UpdateContactTypeStatusAsync(id, false);
                    await LoadContactTypesGridAsync();
                }
            }
            else
            {
                var ask = MessageBox.Show(
                    $"Вы уверены, что хотите навсегда удалить поле «{current.Name}»?",
                    "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (ask == DialogResult.Yes)
                {
                    await service.DeleteContactTypeAsync(id);
                    await LoadContactTypesGridAsync();
                }
            }
        }

        private async void materialSwitchConatct_CheckedChanged(object sender, EventArgs e)
        {
            await LoadContactTypesGridAsync();
        }

        private List<ContactTypeModel> _contactTypesList;

        private async Task LoadContactTypesGridAsync()
        {
            var gridContactTypes = dataGridViewContact;

            try
            {
                var param = new ConnectionParameter();
                var service = new EmployeeManagementService(param.GetMySQLConnectionString());

                gridContactTypes.DefaultCellStyle.SelectionBackColor = gridContactTypes.DefaultCellStyle.BackColor;
                gridContactTypes.DefaultCellStyle.SelectionForeColor = gridContactTypes.DefaultCellStyle.ForeColor;
                gridContactTypes.AllowUserToResizeRows = false;
                gridContactTypes.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;

                bool showAll = materialSwitchConatct.Checked;
                _contactTypesList = await service.GetContactTypesAsync(showAll);

                gridContactTypes.SuspendLayout();
                gridContactTypes.Rows.Clear();
                gridContactTypes.Columns.Clear();

                // Настройка колонок
                gridContactTypes.Columns.Add("Id", "ID");
                gridContactTypes.Columns.Add("Number", "№");
                gridContactTypes.Columns.Add("Name", "Наименование поля");
                gridContactTypes.Columns.Add("DataType", "Формат данных");
                gridContactTypes.Columns.Add("Status", "Статус");
                gridContactTypes.Columns.Add("Description", "Описание / Примечание");

                int rowFirst = gridContactTypes.Rows.Add();

                gridContactTypes.Rows[rowFirst].Height = 40;

                GridHelper.MergeCells(gridContactTypes, "№", rowFirst, 1, 1, 1, Color.Gray, Color.White, gridContactTypes.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridContactTypes, "Наименование поля", rowFirst, 2, 1, 1, Color.Gray, Color.White, gridContactTypes.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridContactTypes, "Формат данных", rowFirst, 3, 1, 1, Color.Gray, Color.White, gridContactTypes.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridContactTypes, "Статус", rowFirst, 4, 1, 1, Color.Gray, Color.White, gridContactTypes.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridContactTypes, "Описание / Примечание", rowFirst, 5, 1, 1, Color.Gray, Color.White, gridContactTypes.Font, StringAlignment.Center, StringAlignment.Center);

                gridContactTypes.Columns["Id"].Visible = false;
                gridContactTypes.Columns["Number"].Width = 20;
                gridContactTypes.Columns["Name"].Width = 220;
                gridContactTypes.Columns["DataType"].Width = 170;
                gridContactTypes.Columns["Status"].Width = 110;

                // Растягиваем описание на всю оставшуюся ширину
                gridContactTypes.Columns["Description"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                gridContactTypes.Columns["Description"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;

                // Выравниваем шрифт чередующихся строк (чтобы не скакал размер)
                gridContactTypes.AlternatingRowsDefaultCellStyle = gridContactTypes.DefaultCellStyle;

                foreach (var item in _contactTypesList)
                {
                    int rowIndex = gridContactTypes.Rows.Add();
                    var row = gridContactTypes.Rows[rowIndex];

                    gridContactTypes.Rows[rowIndex].Height = 30;

                    GridHelper.MergeCells(gridContactTypes, rowIndex.ToString(), rowIndex, 1, 1, 1, Color.Gray, Color.White, gridContactTypes.Font, StringAlignment.Center, StringAlignment.Center);

                    row.Tag = item.Id;
                    row.Cells["Name"].Value = item.Name;
                    row.Cells["DataType"].Value = item.DataTypeDisplay;
                    row.Cells["Status"].Value = item.IsActive ? "Активно" : "В архиве";
                    row.Cells["Description"].Value = item.Description;

                    if (!item.IsActive)
                    {
                        row.DefaultCellStyle.ForeColor = Color.Gray;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочника полей: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                gridContactTypes.ResumeLayout();
                dataGridViewContact_SelectionChanged(null, null);
            }
        }

        private void dataGridViewContact_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridViewContact_SelectionChanged(object sender, EventArgs e)
        {
            bool isSelected = dataGridViewContact.CurrentRow?.Tag != null;

            materialButtonContactEdit.Enabled = isSelected;
            materialButtonContactDelete.Enabled = isSelected;
            materialButtonContactDeactivate.Enabled = isSelected;

            if (isSelected)
            {
                ulong id = (ulong)dataGridViewContact.CurrentRow.Tag;
                var current = _contactTypesList.Find(x => x.Id == id);
                if (current != null)
                {
                    materialButtonContactDeactivate.Text = current.IsActive ? "В архив" : "Восстановить";
                    return;
                }
            }

            materialButtonContactDeactivate.Text = "В архив";
        }

        private void dataGridViewContact_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex <= 0) return;
            // Игнорируем клики по шапке таблицы (индекс -1)
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var grid = (DataGridView)sender;

            // 1. Если кликнули по первой строке (индекс 0) — запрещаем её выделять
            if (e.RowIndex == 0)
            {
                grid.ClearSelection();
                return;
            }

            grid.Invalidate();
        }

        private void dataGridViewContact_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            if (e.RowIndex == 0) return;

            var grid = (DataGridView)sender;

            // ПРОВЕРКА №2: Проверяем, является ли текущая рисуемая строка АКТИВНОЙ (выбранной пользователем)
            if (grid.CurrentRow != null && grid.CurrentRow.Index == e.RowIndex)
            {
                // Берем границы строки с небольшим отступом внутрь, чтобы линия не обрезалась
                Rectangle bounds = new Rectangle(
                    e.RowBounds.Left + 0,
                    e.RowBounds.Top + 0,
                    e.RowBounds.Width - 1,
                    e.RowBounds.Height - 1
                );

                // Рисуем рамку ярким цветом для теста
                using (Pen pen = new Pen(Color.Orange, 2))
                {
                    e.Graphics.DrawRectangle(pen, bounds);
                }
            }
        }

        private void dataGridViewContact_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            // Игнорируем шапку таблицы и пустые строки
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            // Находим ячейки, у которых задан кастомный цвет (например, колонка "Цвет индикатора" или дни в плане)
            // Укажите здесь индекс или имя вашей цветной колонки (например, "Color" или индекс >= 4 для дней)
            if (e.ColumnIndex == 3 || e.ColumnIndex >= 4)
            {
                // 🌟 ГЛАВНЫЙ СЕКРЕТ: Если ячейка выделена, мы принудительно заставляем WinForms
                // использовать её оригинальный BackColor вместо системного SelectionBackColor!
                if ((e.State & DataGridViewElementStates.Selected) != 0)
                {
                    // Задаем цвет фона выделения равным её собственному цвету ячейки
                    e.CellStyle.SelectionBackColor = e.CellStyle.BackColor;

                    // Цвет текста выделения делаем контрастным (черным)
                    e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
                }
            }
        }

        private async void dataGridViewContact_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 1)
            {
                var dataGridViewContact = (DataGridView)sender;

                if (dataGridViewContact.CurrentRow?.Tag == null) return;

                ulong id = (ulong)dataGridViewContact.CurrentRow.Tag;
                var current = _contactTypesList.Find(x => x.Id == id);
                if (current == null) return;

                using (var form = new FormAddContactType(current))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        var param = new ConnectionParameter();
                        var service = new EmployeeManagementService(param.GetMySQLConnectionString());

                        if (await service.UpdateContactTypeAsync(form.ResultModel))
                        {
                            await LoadContactTypesGridAsync();
                        }
                        else
                        {
                            MessageBox.Show("Не удалось сохранить изменения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }


        // =========================================================================
        // ВИДИМОСТЬ ВКЛАДОК ДЛЯ ПОЛЬЗОВАТЕЛЕЙ
        // =========================================================================
        private bool _isLoadingPermissionsMatrix = false;

        private async Task LoadTabPermissionsMatrixAsync()
        {
            _isLoadingPermissionsMatrix = true;

            try
            {
                var authService = new AuthService(parameter.GetMySQLConnectionString());
                var matrix = await authService.GetTabPermissionsMatrixAsync();

                gridTabPermissions.SuspendLayout();
                gridTabPermissions.Rows.Clear();
                gridTabPermissions.Columns.Clear();

                // 1. Колонка с названием вкладки (только для чтения)
                var colTitle = new DataGridViewTextBoxColumn
                {
                    Name = "TabTitle",
                    HeaderText = "Раздел программы",
                    ReadOnly = true,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                };

                gridTabPermissions.Columns.Add("Number", "№");
                gridTabPermissions.Columns.Add(colTitle);

                // 2. Четыре колонки с чекбоксами по ролям (в Tag колонки кладем код роли в БД!)
                AddRoleCheckBoxColumn("guest", "Гость");
                AddRoleCheckBoxColumn("worker", "Сотрудник");
                AddRoleCheckBoxColumn("master", "Мастер");
                AddRoleCheckBoxColumn("chief", "Начальник / Диспетчер");

                int rowFirst = gridTabPermissions.Rows.Add();

                gridTabPermissions.Rows[rowFirst].Height = 40;

                GridHelper.MergeCells(gridTabPermissions, "№", rowFirst, 0, 1, 1, Color.Gray, Color.White, gridTabPermissions.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridTabPermissions, "Раздел программы", rowFirst, 1, 1, 1, Color.Gray, Color.White, gridTabPermissions.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridTabPermissions, "Гость", rowFirst, 2, 1, 1, Color.Gray, Color.White, gridTabPermissions.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridTabPermissions, "Сотрудник", rowFirst, 3, 1, 1, Color.Gray, Color.White, gridTabPermissions.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridTabPermissions, "Заместитель начальника / Мастер", rowFirst, 4, 1, 1, Color.Gray, Color.White, gridTabPermissions.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridTabPermissions, "Начальник / Диспетчер", rowFirst, 5, 1, 1, Color.Gray, Color.White, gridTabPermissions.Font, StringAlignment.Center, StringAlignment.Center);

                gridTabPermissions.Columns["Number"].Width = 20;
                gridTabPermissions.Columns["TabTitle"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                // Выравниваем стиль и шрифт строк
                gridTabPermissions.DefaultCellStyle.SelectionBackColor = gridTabPermissions.DefaultCellStyle.BackColor;
                gridTabPermissions.DefaultCellStyle.SelectionForeColor = gridTabPermissions.DefaultCellStyle.ForeColor;
                gridTabPermissions.AlternatingRowsDefaultCellStyle = gridTabPermissions.DefaultCellStyle;
                gridTabPermissions.RowHeadersVisible = false;
                gridTabPermissions.AllowUserToAddRows = false;
                gridTabPermissions.AllowUserToResizeRows = false;
                gridTabPermissions.SelectionMode = DataGridViewSelectionMode.CellSelect;

                // Запрещаем редактировать матрицу обычным пользователям (на всякий случай)
                gridTabPermissions.ReadOnly = !UserSession.IsChief;

                foreach (var rowItem in matrix)
                {
                    int rowIndex = gridTabPermissions.Rows.Add();
                    var row = gridTabPermissions.Rows[rowIndex];

                    gridTabPermissions.Rows[rowIndex].Height = 30;

                    GridHelper.MergeCells(gridTabPermissions, rowIndex.ToString(), rowIndex, 0, 1, 1, Color.Gray, Color.White, gridTabPermissions.Font, StringAlignment.Center, StringAlignment.Center);

                    row.Tag = rowItem.TabName; // Сохраняем системное имя вкладки ("tabPage3" и т.д.)
                    row.Cells["TabTitle"].Value = rowItem.TabTitle;
                    row.Cells["guest"].Value = rowItem.GuestAllowed;
                    row.Cells["worker"].Value = rowItem.WorkerAllowed;
                    row.Cells["master"].Value = rowItem.MasterAllowed;
                    row.Cells["chief"].Value = rowItem.ChiefAllowed;
                }

                gridTabPermissions.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки матрицы прав: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                gridTabPermissions.AlternatingRowsDefaultCellStyle.Alignment = DataGridViewContentAlignment.NotSet;
                foreach (DataGridViewColumn col in gridTabPermissions.Columns)
                {
                    if (col is DataGridViewCheckBoxColumn)
                    {
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                }

                gridTabPermissions.ResumeLayout();
                _isLoadingPermissionsMatrix = false;
            }
        }

        private void AddRoleCheckBoxColumn(string roleCode, string headerText)
        {
            var col = new DataGridViewCheckBoxColumn
            {
                Name = roleCode,
                HeaderText = headerText,
                Width = 220,
                ReadOnly = false
            };

            // Жестко фиксируем выравнивание по центру и для заголовка, и для самих ячеек с галочками
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            gridTabPermissions.Columns.Add(col);
        }

        private void gridTabPermissions_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gridTabPermissions.IsCurrentCellDirty && gridTabPermissions.CurrentCell is DataGridViewCheckBoxCell)
            {
                gridTabPermissions.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private async void gridTabPermissions_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_isLoadingPermissionsMatrix || e.RowIndex < 0 || e.ColumnIndex <= 0) return;

            var row = gridTabPermissions.Rows[e.RowIndex];
            var col = gridTabPermissions.Columns[e.ColumnIndex];

            string tabName = row.Tag?.ToString();
            string roleCode = col.Name; // "guest", "worker", "master" или "chief"

            if (string.IsNullOrEmpty(tabName) || string.IsNullOrEmpty(roleCode)) return;

            bool isAllowed = Convert.ToBoolean(row.Cells[e.ColumnIndex].Value ?? false);

            // Защита от случайного снятия галочки со вкладки "Пользователи" у Начальника, чтобы не потерять доступ к настройкам
            if (roleCode == "chief" && tabName == "tabPage7" && !isAllowed && !UserSession.IsSuperAdmin)
            {
                MessageBox.Show("Нельзя отключить доступ к разделу «Пользователи» для своей же роли.",
                    "Защита настроек", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                _isLoadingPermissionsMatrix = true;
                row.Cells[e.ColumnIndex].Value = true;
                _isLoadingPermissionsMatrix = false;
                return;
            }

            var authService = new AuthService(parameter.GetMySQLConnectionString());
            bool saved = await authService.UpdateTabPermissionAsync(roleCode, tabName, isAllowed);

            // Если Начальник изменил права своей текущей роли — сразу применяем изменения к боковому меню!
            if (saved && !UserSession.IsSuperAdmin && UserSession.SystemRole == roleCode)
            {
                await ApplyUserPermissions();
            }
        }

        // =========================================================================
        // АВТОРИЗАЦИЯ СОТРУДНИКА
        // =========================================================================
        private async Task ApplyUserPermissions()
        {
            // 1. Обновляем шапку пользователя
            if (UserSession.IsAuthenticated)
            {
                string roleRu = UserSession.IsSuperAdmin ? "Системный администратор"
                              : UserSession.IsChief ? "Начальник/Диспетчер"
                              : UserSession.IsMaster ? "Заместитель начальника"
                              : "Рядовой сотрудник";

                labelCurrentUser.Text = $"👤 {UserSession.EmployeeFullName} \n      {roleRu}";
                //btnAuthAction.Text = "Сменить";
                btnAuthAction.Icon = IconChar.ExchangeAlt.ToBitmap(IconFont.Auto, 48, Color.White);
                btnLogout.Icon = IconChar.SignOutAlt.ToBitmap(IconFont.Auto, 48, Color.White);
                btnLogout.Visible = true;
            }
            else
            {
                labelCurrentUser.Text = "👤 Гость (только просмотр)";
                //btnAuthAction.Text = "Войти";
                btnAuthAction.Icon = IconChar.SignInAlt.ToBitmap(IconFont.Auto, 48, Color.White);
                btnLogout.Visible = false;
            }

            if (btnLogout.Visible)
            {
                btnAuthAction.Left = btnLogout.Left - btnAuthAction.Width - 8;
            }
            else
            {
                // Если кнопка "Выйти" скрыта (гость), прижимаем кнопку "Войти" к правому краю
                btnAuthAction.Left = this.ClientSize.Width - btnAuthAction.Width - 15;
            }

            labelCurrentUser.Left = btnAuthAction.Left - labelCurrentUser.Width - 12;

            // 2. Загружаем разрешённые вкладки из БД и обновляем боковое меню
            var authService = new AuthService(parameter.GetMySQLConnectionString());
            var allowedTabs = await authService.GetAllowedTabsForCurrentUserAsync();

            UpdateVisibleTabs(allowedTabs);
        }

        private void PlaceUserControlsInHeader()
        {
            // Высота основной зеленой шапки: с 24 по 64 пиксель (высота 40px)
            // Размещаем элементы по вертикали на Y = 28 (высота кнопок ~32px — встанут ровно по центру шапки)
            int topY = 42;
            int rightMargin = 15;

            // Для btnLogout
            btnLogout.AutoSize = false;
            btnLogout.MinimumSize = new Size(0, 0);
            btnLogout.MaximumSize = new Size(40, 40); // Жестко фиксируем предел
            btnLogout.Size = new Size(36, 36);

            // Для btnAuthAction
            btnAuthAction.AutoSize = false;
            btnAuthAction.MinimumSize = new Size(0, 0);
            btnAuthAction.MaximumSize = new Size(40, 40);
            btnAuthAction.Size = new Size(36, 36);

            // 1. Кнопка "Выйти" (крайняя справа)
            btnLogout.Size = new Size(36, 36);
            btnLogout.Location = new Point(this.ClientSize.Width - btnLogout.Width - rightMargin, topY);
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.BringToFront();

            // 2. Кнопка "Войти" / "Сменить" (левее кнопки "Выйти")
            btnAuthAction.Size = new Size(36, 36);
            btnAuthAction.Location = new Point(btnLogout.Left - btnAuthAction.Width - 8, topY);
            btnAuthAction.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAuthAction.BringToFront();

            // 3. Надпись с именем пользователя и ролью (левее кнопок)
            labelCurrentUser.AutoSize = true;
            labelCurrentUser.BackColor = Color.Transparent;
            labelCurrentUser.ForeColor = Color.White;
            labelCurrentUser.Font = new Font("Segoe UI", 14F, FontStyle.Regular);

            // Выравниваем текст по вертикальному центру кнопок и прижимаем справа к кнопке входа
            labelCurrentUser.Location = new Point(btnAuthAction.Left - labelCurrentUser.Width - 12, topY - 0);
            labelCurrentUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelCurrentUser.BringToFront();
        }


        // Кнопка "Войти" / "Сменить"
        private async void btnAuthAction_Click(object sender, EventArgs e)
        {
            using (var authForm = new FormAuth(AuthFormMode.Login))
            {
                if (authForm.ShowDialog() == DialogResult.OK)
                {
                    // Пользователь успешно вошел — перестраиваем вкладки и права без перезапуска программы
                    await ApplyUserPermissions();
                }
            }
        }

        // Кнопка "Выйти" (возврат в гостевой режим без закрытия окна)
        private async void btnLogout_Click(object sender, EventArgs e)
        {
            UserSession.Clear();

            // Переключаемся на первую (общедоступную) вкладку шахматки
            //materialTabControl1.SelectedIndex = 0;

            var authService = new AuthService(parameter.GetMySQLConnectionString());
            await authService.LogoutAsync(UserSession.UserId);

            //materialTabControl1.SelectedTab = tabPage1;
            await ApplyUserPermissions();
        }

        private void materialTabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            /*if (!IsTabAllowed(e.TabPage))
            {
                e.Cancel = true;

                string message = UserSession.IsAuthenticated
                    ? $"У вашей учётной записи недостаточно прав для доступа к разделу «{e.TabPage.Text}»."
                    : $"Раздел «{e.TabPage.Text}» закрыт в гостевом режиме. Пожалуйста, авторизуйтесь.";

                MessageBox.Show(message, "Ограничение доступа", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }*/
        }
        private void UpdateVisibleTabs(List<string> allowedTabNames)
        {
            IntPtr handle = materialTabControl1.Handle;

            // Замораживаем отрисовку окна, чтобы скрыть мерцание левой панели
            SendMessage(this.Handle, WM_SETREDRAW, false, 0);

            materialTabControl1.SuspendLayout();
            TabPage previouslySelected = materialTabControl1.SelectedTab;

            this.DrawerTabControl = null;

            try
            {
                TabPage[] allExtraTabs = { tabPage3, tabPage4, tabPage5, tabPage6, tabPage7, tabPage8, tabPage9 };

                // Запоминаем исходные ключи до удаления
                var keys = allExtraTabs.ToDictionary(t => t, t => t.ImageKey);

                foreach (var tab in allExtraTabs)
                {
                    if (materialTabControl1.TabPages.Contains(tab))
                        materialTabControl1.TabPages.Remove(tab);
                }

                materialTabControl1.SelectedIndex = 0;

                // Вставляем разрешённые вкладки
                int insertIndex = 2;
                foreach (var tab in allExtraTabs)
                {
                    if (UserSession.IsSuperAdmin || allowedTabNames.Contains(tab.Name))
                    {
                        materialTabControl1.TabPages.Insert(insertIndex++, tab);

                        string key = keys[tab];
                        tab.ImageKey = string.Empty;
                        tab.ImageKey = key;
                    }
                }

                // Выравниваем индексы в ImageList под текущий порядок видимых вкладок
                if (materialTabControl1.ImageList != null)
                {
                    var imgList = materialTabControl1.ImageList;
                    var orderedImages = new List<(string Key, Image Img)>();

                    foreach (TabPage visibleTab in materialTabControl1.TabPages)
                    {
                        if (!string.IsNullOrEmpty(visibleTab.ImageKey) && imgList.Images.ContainsKey(visibleTab.ImageKey))
                        {
                            orderedImages.Add((visibleTab.ImageKey, new Bitmap(imgList.Images[visibleTab.ImageKey])));
                        }
                    }

                    var remainingImages = new List<(string Key, Image Img)>();
                    foreach (string existingKey in imgList.Images.Keys)
                    {
                        if (!orderedImages.Any(x => x.Key == existingKey))
                        {
                            remainingImages.Add((existingKey, new Bitmap(imgList.Images[existingKey])));
                        }
                    }

                    imgList.Images.Clear();
                    foreach (var item in orderedImages) imgList.Images.Add(item.Key, item.Img);
                    foreach (var item in remainingImages) imgList.Images.Add(item.Key, item.Img);
                }

                if (previouslySelected != null && materialTabControl1.TabPages.Contains(previouslySelected))
                {
                    materialTabControl1.SelectedTab = previouslySelected;
                }
                else
                {
                    materialTabControl1.SelectedIndex = 0;
                }
            }
            finally
            {
                this.DrawerTabControl = materialTabControl1;
                materialTabControl1.ResumeLayout();

                // Пересчитываем иконки для свёрнутого состояния меню
                if (this.DrawerShowIconsWhenHidden)
                {
                    this.DrawerShowIconsWhenHidden = false;
                    this.DrawerShowIconsWhenHidden = true;
                }

                // Размораживаем отрисовку и обновляем окно одним плавным кадром
                SendMessage(this.Handle, WM_SETREDRAW, true, 0);
                this.Refresh();
            }
        }

        // =========================================================================
        // МОДЕРАЦИЯ ПОЛЬЗОВАТЕЛЕЙ
        // =========================================================================
        private async Task LoadUsersModerationGridAsync()
        {
            try
            {
                var authService = new AuthService(parameter.GetMySQLConnectionString());
                _usersModerationList = await authService.GetAllUsersForModerationAsync();

                gridUsersModeration.DefaultCellStyle.SelectionBackColor = gridUsersModeration.DefaultCellStyle.BackColor;
                gridUsersModeration.DefaultCellStyle.SelectionForeColor = gridUsersModeration.DefaultCellStyle.ForeColor;
                gridUsersModeration.AllowUserToResizeRows = false;
                gridUsersModeration.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;

                gridUsersModeration.SuspendLayout();
                gridUsersModeration.Rows.Clear();
                gridUsersModeration.Columns.Clear();

                gridUsersModeration.Columns.Add("Number", "№");
                gridUsersModeration.Columns.Add("Login", "Логин");
                gridUsersModeration.Columns.Add("Employee", "Привязанный сотрудник");
                gridUsersModeration.Columns.Add("Position", "Должность");
                gridUsersModeration.Columns.Add("Role", "Права доступа");
                gridUsersModeration.Columns.Add("Status", "Статус");
                gridUsersModeration.Columns.Add("LastLogin", "Последний вход");

                int rowFirst = gridUsersModeration.Rows.Add();

                gridUsersModeration.Rows[rowFirst].Height = 40;

                GridHelper.MergeCells(gridUsersModeration, "№", rowFirst, 0, 1, 1, Color.Gray, Color.White, gridUsersModeration.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridUsersModeration, "Логин", rowFirst, 1, 1, 1, Color.Gray, Color.White, gridUsersModeration.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridUsersModeration, "Привязанный сотрудник", rowFirst, 2, 1, 1, Color.Gray, Color.White, gridUsersModeration.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridUsersModeration, "Должность", rowFirst, 3, 1, 1, Color.Gray, Color.White, gridUsersModeration.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridUsersModeration, "Права доступа", rowFirst, 4, 1, 1, Color.Gray, Color.White, gridUsersModeration.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridUsersModeration, "Статус", rowFirst, 5, 1, 1, Color.Gray, Color.White, gridUsersModeration.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridUsersModeration, "Последний вход", rowFirst, 6, 1, 1, Color.Gray, Color.White, gridUsersModeration.Font, StringAlignment.Center, StringAlignment.Center);

                gridUsersModeration.Columns["Number"].Width = 20;
                gridUsersModeration.Columns["Login"].Width = 200;
                gridUsersModeration.Columns["Employee"].Width = 400;
                gridUsersModeration.Columns["Position"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                gridUsersModeration.Columns["Role"].Width = 280;
                gridUsersModeration.Columns["Status"].Width = 200;
                gridUsersModeration.Columns["LastLogin"].Width = 140;

                gridUsersModeration.AlternatingRowsDefaultCellStyle = gridUsersModeration.DefaultCellStyle;
                gridUsersModeration.RowHeadersVisible = false;
                gridUsersModeration.AllowUserToAddRows = false;
                gridUsersModeration.ReadOnly = true;
                gridUsersModeration.MultiSelect = false;
                gridUsersModeration.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                foreach (var u in _usersModerationList)
                {
                    int rowIndex = gridUsersModeration.Rows.Add();
                    var row = gridUsersModeration.Rows[rowIndex];

                    gridUsersModeration.Rows[rowIndex].Height = 30;

                    GridHelper.MergeCells(gridUsersModeration, rowIndex.ToString(), rowIndex, 0, 1, 1, Color.Gray, Color.White, gridUsersModeration.Font, StringAlignment.Center, StringAlignment.Center);

                    row.Tag = u.Id;
                    row.Cells["Login"].Value = u.Login;
                    row.Cells["Employee"].Value = u.EmployeeDisplay;
                    row.Cells["Position"].Value = u.PositionName ?? "—";
                    row.Cells["Role"].Value = u.RoleDisplay;
                    row.Cells["Status"].Value = u.StatusDisplay;
                    row.Cells["LastLogin"].Value = u.LastLoginAt.HasValue ? u.LastLoginAt.Value.ToString("dd.MM.yyyy HH:mm") : "Никогда";

                    // Подсвечиваем заявки, ожидающие модерации, мягким желтым цветом
                    if (u.AccountStatus == "pending")
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 249, 196);
                    }
                    else if (u.AccountStatus == "blocked")
                    {
                        row.DefaultCellStyle.ForeColor = Color.Gray;
                    }
                }

                gridUsersModeration.ClearSelection();             
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочника полей: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                gridUsersModeration.ResumeLayout();
                UpdateUserModerationButtons();
                gridUsersModeration_SelectionChanged(null, null);
            }
        }
        private void UpdateUserModerationButtons()
        {
            if (gridUsersModeration.CurrentRow?.Tag == null)
            {
                btnApproveUser.Enabled = false;
                btnToggleBlockUser.Enabled = false;
                btnResetUserPassword.Enabled = false;
                btnDeleteUser.Enabled = false;
                return;
            }

            ulong selectedId = (ulong)gridUsersModeration.CurrentRow.Tag;
            var user = _usersModerationList.Find(x => x.Id == selectedId);
            if (user == null) return;

            // Нельзя заблокировать или удалить самого себя или главного суперадмина
            bool isSelfOrSuper = (user.Id == UserSession.UserId) || user.IsSuperAdmin;

            btnApproveUser.Enabled = (user.AccountStatus == "pending");
            btnToggleBlockUser.Enabled = !isSelfOrSuper && (user.AccountStatus != "pending");
            btnToggleBlockUser.Text = (user.AccountStatus == "blocked") ? "Разблокировать" : "Заблокировать";

            btnResetUserPassword.Enabled = !user.IsSuperAdmin || UserSession.IsSuperAdmin;
            btnDeleteUser.Enabled = !isSelfOrSuper;
        }
        private void gridUsersModeration_SelectionChanged(object sender, EventArgs e)
        {
            UpdateUserModerationButtons();
        }

        private async void btnApproveUser_Click(object sender, EventArgs e)
        {
            if (gridUsersModeration.CurrentRow?.Tag == null) return;
            ulong id = (ulong)gridUsersModeration.CurrentRow.Tag;

            var authService = new AuthService(parameter.GetMySQLConnectionString());
            if (await authService.SetUserAccountStatusAsync(id, "active"))
            {
                await LoadUsersModerationGridAsync();
            }
        }

        private async void btnToggleBlockUser_Click(object sender, EventArgs e)
        {
            if (gridUsersModeration.CurrentRow?.Tag == null) return;
            ulong id = (ulong)gridUsersModeration.CurrentRow.Tag;
            var user = _usersModerationList.Find(x => x.Id == id);
            if (user == null) return;

            string nextStatus = (user.AccountStatus == "blocked") ? "active" : "blocked";
            var authService = new AuthService(parameter.GetMySQLConnectionString());

            if (await authService.SetUserAccountStatusAsync(id, nextStatus))
            {
                await LoadUsersModerationGridAsync();
            }
        }

        private async void btnResetUserPassword_Click(object sender, EventArgs e)
        {
            if (gridUsersModeration.CurrentRow?.Tag == null) return;
            ulong id = (ulong)gridUsersModeration.CurrentRow.Tag;
            var user = _usersModerationList.Find(x => x.Id == id);
            if (user == null) return;

            // Используем встроенный InputBox или небольшую форму ввода нового пароля
            string newPass = Microsoft.VisualBasic.Interaction.InputBox(
                $"Введите новый временный пароль для пользователя «{user.Login}» (минимум 4 символа):",
                "Сброс пароля", "");

            if (string.IsNullOrWhiteSpace(newPass)) return;

            if (newPass.Length < 4)
            {
                MessageBox.Show("Пароль должен содержать минимум 4 символа.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var authService = new AuthService(parameter.GetMySQLConnectionString());
            if (await authService.AdminResetPasswordAsync(id, newPass))
            {
                MessageBox.Show($"Пароль для «{user.Login}» успешно обновлён!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (gridUsersModeration.CurrentRow?.Tag == null) return;
            ulong id = (ulong)gridUsersModeration.CurrentRow.Tag;
            var user = _usersModerationList.Find(x => x.Id == id);
            if (user == null) return;

            var confirm = MessageBox.Show(
                $"Вы уверены, что хотите навсегда удалить учётную запись «{user.Login}»?\n(Сама карточка сотрудника при этом останется в базе).",
                "Удаление учётной записи", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                var authService = new AuthService(parameter.GetMySQLConnectionString());
                if (await authService.DeleteUserAccountAsync(id))
                {
                    await LoadUsersModerationGridAsync();
                }
            }
        }

        private void gridUsersModeration_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex <= 0) return;
            // Игнорируем клики по шапке таблицы (индекс -1)
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var grid = (DataGridView)sender;

            // 1. Если кликнули по первой строке (индекс 0) — запрещаем её выделять
            if (e.RowIndex == 0)
            {
                grid.ClearSelection();
                return;
            }

            grid.Invalidate();
        }

        private void gridUsersModeration_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            if (e.RowIndex == 0) return;

            var grid = (DataGridView)sender;

            // ПРОВЕРКА №2: Проверяем, является ли текущая рисуемая строка АКТИВНОЙ (выбранной пользователем)
            if (grid.CurrentRow != null && grid.CurrentRow.Index == e.RowIndex)
            {
                // Берем границы строки с небольшим отступом внутрь, чтобы линия не обрезалась
                Rectangle bounds = new Rectangle(
                    e.RowBounds.Left + 0,
                    e.RowBounds.Top + 0,
                    e.RowBounds.Width - 1,
                    e.RowBounds.Height - 1
                );

                // Рисуем рамку ярким цветом для теста
                using (Pen pen = new Pen(Color.Orange, 2))
                {
                    e.Graphics.DrawRectangle(pen, bounds);
                }
            }
        }

        private void gridUsersModeration_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            // Игнорируем шапку таблицы и пустые строки
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            // Находим ячейки, у которых задан кастомный цвет (например, колонка "Цвет индикатора" или дни в плане)
            // Укажите здесь индекс или имя вашей цветной колонки (например, "Color" или индекс >= 4 для дней)
            if (e.ColumnIndex == 3 || e.ColumnIndex >= 4)
            {
                // 🌟 ГЛАВНЫЙ СЕКРЕТ: Если ячейка выделена, мы принудительно заставляем WinForms
                // использовать её оригинальный BackColor вместо системного SelectionBackColor!
                if ((e.State & DataGridViewElementStates.Selected) != 0)
                {
                    // Задаем цвет фона выделения равным её собственному цвету ячейки
                    e.CellStyle.SelectionBackColor = e.CellStyle.BackColor;

                    // Цвет текста выделения делаем контрастным (черным)
                    e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
                }
            }
        }


        // =========================================================================
        // ЧЕРНОВИКИ НАЗНАЧЕНИЙ
        // =========================================================================
        private async Task LoadDraftsGridAsync()
        {
            try
            {
                var service = new EmployeeManagementService(parameter.GetMySQLConnectionString());
                _draftsList = await service.GetAllDraftOverridesAsync();

                gridDrafts.DefaultCellStyle.SelectionBackColor = gridDrafts.DefaultCellStyle.BackColor;
                gridDrafts.DefaultCellStyle.SelectionForeColor = gridDrafts.DefaultCellStyle.ForeColor;
                gridDrafts.AllowUserToResizeRows = false;
                gridDrafts.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;

                gridDrafts.SuspendLayout();
                gridDrafts.Rows.Clear();
                gridDrafts.Columns.Clear();

                gridDrafts.Columns.Add("Number", "№");
                gridDrafts.Columns.Add("Date", "Дата");
                gridDrafts.Columns.Add("Shift", "Смена");
                gridDrafts.Columns.Add("Employee", "Сотрудник");
                gridDrafts.Columns.Add("Equip", "Рабочее место");
                gridDrafts.Columns.Add("Type", "Тип корректировки");
                gridDrafts.Columns.Add("Comment", "Комментарий мастера");

                int rowFirst = gridDrafts.Rows.Add();

                gridDrafts.Rows[rowFirst].Height = 40;

                GridHelper.MergeCells(gridDrafts, "№", rowFirst, 0, 1, 1, Color.Gray, Color.White, gridDrafts.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridDrafts, "Дата", rowFirst, 1, 1, 1, Color.Gray, Color.White, gridDrafts.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridDrafts, "Смена", rowFirst, 2, 1, 1, Color.Gray, Color.White, gridDrafts.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridDrafts, "Сотрудник", rowFirst, 3, 1, 1, Color.Gray, Color.White, gridDrafts.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridDrafts, "Рабочее место", rowFirst, 4, 1, 1, Color.Gray, Color.White, gridDrafts.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridDrafts, "Тип корректировки", rowFirst, 5, 1, 1, Color.Gray, Color.White, gridDrafts.Font, StringAlignment.Center, StringAlignment.Center);
                GridHelper.MergeCells(gridDrafts, "Комментарий мастера", rowFirst, 6, 1, 1, Color.Gray, Color.White, gridDrafts.Font, StringAlignment.Center, StringAlignment.Center);

                gridDrafts.Columns["Number"].Width = 20;
                gridDrafts.Columns["Date"].Width = 95;
                gridDrafts.Columns["Shift"].Width = 120;
                gridDrafts.Columns["Employee"].Width = 210;
                gridDrafts.Columns["Equip"].Width = 200;
                gridDrafts.Columns["Type"].Width = 400;
                gridDrafts.Columns["Comment"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                gridDrafts.AlternatingRowsDefaultCellStyle = gridDrafts.DefaultCellStyle;
                gridDrafts.RowHeadersVisible = false;
                gridDrafts.AllowUserToAddRows = false;
                gridDrafts.AllowUserToResizeRows = false;
                gridDrafts.ReadOnly = true;
                gridDrafts.MultiSelect = true; // Разрешаем массовое выделение строк!
                gridDrafts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                foreach (var item in _draftsList)
                {
                    int rowIndex = gridDrafts.Rows.Add();
                    var row = gridDrafts.Rows[rowIndex];

                    gridDrafts.Rows[rowIndex].Height = 30;

                    GridHelper.MergeCells(gridDrafts, rowIndex.ToString(), rowIndex, 0, 1, 1, Color.Gray, Color.White, gridDrafts.Font, StringAlignment.Center, StringAlignment.Center);

                    row.Tag = item.Id;
                    row.Cells["Date"].Value = item.OverrideDate.ToString("dd.MM.yyyy");
                    row.Cells["Shift"].Value = item.ShiftName;
                    row.Cells["Employee"].Value = item.EmployeeFullName;
                    row.Cells["Equip"].Value = item.EquipmentName;
                    row.Cells["Type"].Value = item.ActionTypeDisplay;
                    row.Cells["Comment"].Value = item.Comment;

                    // Отмены подсвечиваем мягким розовым оттенком, назначения — желтым
                    row.DefaultCellStyle.BackColor = item.ActionTypeDisplay.StartsWith("Отмена")
                        ? Color.FromArgb(255, 235, 238)
                        : Color.FromArgb(255, 253, 231);
                }

                // Обновляем заголовок вкладки со счётчиком активных черновиков
                tabPage8.Text = _draftsList.Count > 0
                    ? $"Черновики назначений ({_draftsList.Count})"
                    : "Черновики назначений";

                gridDrafts.ClearSelection();
                UpdateDraftsActionButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки черновиков: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                gridDrafts.ResumeLayout();
            }
        }
        private void UpdateDraftsActionButtons()
        {
            int selectedCount = gridDrafts.SelectedRows.Count;
            bool hasSelection = selectedCount > 0;

            // Утверждать может ТОЛЬКО Начальник / Диспетчер / Суперадмин
            btnApproveDrafts.Visible = UserSession.IsChief;
            btnApproveDrafts.Enabled = UserSession.IsChief && hasSelection;
            btnApproveDrafts.Text = selectedCount > 1 ? $"Утвердить ({selectedCount})" : "Утвердить";

            // Отклонять/удалять могут и Диспетчер, и Мастер (если хочет отозвать свой черновик)
            btnRejectDrafts.Enabled = UserSession.CanAssignStaff && hasSelection;
            btnRejectDrafts.Text = selectedCount > 1 ? $"Отклонить ({selectedCount})" : "Отклонить";
        }

        private List<ulong> GetSelectedDraftIds()
        {
            var ids = new List<ulong>();
            foreach (DataGridViewRow row in gridDrafts.SelectedRows)
            {
                if (row.Tag is ulong id)
                {
                    ids.Add(id);
                }
            }
            return ids;
        }
        private void gridDrafts_SelectionChanged(object sender, EventArgs e)
        {
            UpdateDraftsActionButtons();
        }

        private async void btnApproveDrafts_Click(object sender, EventArgs e)
        {
            var ids = GetSelectedDraftIds();
            if (ids.Count == 0) return;

            var confirm = MessageBox.Show(
                $"Утвердить выбранные назначения ({ids.Count} шт.)? Они сразу попадут в рабочий план и табель.",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            var service = new EmployeeManagementService(parameter.GetMySQLConnectionString());
            if (await service.ApproveDraftsBatchAsync(ids))
            {
                await LoadDraftsGridAsync();
            }
        }

        private async void btnRejectDrafts_Click(object sender, EventArgs e)
        {
            var ids = GetSelectedDraftIds();
            if (ids.Count == 0) return;

            var confirm = MessageBox.Show(
                $"Отклонить и удалить выбранные черновики ({ids.Count} шт.)?",
                "Отклонение черновиков", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            var service = new EmployeeManagementService(parameter.GetMySQLConnectionString());
            if (await service.RejectDraftsBatchAsync(ids))
            {
                await LoadDraftsGridAsync();
            }
        }

        private async void btnRefreshDrafts_Click(object sender, EventArgs e)
        {
            await LoadDraftsGridAsync();
        }

        private void gridDrafts_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            // Игнорируем только клики по шапке таблицы (индекс -1)
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            // Перерисовываем таблицу, чтобы рамки обновились сразу при клике с Ctrl/Shift
            ((DataGridView)sender).Invalidate();
        }

        private void gridDrafts_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            // Применяем ко ВСЕМ колонкам строки (убрали ограничение e.ColumnIndex >= 4)
            if ((e.State & DataGridViewElementStates.Selected) != 0)
            {
                // Подменяем синий фон выделения на родной цвет строки (желтый или розовый)
                Color rowBackColor = e.CellStyle.BackColor.IsEmpty ? Color.White : e.CellStyle.BackColor;
                e.CellStyle.SelectionBackColor = rowBackColor;
                e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
            }
        }

        private void gridDrafts_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var grid = (DataGridView)sender;

            // Проверяем, входит ли рисуемая строка в число ВЫДЕЛЕННЫХ (работает для 1, 2, 5... строк!)
            if (grid.Rows[e.RowIndex].Selected)
            {
                Rectangle bounds = new Rectangle(
                    e.RowBounds.Left,
                    e.RowBounds.Top,
                    e.RowBounds.Width - 1,
                    e.RowBounds.Height - 1
                );

                using (Pen pen = new Pen(Color.Orange, 2))
                {
                    e.Graphics.DrawRectangle(pen, bounds);
                }
            }
        }



        // =========================================================================
        // ЧЕРНОВИКИ НАЗНАЧЕНИЙ
        // =========================================================================
        private async Task LoadMyProfileTabAsync()
        {
            if (!UserSession.IsAuthenticated) return;

            var authService = new AuthService(parameter.GetMySQLConnectionString());
            var profile = await authService.GetUserProfileAsync(UserSession.UserId);
            if (profile == null) return;

            // 1. Заполняем текстовые поля профиля
            lblProfileLogin.Text = $"Логин: {profile.Login} (в системе с {profile.CreatedAt:dd.MM.yyyy})";

            string roleRu = profile.IsSuperAdmin ? "Системный администратор (полный доступ)"
                          : profile.SystemRole == "chief" ? "Начальник / Диспетчер"
                          : profile.SystemRole == "master" ? "Мастер"
                          : "Сотрудник (просмотр)";
            lblProfileRole.Text = $"Роль: {roleRu}\nДолжность: {profile.PositionName ?? "Не указана"}";

            // 2. Заполняем список сотрудников для привязки
            var employees = await authService.GetAvailableEmployeesForProfileAsync(profile.EmployeeId);
            comboBoxProfileEmployee.DisplayMember = "FullName";
            comboBoxProfileEmployee.ValueMember = "Id";
            comboBoxProfileEmployee.DataSource = employees;
            comboBoxProfileEmployee.SelectedValue = profile.EmployeeId ?? 0;

            // Разрешаем менять привязку суперадмину, начальнику или если у пользователя ещё не выбран сотрудник
            bool canChangeLink = UserSession.IsChief || !profile.EmployeeId.HasValue;
            comboBoxProfileEmployee.Enabled = canChangeLink;
            btnSaveProfileEmployee.Enabled = canChangeLink;

            // 3. Статус привязки Telegram
            if (profile.TelegramChatId.HasValue)
            {
                lblProfileTelegramStatus.Text = $"Telegram: ✅ Привязан ({profile.TelegramUsername ?? $"ID: {profile.TelegramChatId}"})";
                lblProfileTelegramStatus.ForeColor = Color.ForestGreen;
                btnUnlinkTelegram.Visible = true;
            }
            else if (!string.IsNullOrEmpty(profile.TelegramLinkCode) && profile.TelegramLinkExpiresAt > DateTime.Now)
            {
                lblProfileTelegramStatus.Text = $"Код привязки: {profile.TelegramLinkCode} (действует до {profile.TelegramLinkExpiresAt:HH:mm})\nОтправьте боту команду: /link {profile.TelegramLinkCode}";
                lblProfileTelegramStatus.ForeColor = Color.DarkOrange;
                btnUnlinkTelegram.Visible = false;
            }
            else
            {
                lblProfileTelegramStatus.Text = "Telegram: ❌ Не привязан";
                lblProfileTelegramStatus.ForeColor = Color.Gray;
                btnUnlinkTelegram.Visible = false;
            }

            // 4. Загружаем личный график смен на 14 дней вперёд
            await LoadMyUpcomingShiftsGridAsync(profile.EmployeeId);
        }

        private async Task LoadMyUpcomingShiftsGridAsync(ulong? employeeId)
        {
            gridMyUpcomingShifts.SuspendLayout();
            gridMyUpcomingShifts.Rows.Clear();
            gridMyUpcomingShifts.Columns.Clear();

            gridMyUpcomingShifts.Columns.Add("Date", "Дата");
            gridMyUpcomingShifts.Columns.Add("Day", "День недели");
            gridMyUpcomingShifts.Columns.Add("Shift", "Смена");
            gridMyUpcomingShifts.Columns.Add("Equip", "Рабочее место");
            gridMyUpcomingShifts.Columns.Add("Status", "Статус");

            gridMyUpcomingShifts.Columns["Date"].Width = 95;
            gridMyUpcomingShifts.Columns["Day"].Width = 105;
            gridMyUpcomingShifts.Columns["Shift"].Width = 160;
            gridMyUpcomingShifts.Columns["Equip"].Width = 170;
            gridMyUpcomingShifts.Columns["Status"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            gridMyUpcomingShifts.AlternatingRowsDefaultCellStyle = gridMyUpcomingShifts.DefaultCellStyle;
            gridMyUpcomingShifts.RowHeadersVisible = false;
            gridMyUpcomingShifts.AllowUserToAddRows = false;
            gridMyUpcomingShifts.ReadOnly = true;
            gridMyUpcomingShifts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            if (!employeeId.HasValue || employeeId.Value == 0)
            {
                gridMyUpcomingShifts.Rows.Add("—", "—", "Учётная запись не привязана к сотруднику", "—", "—");
                gridMyUpcomingShifts.ResumeLayout();
                return;
            }

            var authService = new AuthService(parameter.GetMySQLConnectionString());
            var shifts = await authService.GetEmployeeUpcomingShiftsAsync(employeeId.Value, 35);
            var ruCulture = new System.Globalization.CultureInfo("ru-RU");

            foreach (var s in shifts)
            {
                int idx = gridMyUpcomingShifts.Rows.Add();
                var row = gridMyUpcomingShifts.Rows[idx];

                string dayName = s.ShiftDate.ToString("dddd", ruCulture);
                dayName = char.ToUpper(dayName[0]) + dayName.Substring(1);

                string shiftDisplay = s.ShiftName == "Выходной"
                    ? "Выходной"
                    : $"{s.ShiftName} ({s.TimeStart:hh\\:mm}–{s.TimeEnd:hh\\:mm})";

                row.Cells["Date"].Value = s.ShiftDate.ToString("dd.MM.yyyy");
                row.Cells["Day"].Value = dayName;
                row.Cells["Shift"].Value = shiftDisplay;
                row.Cells["Equip"].Value = s.IsWorking ? s.EquipmentName : "—";
                row.Cells["Status"].Value = s.StatusText;

                if (s.StatusText.StartsWith("❌") || s.StatusText.StartsWith("🚫"))
                {
                    row.DefaultCellStyle.ForeColor = Color.Firebrick;
                }
                else if (s.IsWorking)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(232, 245, 233); // Мягкий зелёный для рабочих смен
                }
                else
                {
                    row.DefaultCellStyle.ForeColor = Color.Gray;
                }
            }

            gridMyUpcomingShifts.ClearSelection();
            gridMyUpcomingShifts.ResumeLayout();
        }


        private async void btnSaveProfileEmployee_Click(object sender, EventArgs e)
        {
            if (comboBoxProfileEmployee.SelectedValue == null) return;
            ulong selectedEmpId = Convert.ToUInt64(comboBoxProfileEmployee.SelectedValue);

            var authService = new AuthService(parameter.GetMySQLConnectionString());
            var result = await authService.UpdateLinkedEmployeeAsync(UserSession.UserId, selectedEmpId == 0 ? (ulong?)null : selectedEmpId);

            if (result.IsSuccess)
            {
                MessageBox.Show("Привязка сотрудника успешно обновлена!", "Профиль", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ApplyUserPermissions(); // Мгновенно обновляем ФИО и права в шапке и меню!
                await LoadMyProfileTabAsync();
            }
            else
            {
                MessageBox.Show(result.ErrorMessage, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnProfileChangePassword_Click(object sender, EventArgs e)
        {
            using (var authForm = new FormAuth(AuthFormMode.ChangePassword))
            {
                authForm.ShowDialog(this);
            }
        }

        private async void btnGenerateTelegramCode_Click(object sender, EventArgs e)
        {
            var authService = new AuthService(parameter.GetMySQLConnectionString());
            string code = await authService.GenerateTelegramLinkCodeAsync(UserSession.UserId);

            // Копируем команду в буфер обмена для удобства пользователя
            Clipboard.SetText($"/link {code}");
            await LoadMyProfileTabAsync();

            MessageBox.Show($"Код привязки {code} сгенерирован и скопирован в буфер обмена!\nОтправьте боту команду: /link {code}",
                "Привязка Telegram", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void btnUnlinkTelegram_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Отвязать аккаунт Telegram от этой учётной записи?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            var authService = new AuthService(parameter.GetMySQLConnectionString());
            await authService.UnlinkTelegramAsync(UserSession.UserId);
            await LoadMyProfileTabAsync();
        }
    }
}
