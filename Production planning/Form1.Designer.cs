using System.Windows.Forms;

namespace Production_planning
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }


        #region Код, автоматически созданный конструктором форм Windows

        public class MyListView : System.Windows.Forms.ListView
        {
            public MyListView()
            {
                DoubleBuffered = true;
            }
        }

        class DoubleBufferedDataGridView : DataGridView
        {
            protected override bool DoubleBuffered { get => true; }
        }

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle76 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle77 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle78 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle79 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle80 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle81 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle82 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle83 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle84 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle85 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle86 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle87 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle88 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle89 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle90 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle91 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle92 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle93 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle94 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle95 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle96 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle73 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle74 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle75 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.materialTabControl1 = new MaterialSkin.Controls.MaterialTabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.dataGridPlanning = new Production_planning.Form1.DoubleBufferedDataGridView();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.planComboBoxYear = new MaterialSkin.Controls.MaterialComboBox();
            this.planComboBoxMonth = new MaterialSkin.Controls.MaterialComboBox();
            this.planComboBoxAreas = new MaterialSkin.Controls.MaterialComboBox();
            this.materialButton2 = new MaterialSkin.Controls.MaterialButton();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.workPlanAreaComboBox = new MaterialSkin.Controls.MaterialComboBox();
            this.workPlanEquipComboBox = new MaterialSkin.Controls.MaterialComboBox();
            this.materialButton1 = new MaterialSkin.Controls.MaterialButton();
            this.dataGridViewPlan = new Production_planning.Form1.DoubleBufferedDataGridView();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel24 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel25 = new System.Windows.Forms.TableLayoutPanel();
            this.comboBoxAbsenceYear = new MaterialSkin.Controls.MaterialComboBox();
            this.comboBoxAbsenceMonth = new MaterialSkin.Controls.MaterialComboBox();
            this.buttonAbsenceCurrentMonth = new MaterialSkin.Controls.MaterialButton();
            this.buttonAbsenceNew = new MaterialSkin.Controls.MaterialButton();
            this.buttonAbsenceDelete = new MaterialSkin.Controls.MaterialButton();
            this.tableLayoutPanel26 = new System.Windows.Forms.TableLayoutPanel();
            this.gridViewAbsence = new Production_planning.Form1.DoubleBufferedDataGridView();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel19 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel30 = new System.Windows.Forms.TableLayoutPanel();
            this.comboBoxUserPosition = new MaterialSkin.Controls.MaterialComboBox();
            this.listBoxUsers = new MaterialSkin.Controls.MaterialListBox();
            this.tableLayoutPanel31 = new System.Windows.Forms.TableLayoutPanel();
            this.materialButtonUserViewFullCard = new MaterialSkin.Controls.MaterialButton();
            this.buttonUserAbsenceAdd = new MaterialSkin.Controls.MaterialButton();
            this.materialButtonUserAdd = new MaterialSkin.Controls.MaterialButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel23 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel20 = new System.Windows.Forms.TableLayoutPanel();
            this.textBoxUserPatronymic = new MaterialSkin.Controls.MaterialTextBox();
            this.textBoxUserFirstName = new MaterialSkin.Controls.MaterialTextBox();
            this.textBoxUserLastName = new MaterialSkin.Controls.MaterialTextBox();
            this.textBoxUserContactPhone = new MaterialSkin.Controls.MaterialTextBox();
            this.textBoxUserStatus = new MaterialSkin.Controls.MaterialTextBox();
            this.textBoxUserPosition = new MaterialSkin.Controls.MaterialTextBox();
            this.textBoxUserAssigmentArea = new MaterialSkin.Controls.MaterialTextBox();
            this.textBoxUserAssigmentEquip = new MaterialSkin.Controls.MaterialTextBox();
            this.textBoxUserSchedule = new MaterialSkin.Controls.MaterialTextBox();
            this.tableLayoutPanel32 = new System.Windows.Forms.TableLayoutPanel();
            this.gridEmployeeCalendar = new Production_planning.Form1.DoubleBufferedDataGridView();
            this.labelEmployeeCalendar = new System.Windows.Forms.Label();
            this.gridEmployeeOverrides = new Production_planning.Form1.DoubleBufferedDataGridView();
            this.tableLayoutPanel33 = new System.Windows.Forms.TableLayoutPanel();
            this.btnEmployeeCalendarPreview = new MaterialSkin.Controls.MaterialButton();
            this.btnEmployeeCalendarNext = new MaterialSkin.Controls.MaterialButton();
            this.btnEmployeeCalendarCurrent = new MaterialSkin.Controls.MaterialButton();
            this.tableLayoutPanel34 = new System.Windows.Forms.TableLayoutPanel();
            this.btnToggleOverrideStatus = new MaterialSkin.Controls.MaterialButton();
            this.btnToggleOverrideAdd = new MaterialSkin.Controls.MaterialButton();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
            this.materialLabel1 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel2 = new MaterialSkin.Controls.MaterialLabel();
            this.listBoxAreas = new MaterialSkin.Controls.MaterialListBox();
            this.tableLayoutPanel15 = new System.Windows.Forms.TableLayoutPanel();
            this.buttonAreaMoveDown = new MaterialSkin.Controls.MaterialButton();
            this.buttonAreaMoveUp = new MaterialSkin.Controls.MaterialButton();
            this.buttonAreaDelete = new MaterialSkin.Controls.MaterialButton();
            this.buttonAreaEdit = new MaterialSkin.Controls.MaterialButton();
            this.buttonAreaAdd = new MaterialSkin.Controls.MaterialButton();
            this.tableLayoutPanel16 = new System.Windows.Forms.TableLayoutPanel();
            this.buttonEquipMoveDown = new MaterialSkin.Controls.MaterialButton();
            this.buttonEquipMoveUp = new MaterialSkin.Controls.MaterialButton();
            this.buttonEquipDelete = new MaterialSkin.Controls.MaterialButton();
            this.buttonEquipEdit = new MaterialSkin.Controls.MaterialButton();
            this.buttonEquipAdd = new MaterialSkin.Controls.MaterialButton();
            this.listViewEquips = new MaterialSkin.Controls.MaterialListView();
            this.columnHeader11 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader12 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader15 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader16 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel22 = new System.Windows.Forms.TableLayoutPanel();
            this.materialTabControl2 = new MaterialSkin.Controls.MaterialTabControl();
            this.tabPageShiftSchedule = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel8 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel9 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel10 = new System.Windows.Forms.TableLayoutPanel();
            this.buttonShiftEdit = new MaterialSkin.Controls.MaterialButton();
            this.buttonShiftAdd = new MaterialSkin.Controls.MaterialButton();
            this.buttonShiftDelete = new MaterialSkin.Controls.MaterialButton();
            this.listViewShiftsDef = new MaterialSkin.Controls.MaterialListView();
            this.ColumnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ColumnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ColumnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ColumnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ColumnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.materialLabel3 = new MaterialSkin.Controls.MaterialLabel();
            this.tableLayoutPanel11 = new System.Windows.Forms.TableLayoutPanel();
            this.materialLabel6 = new MaterialSkin.Controls.MaterialLabel();
            this.tableLayoutPanel12 = new System.Windows.Forms.TableLayoutPanel();
            this.buttonTemplateDelete = new MaterialSkin.Controls.MaterialButton();
            this.buttonTemplateEdit = new MaterialSkin.Controls.MaterialButton();
            this.buttonTemplateAdd = new MaterialSkin.Controls.MaterialButton();
            this.listViewShiftCycle = new MaterialSkin.Controls.MaterialListView();
            this.columnHeader21 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader22 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader23 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader24 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tableLayoutPanel13 = new System.Windows.Forms.TableLayoutPanel();
            this.materialLabel7 = new MaterialSkin.Controls.MaterialLabel();
            this.tableLayoutPanel14 = new System.Windows.Forms.TableLayoutPanel();
            this.buttonBrigadeDelete = new MaterialSkin.Controls.MaterialButton();
            this.buttonBrigadeEdit = new MaterialSkin.Controls.MaterialButton();
            this.buttonBrigadeAdd = new MaterialSkin.Controls.MaterialButton();
            this.listViewShiftTemplate = new MaterialSkin.Controls.MaterialListView();
            this.columnHeader31 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader32 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader33 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader34 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPageAbsenceType = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel17 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel18 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel21 = new System.Windows.Forms.TableLayoutPanel();
            this.materialButtonAbsencesTypeAdd = new MaterialSkin.Controls.MaterialButton();
            this.materialButtonAbsencesTypeEdit = new MaterialSkin.Controls.MaterialButton();
            this.materialButtonAbsencesTypeDeactivate = new MaterialSkin.Controls.MaterialButton();
            this.materialButtonAbsencesTypeDelete = new MaterialSkin.Controls.MaterialButton();
            this.materialSwitchAbsencesTypeShowAll = new MaterialSkin.Controls.MaterialSwitch();
            this.dataGridViewAbsences = new Production_planning.Form1.DoubleBufferedDataGridView();
            this.tabPagePositions = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel27 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel28 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel29 = new System.Windows.Forms.TableLayoutPanel();
            this.materialButtonPositionAdd = new MaterialSkin.Controls.MaterialButton();
            this.materialButtonPositionEdit = new MaterialSkin.Controls.MaterialButton();
            this.materialButtonPositionDeactivate = new MaterialSkin.Controls.MaterialButton();
            this.materialButtonPositionDelete = new MaterialSkin.Controls.MaterialButton();
            this.materialSwitchShowAllPositions = new MaterialSkin.Controls.MaterialSwitch();
            this.dataGridViewPositions = new Production_planning.Form1.DoubleBufferedDataGridView();
            this.tabPageContact = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel35 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel36 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel37 = new System.Windows.Forms.TableLayoutPanel();
            this.materialButtonContactAdd = new MaterialSkin.Controls.MaterialButton();
            this.materialButtonContactEdit = new MaterialSkin.Controls.MaterialButton();
            this.materialButtonContactDeactivate = new MaterialSkin.Controls.MaterialButton();
            this.materialButtonContactDelete = new MaterialSkin.Controls.MaterialButton();
            this.materialSwitchConatct = new MaterialSkin.Controls.MaterialSwitch();
            this.dataGridViewContact = new Production_planning.Form1.DoubleBufferedDataGridView();
            this.tabPageViewPage = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel41 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel42 = new System.Windows.Forms.TableLayoutPanel();
            this.gridTabPermissions = new Production_planning.Form1.DoubleBufferedDataGridView();
            this.materialTabSelector1 = new MaterialSkin.Controls.MaterialTabSelector();
            this.tabPage7 = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel38 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel39 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel40 = new System.Windows.Forms.TableLayoutPanel();
            this.btnApproveUser = new MaterialSkin.Controls.MaterialButton();
            this.btnToggleBlockUser = new MaterialSkin.Controls.MaterialButton();
            this.btnResetUserPassword = new MaterialSkin.Controls.MaterialButton();
            this.btnDeleteUser = new MaterialSkin.Controls.MaterialButton();
            this.gridUsersModeration = new Production_planning.Form1.DoubleBufferedDataGridView();
            this.tabPage8 = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel43 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel44 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel45 = new System.Windows.Forms.TableLayoutPanel();
            this.btnApproveDrafts = new MaterialSkin.Controls.MaterialButton();
            this.btnRejectDrafts = new MaterialSkin.Controls.MaterialButton();
            this.btnRefreshDrafts = new MaterialSkin.Controls.MaterialButton();
            this.materialButton6 = new MaterialSkin.Controls.MaterialButton();
            this.gridDrafts = new Production_planning.Form1.DoubleBufferedDataGridView();
            this.tabPage9 = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel46 = new System.Windows.Forms.TableLayoutPanel();
            this.gridMyUpcomingShifts = new Production_planning.Form1.DoubleBufferedDataGridView();
            this.tableLayoutPanel47 = new System.Windows.Forms.TableLayoutPanel();
            this.imageList = new System.Windows.Forms.ImageList(this.components);
            this.btnAuthAction = new MaterialSkin.Controls.MaterialButton();
            this.btnLogout = new MaterialSkin.Controls.MaterialButton();
            this.materialCheckbox1 = new MaterialSkin.Controls.MaterialCheckbox();
            this.materialCheckbox2 = new MaterialSkin.Controls.MaterialCheckbox();
            this.materialCheckbox3 = new MaterialSkin.Controls.MaterialCheckbox();
            this.materialCheckbox4 = new MaterialSkin.Controls.MaterialCheckbox();
            this.materialCheckbox5 = new MaterialSkin.Controls.MaterialCheckbox();
            this.materialCheckbox6 = new MaterialSkin.Controls.MaterialCheckbox();
            this.materialCheckbox7 = new MaterialSkin.Controls.MaterialCheckbox();
            this.materialCheckbox8 = new MaterialSkin.Controls.MaterialCheckbox();
            this.materialCheckbox9 = new MaterialSkin.Controls.MaterialCheckbox();
            this.labelCurrentUser = new System.Windows.Forms.Label();
            this.lblProfileLogin = new MaterialSkin.Controls.MaterialLabel();
            this.lblProfileRole = new MaterialSkin.Controls.MaterialLabel();
            this.tableLayoutPanel48 = new System.Windows.Forms.TableLayoutPanel();
            this.comboBoxProfileEmployee = new MaterialSkin.Controls.MaterialComboBox();
            this.btnSaveProfileEmployee = new MaterialSkin.Controls.MaterialButton();
            this.btnProfileChangePassword = new MaterialSkin.Controls.MaterialButton();
            this.lblProfileTelegramStatus = new MaterialSkin.Controls.MaterialLabel();
            this.tableLayoutPanel49 = new System.Windows.Forms.TableLayoutPanel();
            this.btnGenerateTelegramCode = new MaterialSkin.Controls.MaterialButton();
            this.btnUnlinkTelegram = new MaterialSkin.Controls.MaterialButton();
            this.materialTabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridPlanning)).BeginInit();
            this.tableLayoutPanel2.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPlan)).BeginInit();
            this.tabPage3.SuspendLayout();
            this.tableLayoutPanel24.SuspendLayout();
            this.tableLayoutPanel25.SuspendLayout();
            this.tableLayoutPanel26.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewAbsence)).BeginInit();
            this.tabPage4.SuspendLayout();
            this.tableLayoutPanel19.SuspendLayout();
            this.tableLayoutPanel30.SuspendLayout();
            this.tableLayoutPanel31.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel23.SuspendLayout();
            this.tableLayoutPanel20.SuspendLayout();
            this.tableLayoutPanel32.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridEmployeeCalendar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridEmployeeOverrides)).BeginInit();
            this.tableLayoutPanel33.SuspendLayout();
            this.tableLayoutPanel34.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.tableLayoutPanel15.SuspendLayout();
            this.tableLayoutPanel16.SuspendLayout();
            this.tabPage6.SuspendLayout();
            this.tableLayoutPanel22.SuspendLayout();
            this.materialTabControl2.SuspendLayout();
            this.tabPageShiftSchedule.SuspendLayout();
            this.tableLayoutPanel8.SuspendLayout();
            this.tableLayoutPanel9.SuspendLayout();
            this.tableLayoutPanel10.SuspendLayout();
            this.tableLayoutPanel11.SuspendLayout();
            this.tableLayoutPanel12.SuspendLayout();
            this.tableLayoutPanel13.SuspendLayout();
            this.tableLayoutPanel14.SuspendLayout();
            this.tabPageAbsenceType.SuspendLayout();
            this.tableLayoutPanel17.SuspendLayout();
            this.tableLayoutPanel18.SuspendLayout();
            this.tableLayoutPanel21.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAbsences)).BeginInit();
            this.tabPagePositions.SuspendLayout();
            this.tableLayoutPanel27.SuspendLayout();
            this.tableLayoutPanel28.SuspendLayout();
            this.tableLayoutPanel29.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPositions)).BeginInit();
            this.tabPageContact.SuspendLayout();
            this.tableLayoutPanel35.SuspendLayout();
            this.tableLayoutPanel36.SuspendLayout();
            this.tableLayoutPanel37.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewContact)).BeginInit();
            this.tabPageViewPage.SuspendLayout();
            this.tableLayoutPanel41.SuspendLayout();
            this.tableLayoutPanel42.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridTabPermissions)).BeginInit();
            this.tabPage7.SuspendLayout();
            this.tableLayoutPanel38.SuspendLayout();
            this.tableLayoutPanel39.SuspendLayout();
            this.tableLayoutPanel40.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridUsersModeration)).BeginInit();
            this.tabPage8.SuspendLayout();
            this.tableLayoutPanel43.SuspendLayout();
            this.tableLayoutPanel44.SuspendLayout();
            this.tableLayoutPanel45.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDrafts)).BeginInit();
            this.tabPage9.SuspendLayout();
            this.tableLayoutPanel46.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMyUpcomingShifts)).BeginInit();
            this.tableLayoutPanel47.SuspendLayout();
            this.tableLayoutPanel48.SuspendLayout();
            this.tableLayoutPanel49.SuspendLayout();
            this.SuspendLayout();
            // 
            // materialTabControl1
            // 
            this.materialTabControl1.Controls.Add(this.tabPage1);
            this.materialTabControl1.Controls.Add(this.tabPage2);
            this.materialTabControl1.Controls.Add(this.tabPage3);
            this.materialTabControl1.Controls.Add(this.tabPage4);
            this.materialTabControl1.Controls.Add(this.tabPage5);
            this.materialTabControl1.Controls.Add(this.tabPage6);
            this.materialTabControl1.Controls.Add(this.tabPage7);
            this.materialTabControl1.Controls.Add(this.tabPage8);
            this.materialTabControl1.Controls.Add(this.tabPage9);
            this.materialTabControl1.Depth = 0;
            this.materialTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialTabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.materialTabControl1.ImageList = this.imageList;
            this.materialTabControl1.Location = new System.Drawing.Point(3, 88);
            this.materialTabControl1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialTabControl1.Multiline = true;
            this.materialTabControl1.Name = "materialTabControl1";
            this.materialTabControl1.SelectedIndex = 0;
            this.materialTabControl1.Size = new System.Drawing.Size(1274, 689);
            this.materialTabControl1.TabIndex = 0;
            this.materialTabControl1.SelectedIndexChanged += new System.EventHandler(this.materialTabControl1_SelectedIndexChangedAsync);
            this.materialTabControl1.Selecting += new System.Windows.Forms.TabControlCancelEventHandler(this.materialTabControl1_Selecting);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.tableLayoutPanel1);
            this.tabPage1.ImageKey = "free-icon-subtitles-3916608.png";
            this.tabPage1.Location = new System.Drawing.Point(4, 39);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1266, 646);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Расстановка персонала";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.dataGridPlanning, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1260, 640);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // dataGridPlanning
            // 
            this.dataGridPlanning.AllowUserToAddRows = false;
            this.dataGridPlanning.AllowUserToDeleteRows = false;
            dataGridViewCellStyle76.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dataGridPlanning.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle76;
            this.dataGridPlanning.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            this.dataGridPlanning.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dataGridPlanning.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle77.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle77.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle77.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle77.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle77.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle77.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle77.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridPlanning.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle77;
            this.dataGridPlanning.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridPlanning.ColumnHeadersVisible = false;
            this.dataGridPlanning.Cursor = System.Windows.Forms.Cursors.Hand;
            dataGridViewCellStyle78.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle78.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle78.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle78.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle78.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle78.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle78.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridPlanning.DefaultCellStyle = dataGridViewCellStyle78;
            this.dataGridPlanning.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridPlanning.Location = new System.Drawing.Point(3, 63);
            this.dataGridPlanning.MultiSelect = false;
            this.dataGridPlanning.Name = "dataGridPlanning";
            this.dataGridPlanning.ReadOnly = true;
            this.dataGridPlanning.RowHeadersVisible = false;
            this.dataGridPlanning.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dataGridPlanning.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridPlanning.Size = new System.Drawing.Size(1254, 574);
            this.dataGridPlanning.TabIndex = 2;
            this.dataGridPlanning.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridPlanning_CellContentClick);
            this.dataGridPlanning.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridPlanning_CellDoubleClick);
            this.dataGridPlanning.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridPlanning_CellMouseDown);
            this.dataGridPlanning.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dataGridPlanning_CellPainting);
            this.dataGridPlanning.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dataGridPlanning_RowPostPaint);
            this.dataGridPlanning.SelectionChanged += new System.EventHandler(this.dataGridPlanning_SelectionChanged);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 5;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 450F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Controls.Add(this.planComboBoxYear, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.planComboBoxMonth, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.planComboBoxAreas, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.materialButton2, 3, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1254, 54);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // planComboBoxYear
            // 
            this.planComboBoxYear.AutoResize = false;
            this.planComboBoxYear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.planComboBoxYear.Depth = 0;
            this.planComboBoxYear.Dock = System.Windows.Forms.DockStyle.Fill;
            this.planComboBoxYear.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.planComboBoxYear.DropDownHeight = 174;
            this.planComboBoxYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.planComboBoxYear.DropDownWidth = 121;
            this.planComboBoxYear.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.planComboBoxYear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.planComboBoxYear.FormattingEnabled = true;
            this.planComboBoxYear.IntegralHeight = false;
            this.planComboBoxYear.ItemHeight = 43;
            this.planComboBoxYear.Location = new System.Drawing.Point(3, 3);
            this.planComboBoxYear.MaxDropDownItems = 4;
            this.planComboBoxYear.MouseState = MaterialSkin.MouseState.OUT;
            this.planComboBoxYear.Name = "planComboBoxYear";
            this.planComboBoxYear.Size = new System.Drawing.Size(174, 49);
            this.planComboBoxYear.StartIndex = 0;
            this.planComboBoxYear.TabIndex = 0;
            this.planComboBoxYear.SelectedIndexChanged += new System.EventHandler(this.planComboBoxYear_SelectedIndexChanged);
            // 
            // planComboBoxMonth
            // 
            this.planComboBoxMonth.AutoResize = false;
            this.planComboBoxMonth.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.planComboBoxMonth.Depth = 0;
            this.planComboBoxMonth.Dock = System.Windows.Forms.DockStyle.Fill;
            this.planComboBoxMonth.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.planComboBoxMonth.DropDownHeight = 174;
            this.planComboBoxMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.planComboBoxMonth.DropDownWidth = 121;
            this.planComboBoxMonth.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.planComboBoxMonth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.planComboBoxMonth.FormattingEnabled = true;
            this.planComboBoxMonth.IntegralHeight = false;
            this.planComboBoxMonth.ItemHeight = 43;
            this.planComboBoxMonth.Items.AddRange(new object[] {
            "Январь",
            "Февраль",
            "Март",
            "Апрель",
            "Май",
            "Июнь",
            "Июль",
            "Август",
            "Сентябрь",
            "Октябрь",
            "Ноябрь",
            "Декабрь"});
            this.planComboBoxMonth.Location = new System.Drawing.Point(183, 3);
            this.planComboBoxMonth.MaxDropDownItems = 4;
            this.planComboBoxMonth.MouseState = MaterialSkin.MouseState.OUT;
            this.planComboBoxMonth.Name = "planComboBoxMonth";
            this.planComboBoxMonth.Size = new System.Drawing.Size(174, 49);
            this.planComboBoxMonth.StartIndex = 0;
            this.planComboBoxMonth.TabIndex = 1;
            this.planComboBoxMonth.SelectedIndexChanged += new System.EventHandler(this.planComboBoxMonth_SelectedIndexChanged);
            // 
            // planComboBoxAreas
            // 
            this.planComboBoxAreas.AutoResize = false;
            this.planComboBoxAreas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.planComboBoxAreas.Depth = 0;
            this.planComboBoxAreas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.planComboBoxAreas.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.planComboBoxAreas.DropDownHeight = 432;
            this.planComboBoxAreas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.planComboBoxAreas.DropDownWidth = 121;
            this.planComboBoxAreas.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.planComboBoxAreas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.planComboBoxAreas.FormattingEnabled = true;
            this.planComboBoxAreas.Hint = "Участок...";
            this.planComboBoxAreas.IntegralHeight = false;
            this.planComboBoxAreas.ItemHeight = 43;
            this.planComboBoxAreas.Location = new System.Drawing.Point(363, 3);
            this.planComboBoxAreas.MaxDropDownItems = 10;
            this.planComboBoxAreas.MouseState = MaterialSkin.MouseState.OUT;
            this.planComboBoxAreas.Name = "planComboBoxAreas";
            this.planComboBoxAreas.Size = new System.Drawing.Size(444, 49);
            this.planComboBoxAreas.StartIndex = 0;
            this.planComboBoxAreas.TabIndex = 2;
            this.planComboBoxAreas.SelectedIndexChanged += new System.EventHandler(this.planComboBoxAreas_SelectedIndexChanged);
            // 
            // materialButton2
            // 
            this.materialButton2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButton2.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButton2.Depth = 0;
            this.materialButton2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialButton2.HighEmphasis = true;
            this.materialButton2.Icon = null;
            this.materialButton2.Location = new System.Drawing.Point(814, 6);
            this.materialButton2.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButton2.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButton2.Name = "materialButton2";
            this.materialButton2.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButton2.Size = new System.Drawing.Size(172, 43);
            this.materialButton2.TabIndex = 3;
            this.materialButton2.Text = "Обновить";
            this.materialButton2.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButton2.UseAccentColor = false;
            this.materialButton2.UseVisualStyleBackColor = true;
            this.materialButton2.Click += new System.EventHandler(this.materialButton2_ClickAsync);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.tableLayoutPanel3);
            this.tabPage2.ImageKey = "free-icon-form-3914182.png";
            this.tabPage2.Location = new System.Drawing.Point(4, 39);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(1266, 646);
            this.tabPage2.TabIndex = 5;
            this.tabPage2.Text = "План работы";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Controls.Add(this.tableLayoutPanel4, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.dataGridViewPlan, 0, 1);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 2;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(1266, 646);
            this.tableLayoutPanel3.TabIndex = 0;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 4;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 400F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 400F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel4.Controls.Add(this.workPlanAreaComboBox, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.workPlanEquipComboBox, 1, 0);
            this.tableLayoutPanel4.Controls.Add(this.materialButton1, 2, 0);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 1;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(1260, 54);
            this.tableLayoutPanel4.TabIndex = 0;
            // 
            // workPlanAreaComboBox
            // 
            this.workPlanAreaComboBox.AutoResize = false;
            this.workPlanAreaComboBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.workPlanAreaComboBox.Depth = 0;
            this.workPlanAreaComboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.workPlanAreaComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.workPlanAreaComboBox.DropDownHeight = 174;
            this.workPlanAreaComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.workPlanAreaComboBox.DropDownWidth = 121;
            this.workPlanAreaComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.workPlanAreaComboBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.workPlanAreaComboBox.FormattingEnabled = true;
            this.workPlanAreaComboBox.Hint = "Участок";
            this.workPlanAreaComboBox.IntegralHeight = false;
            this.workPlanAreaComboBox.ItemHeight = 43;
            this.workPlanAreaComboBox.Location = new System.Drawing.Point(3, 3);
            this.workPlanAreaComboBox.MaxDropDownItems = 4;
            this.workPlanAreaComboBox.MouseState = MaterialSkin.MouseState.OUT;
            this.workPlanAreaComboBox.Name = "workPlanAreaComboBox";
            this.workPlanAreaComboBox.Size = new System.Drawing.Size(394, 49);
            this.workPlanAreaComboBox.StartIndex = 0;
            this.workPlanAreaComboBox.TabIndex = 1;
            this.workPlanAreaComboBox.SelectedIndexChanged += new System.EventHandler(this.workPlanAreaComboBox_SelectedIndexChanged);
            // 
            // workPlanEquipComboBox
            // 
            this.workPlanEquipComboBox.AutoResize = false;
            this.workPlanEquipComboBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.workPlanEquipComboBox.Depth = 0;
            this.workPlanEquipComboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.workPlanEquipComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.workPlanEquipComboBox.DropDownHeight = 174;
            this.workPlanEquipComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.workPlanEquipComboBox.DropDownWidth = 121;
            this.workPlanEquipComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.workPlanEquipComboBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.workPlanEquipComboBox.FormattingEnabled = true;
            this.workPlanEquipComboBox.Hint = "Оборудование";
            this.workPlanEquipComboBox.IntegralHeight = false;
            this.workPlanEquipComboBox.ItemHeight = 43;
            this.workPlanEquipComboBox.Location = new System.Drawing.Point(403, 3);
            this.workPlanEquipComboBox.MaxDropDownItems = 4;
            this.workPlanEquipComboBox.MouseState = MaterialSkin.MouseState.OUT;
            this.workPlanEquipComboBox.Name = "workPlanEquipComboBox";
            this.workPlanEquipComboBox.Size = new System.Drawing.Size(394, 49);
            this.workPlanEquipComboBox.StartIndex = 0;
            this.workPlanEquipComboBox.TabIndex = 2;
            this.workPlanEquipComboBox.SelectedIndexChanged += new System.EventHandler(this.workPlanEquipComboBox_SelectedIndexChanged);
            // 
            // materialButton1
            // 
            this.materialButton1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButton1.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButton1.Depth = 0;
            this.materialButton1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialButton1.HighEmphasis = true;
            this.materialButton1.Icon = null;
            this.materialButton1.Location = new System.Drawing.Point(804, 6);
            this.materialButton1.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButton1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButton1.Name = "materialButton1";
            this.materialButton1.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButton1.Size = new System.Drawing.Size(172, 42);
            this.materialButton1.TabIndex = 0;
            this.materialButton1.Text = "Обновить";
            this.materialButton1.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButton1.UseAccentColor = false;
            this.materialButton1.UseVisualStyleBackColor = true;
            this.materialButton1.Click += new System.EventHandler(this.materialButton1_Click);
            // 
            // dataGridViewPlan
            // 
            this.dataGridViewPlan.AllowUserToAddRows = false;
            this.dataGridViewPlan.AllowUserToDeleteRows = false;
            this.dataGridViewPlan.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dataGridViewPlan.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle79.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle79.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle79.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle79.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle79.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle79.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle79.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewPlan.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle79;
            this.dataGridViewPlan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPlan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dataGridViewPlan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewPlan.Location = new System.Drawing.Point(3, 63);
            this.dataGridViewPlan.MultiSelect = false;
            this.dataGridViewPlan.Name = "dataGridViewPlan";
            this.dataGridViewPlan.ReadOnly = true;
            this.dataGridViewPlan.RowHeadersVisible = false;
            this.dataGridViewPlan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewPlan.Size = new System.Drawing.Size(1260, 580);
            this.dataGridViewPlan.TabIndex = 1;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.tableLayoutPanel24);
            this.tabPage3.ImageKey = "free-icon-user-delete-3914336.png";
            this.tabPage3.Location = new System.Drawing.Point(4, 39);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(1266, 646);
            this.tabPage3.TabIndex = 10;
            this.tabPage3.Text = "Отсутствия";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel24
            // 
            this.tableLayoutPanel24.ColumnCount = 1;
            this.tableLayoutPanel24.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel24.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel24.Controls.Add(this.tableLayoutPanel25, 0, 0);
            this.tableLayoutPanel24.Controls.Add(this.tableLayoutPanel26, 0, 1);
            this.tableLayoutPanel24.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel24.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel24.Name = "tableLayoutPanel24";
            this.tableLayoutPanel24.RowCount = 3;
            this.tableLayoutPanel24.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel24.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel24.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel24.Size = new System.Drawing.Size(1266, 646);
            this.tableLayoutPanel24.TabIndex = 0;
            // 
            // tableLayoutPanel25
            // 
            this.tableLayoutPanel25.ColumnCount = 7;
            this.tableLayoutPanel25.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tableLayoutPanel25.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tableLayoutPanel25.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tableLayoutPanel25.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel25.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tableLayoutPanel25.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel25.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel25.Controls.Add(this.comboBoxAbsenceYear, 0, 0);
            this.tableLayoutPanel25.Controls.Add(this.comboBoxAbsenceMonth, 1, 0);
            this.tableLayoutPanel25.Controls.Add(this.buttonAbsenceCurrentMonth, 2, 0);
            this.tableLayoutPanel25.Controls.Add(this.buttonAbsenceNew, 4, 0);
            this.tableLayoutPanel25.Controls.Add(this.buttonAbsenceDelete, 5, 0);
            this.tableLayoutPanel25.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel25.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel25.Name = "tableLayoutPanel25";
            this.tableLayoutPanel25.RowCount = 1;
            this.tableLayoutPanel25.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel25.Size = new System.Drawing.Size(1260, 54);
            this.tableLayoutPanel25.TabIndex = 0;
            // 
            // comboBoxAbsenceYear
            // 
            this.comboBoxAbsenceYear.AutoResize = false;
            this.comboBoxAbsenceYear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.comboBoxAbsenceYear.Depth = 0;
            this.comboBoxAbsenceYear.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboBoxAbsenceYear.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.comboBoxAbsenceYear.DropDownHeight = 174;
            this.comboBoxAbsenceYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxAbsenceYear.DropDownWidth = 121;
            this.comboBoxAbsenceYear.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.comboBoxAbsenceYear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.comboBoxAbsenceYear.FormattingEnabled = true;
            this.comboBoxAbsenceYear.IntegralHeight = false;
            this.comboBoxAbsenceYear.ItemHeight = 43;
            this.comboBoxAbsenceYear.Location = new System.Drawing.Point(3, 3);
            this.comboBoxAbsenceYear.MaxDropDownItems = 4;
            this.comboBoxAbsenceYear.MouseState = MaterialSkin.MouseState.OUT;
            this.comboBoxAbsenceYear.Name = "comboBoxAbsenceYear";
            this.comboBoxAbsenceYear.Size = new System.Drawing.Size(174, 49);
            this.comboBoxAbsenceYear.StartIndex = 0;
            this.comboBoxAbsenceYear.TabIndex = 0;
            this.comboBoxAbsenceYear.SelectedIndexChanged += new System.EventHandler(this.comboBoxAbsenceYear_SelectedIndexChanged);
            // 
            // comboBoxAbsenceMonth
            // 
            this.comboBoxAbsenceMonth.AutoResize = false;
            this.comboBoxAbsenceMonth.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.comboBoxAbsenceMonth.Depth = 0;
            this.comboBoxAbsenceMonth.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboBoxAbsenceMonth.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.comboBoxAbsenceMonth.DropDownHeight = 174;
            this.comboBoxAbsenceMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxAbsenceMonth.DropDownWidth = 121;
            this.comboBoxAbsenceMonth.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.comboBoxAbsenceMonth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.comboBoxAbsenceMonth.FormattingEnabled = true;
            this.comboBoxAbsenceMonth.IntegralHeight = false;
            this.comboBoxAbsenceMonth.ItemHeight = 43;
            this.comboBoxAbsenceMonth.Items.AddRange(new object[] {
            "Январь",
            "Февраль",
            "Март",
            "Апрель",
            "Май",
            "Июнь",
            "Июль",
            "Август",
            "Сентябрь",
            "Октябрь",
            "Ноябрь",
            "Декабрь"});
            this.comboBoxAbsenceMonth.Location = new System.Drawing.Point(183, 3);
            this.comboBoxAbsenceMonth.MaxDropDownItems = 4;
            this.comboBoxAbsenceMonth.MouseState = MaterialSkin.MouseState.OUT;
            this.comboBoxAbsenceMonth.Name = "comboBoxAbsenceMonth";
            this.comboBoxAbsenceMonth.Size = new System.Drawing.Size(174, 49);
            this.comboBoxAbsenceMonth.StartIndex = 0;
            this.comboBoxAbsenceMonth.TabIndex = 1;
            this.comboBoxAbsenceMonth.SelectedIndexChanged += new System.EventHandler(this.comboBoxAbsenceMonth_SelectedIndexChanged);
            // 
            // buttonAbsenceCurrentMonth
            // 
            this.buttonAbsenceCurrentMonth.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonAbsenceCurrentMonth.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.buttonAbsenceCurrentMonth.Depth = 0;
            this.buttonAbsenceCurrentMonth.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonAbsenceCurrentMonth.HighEmphasis = true;
            this.buttonAbsenceCurrentMonth.Icon = null;
            this.buttonAbsenceCurrentMonth.Location = new System.Drawing.Point(364, 6);
            this.buttonAbsenceCurrentMonth.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonAbsenceCurrentMonth.MouseState = MaterialSkin.MouseState.HOVER;
            this.buttonAbsenceCurrentMonth.Name = "buttonAbsenceCurrentMonth";
            this.buttonAbsenceCurrentMonth.NoAccentTextColor = System.Drawing.Color.Empty;
            this.buttonAbsenceCurrentMonth.Size = new System.Drawing.Size(172, 42);
            this.buttonAbsenceCurrentMonth.TabIndex = 2;
            this.buttonAbsenceCurrentMonth.Text = "Текущий месяц";
            this.buttonAbsenceCurrentMonth.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.buttonAbsenceCurrentMonth.UseAccentColor = false;
            this.buttonAbsenceCurrentMonth.UseVisualStyleBackColor = true;
            this.buttonAbsenceCurrentMonth.Click += new System.EventHandler(this.buttonAbsenceCurrentMonth_Click);
            // 
            // buttonAbsenceNew
            // 
            this.buttonAbsenceNew.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonAbsenceNew.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.buttonAbsenceNew.Depth = 0;
            this.buttonAbsenceNew.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonAbsenceNew.HighEmphasis = true;
            this.buttonAbsenceNew.Icon = null;
            this.buttonAbsenceNew.Location = new System.Drawing.Point(594, 6);
            this.buttonAbsenceNew.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonAbsenceNew.MouseState = MaterialSkin.MouseState.HOVER;
            this.buttonAbsenceNew.Name = "buttonAbsenceNew";
            this.buttonAbsenceNew.NoAccentTextColor = System.Drawing.Color.Empty;
            this.buttonAbsenceNew.Size = new System.Drawing.Size(172, 42);
            this.buttonAbsenceNew.TabIndex = 3;
            this.buttonAbsenceNew.Text = "Добавить";
            this.buttonAbsenceNew.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.buttonAbsenceNew.UseAccentColor = false;
            this.buttonAbsenceNew.UseVisualStyleBackColor = true;
            this.buttonAbsenceNew.Click += new System.EventHandler(this.buttonAbsenceNew_Click);
            // 
            // buttonAbsenceDelete
            // 
            this.buttonAbsenceDelete.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonAbsenceDelete.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.buttonAbsenceDelete.Depth = 0;
            this.buttonAbsenceDelete.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonAbsenceDelete.Enabled = false;
            this.buttonAbsenceDelete.HighEmphasis = true;
            this.buttonAbsenceDelete.Icon = null;
            this.buttonAbsenceDelete.Location = new System.Drawing.Point(774, 6);
            this.buttonAbsenceDelete.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonAbsenceDelete.MouseState = MaterialSkin.MouseState.HOVER;
            this.buttonAbsenceDelete.Name = "buttonAbsenceDelete";
            this.buttonAbsenceDelete.NoAccentTextColor = System.Drawing.Color.Empty;
            this.buttonAbsenceDelete.Size = new System.Drawing.Size(42, 42);
            this.buttonAbsenceDelete.TabIndex = 4;
            this.buttonAbsenceDelete.Text = "🗑";
            this.buttonAbsenceDelete.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.buttonAbsenceDelete.UseAccentColor = true;
            this.buttonAbsenceDelete.UseVisualStyleBackColor = true;
            this.buttonAbsenceDelete.Click += new System.EventHandler(this.buttonAbsenceDelete_Click);
            // 
            // tableLayoutPanel26
            // 
            this.tableLayoutPanel26.ColumnCount = 1;
            this.tableLayoutPanel26.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel26.Controls.Add(this.gridViewAbsence, 0, 1);
            this.tableLayoutPanel26.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel26.Location = new System.Drawing.Point(3, 63);
            this.tableLayoutPanel26.Name = "tableLayoutPanel26";
            this.tableLayoutPanel26.RowCount = 2;
            this.tableLayoutPanel26.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel26.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel26.Size = new System.Drawing.Size(1260, 520);
            this.tableLayoutPanel26.TabIndex = 1;
            // 
            // gridViewAbsence
            // 
            this.gridViewAbsence.AllowUserToAddRows = false;
            this.gridViewAbsence.AllowUserToDeleteRows = false;
            this.gridViewAbsence.AllowUserToResizeColumns = false;
            this.gridViewAbsence.AllowUserToResizeRows = false;
            dataGridViewCellStyle80.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.gridViewAbsence.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle80;
            this.gridViewAbsence.BackgroundColor = System.Drawing.SystemColors.Control;
            this.gridViewAbsence.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle81.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle81.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle81.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle81.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle81.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle81.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle81.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridViewAbsence.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle81;
            this.gridViewAbsence.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridViewAbsence.ColumnHeadersVisible = false;
            this.gridViewAbsence.Cursor = System.Windows.Forms.Cursors.Hand;
            this.gridViewAbsence.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridViewAbsence.Location = new System.Drawing.Point(3, 8);
            this.gridViewAbsence.MultiSelect = false;
            this.gridViewAbsence.Name = "gridViewAbsence";
            this.gridViewAbsence.ReadOnly = true;
            this.gridViewAbsence.RowHeadersVisible = false;
            this.gridViewAbsence.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.gridViewAbsence.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridViewAbsence.Size = new System.Drawing.Size(1254, 509);
            this.gridViewAbsence.TabIndex = 3;
            this.gridViewAbsence.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridPlanning_CellDoubleClick);
            this.gridViewAbsence.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.gridViewAbsence_CellMouseDown);
            this.gridViewAbsence.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.gridViewAbsence_CellPainting);
            this.gridViewAbsence.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gridViewAbsence_RowPostPaint);
            this.gridViewAbsence.SelectionChanged += new System.EventHandler(this.gridViewAbsence_SelectionChanged);
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.tableLayoutPanel19);
            this.tabPage4.ImageKey = "free-icon-user-3917688.png";
            this.tabPage4.Location = new System.Drawing.Point(4, 39);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(1266, 646);
            this.tabPage4.TabIndex = 6;
            this.tabPage4.Text = "Сотрудники";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel19
            // 
            this.tableLayoutPanel19.ColumnCount = 3;
            this.tableLayoutPanel19.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24F));
            this.tableLayoutPanel19.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel19.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 76F));
            this.tableLayoutPanel19.Controls.Add(this.tableLayoutPanel30, 0, 0);
            this.tableLayoutPanel19.Controls.Add(this.panel1, 2, 0);
            this.tableLayoutPanel19.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel19.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel19.Name = "tableLayoutPanel19";
            this.tableLayoutPanel19.RowCount = 2;
            this.tableLayoutPanel19.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel19.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel19.Size = new System.Drawing.Size(1260, 640);
            this.tableLayoutPanel19.TabIndex = 0;
            // 
            // tableLayoutPanel30
            // 
            this.tableLayoutPanel30.ColumnCount = 1;
            this.tableLayoutPanel30.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel30.Controls.Add(this.comboBoxUserPosition, 0, 0);
            this.tableLayoutPanel30.Controls.Add(this.listBoxUsers, 0, 2);
            this.tableLayoutPanel30.Controls.Add(this.tableLayoutPanel31, 0, 1);
            this.tableLayoutPanel30.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel30.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel30.Name = "tableLayoutPanel30";
            this.tableLayoutPanel30.RowCount = 3;
            this.tableLayoutPanel30.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel30.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.tableLayoutPanel30.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel30.Size = new System.Drawing.Size(295, 614);
            this.tableLayoutPanel30.TabIndex = 3;
            // 
            // comboBoxUserPosition
            // 
            this.comboBoxUserPosition.AutoResize = false;
            this.comboBoxUserPosition.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.comboBoxUserPosition.Depth = 0;
            this.comboBoxUserPosition.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboBoxUserPosition.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.comboBoxUserPosition.DropDownHeight = 260;
            this.comboBoxUserPosition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxUserPosition.DropDownWidth = 121;
            this.comboBoxUserPosition.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.comboBoxUserPosition.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.comboBoxUserPosition.FormattingEnabled = true;
            this.comboBoxUserPosition.Hint = "Должности";
            this.comboBoxUserPosition.IntegralHeight = false;
            this.comboBoxUserPosition.ItemHeight = 43;
            this.comboBoxUserPosition.Location = new System.Drawing.Point(3, 3);
            this.comboBoxUserPosition.MaxDropDownItems = 6;
            this.comboBoxUserPosition.MouseState = MaterialSkin.MouseState.OUT;
            this.comboBoxUserPosition.Name = "comboBoxUserPosition";
            this.comboBoxUserPosition.Size = new System.Drawing.Size(289, 49);
            this.comboBoxUserPosition.StartIndex = 0;
            this.comboBoxUserPosition.TabIndex = 3;
            this.comboBoxUserPosition.SelectedIndexChanged += new System.EventHandler(this.comboBoxUserPosition_SelectedIndexChanged);
            // 
            // listBoxUsers
            // 
            this.listBoxUsers.BackColor = System.Drawing.Color.White;
            this.listBoxUsers.BorderColor = System.Drawing.Color.LightGray;
            this.listBoxUsers.Depth = 0;
            this.listBoxUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBoxUsers.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.listBoxUsers.Location = new System.Drawing.Point(3, 108);
            this.listBoxUsers.MouseState = MaterialSkin.MouseState.HOVER;
            this.listBoxUsers.Name = "listBoxUsers";
            this.listBoxUsers.SelectedIndex = -1;
            this.listBoxUsers.SelectedItem = null;
            this.listBoxUsers.ShowScrollBar = true;
            this.listBoxUsers.Size = new System.Drawing.Size(289, 503);
            this.listBoxUsers.TabIndex = 0;
            this.listBoxUsers.SelectedIndexChanged += new MaterialSkin.Controls.MaterialListBox.SelectedIndexChangedEventHandler(this.listBoxUsers_SelectedIndexChanged);
            this.listBoxUsers.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.listBoxUsers_MouseDoubleClick);
            // 
            // tableLayoutPanel31
            // 
            this.tableLayoutPanel31.ColumnCount = 5;
            this.tableLayoutPanel31.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel31.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel31.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel31.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel31.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel31.Controls.Add(this.materialButtonUserViewFullCard, 1, 0);
            this.tableLayoutPanel31.Controls.Add(this.buttonUserAbsenceAdd, 3, 0);
            this.tableLayoutPanel31.Controls.Add(this.materialButtonUserAdd, 0, 0);
            this.tableLayoutPanel31.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel31.Location = new System.Drawing.Point(3, 53);
            this.tableLayoutPanel31.Name = "tableLayoutPanel31";
            this.tableLayoutPanel31.RowCount = 1;
            this.tableLayoutPanel31.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel31.Size = new System.Drawing.Size(289, 49);
            this.tableLayoutPanel31.TabIndex = 4;
            // 
            // materialButtonUserViewFullCard
            // 
            this.materialButtonUserViewFullCard.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButtonUserViewFullCard.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButtonUserViewFullCard.Depth = 0;
            this.materialButtonUserViewFullCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialButtonUserViewFullCard.Enabled = false;
            this.materialButtonUserViewFullCard.HighEmphasis = true;
            this.materialButtonUserViewFullCard.Icon = null;
            this.materialButtonUserViewFullCard.Location = new System.Drawing.Point(54, 6);
            this.materialButtonUserViewFullCard.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButtonUserViewFullCard.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButtonUserViewFullCard.Name = "materialButtonUserViewFullCard";
            this.materialButtonUserViewFullCard.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButtonUserViewFullCard.Size = new System.Drawing.Size(42, 37);
            this.materialButtonUserViewFullCard.TabIndex = 12;
            this.materialButtonUserViewFullCard.Text = "📝";
            this.materialButtonUserViewFullCard.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButtonUserViewFullCard.UseAccentColor = false;
            this.materialButtonUserViewFullCard.UseVisualStyleBackColor = true;
            this.materialButtonUserViewFullCard.Click += new System.EventHandler(this.materialButtonUserViewFullCard_Click);
            // 
            // buttonUserAbsenceAdd
            // 
            this.buttonUserAbsenceAdd.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonUserAbsenceAdd.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.buttonUserAbsenceAdd.Depth = 0;
            this.buttonUserAbsenceAdd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonUserAbsenceAdd.Enabled = false;
            this.buttonUserAbsenceAdd.HighEmphasis = true;
            this.buttonUserAbsenceAdd.Icon = null;
            this.buttonUserAbsenceAdd.Location = new System.Drawing.Point(154, 6);
            this.buttonUserAbsenceAdd.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonUserAbsenceAdd.MouseState = MaterialSkin.MouseState.HOVER;
            this.buttonUserAbsenceAdd.Name = "buttonUserAbsenceAdd";
            this.buttonUserAbsenceAdd.NoAccentTextColor = System.Drawing.Color.Empty;
            this.buttonUserAbsenceAdd.Size = new System.Drawing.Size(42, 37);
            this.buttonUserAbsenceAdd.TabIndex = 12;
            this.buttonUserAbsenceAdd.Text = "⏸️";
            this.buttonUserAbsenceAdd.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.buttonUserAbsenceAdd.UseAccentColor = false;
            this.buttonUserAbsenceAdd.UseVisualStyleBackColor = true;
            this.buttonUserAbsenceAdd.Click += new System.EventHandler(this.buttonUserAbsenceAdd_Click);
            // 
            // materialButtonUserAdd
            // 
            this.materialButtonUserAdd.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButtonUserAdd.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButtonUserAdd.Depth = 0;
            this.materialButtonUserAdd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialButtonUserAdd.HighEmphasis = true;
            this.materialButtonUserAdd.Icon = null;
            this.materialButtonUserAdd.Location = new System.Drawing.Point(4, 6);
            this.materialButtonUserAdd.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButtonUserAdd.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButtonUserAdd.Name = "materialButtonUserAdd";
            this.materialButtonUserAdd.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButtonUserAdd.Size = new System.Drawing.Size(42, 37);
            this.materialButtonUserAdd.TabIndex = 13;
            this.materialButtonUserAdd.Text = "➕";
            this.materialButtonUserAdd.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButtonUserAdd.UseAccentColor = false;
            this.materialButtonUserAdd.UseVisualStyleBackColor = true;
            this.materialButtonUserAdd.Click += new System.EventHandler(this.materialButtonUserAdd_Click);
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.tableLayoutPanel23);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(309, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(948, 614);
            this.panel1.TabIndex = 4;
            // 
            // tableLayoutPanel23
            // 
            this.tableLayoutPanel23.ColumnCount = 2;
            this.tableLayoutPanel23.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tableLayoutPanel23.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tableLayoutPanel23.Controls.Add(this.tableLayoutPanel20, 0, 1);
            this.tableLayoutPanel23.Controls.Add(this.tableLayoutPanel32, 1, 1);
            this.tableLayoutPanel23.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel23.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel23.Name = "tableLayoutPanel23";
            this.tableLayoutPanel23.RowCount = 2;
            this.tableLayoutPanel23.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 0F));
            this.tableLayoutPanel23.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel23.Size = new System.Drawing.Size(948, 614);
            this.tableLayoutPanel23.TabIndex = 0;
            // 
            // tableLayoutPanel20
            // 
            this.tableLayoutPanel20.ColumnCount = 1;
            this.tableLayoutPanel20.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel20.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel20.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel20.Controls.Add(this.textBoxUserPatronymic, 0, 2);
            this.tableLayoutPanel20.Controls.Add(this.textBoxUserFirstName, 0, 1);
            this.tableLayoutPanel20.Controls.Add(this.textBoxUserLastName, 0, 0);
            this.tableLayoutPanel20.Controls.Add(this.textBoxUserContactPhone, 0, 4);
            this.tableLayoutPanel20.Controls.Add(this.textBoxUserStatus, 0, 5);
            this.tableLayoutPanel20.Controls.Add(this.textBoxUserPosition, 0, 6);
            this.tableLayoutPanel20.Controls.Add(this.textBoxUserAssigmentArea, 0, 7);
            this.tableLayoutPanel20.Controls.Add(this.textBoxUserAssigmentEquip, 0, 8);
            this.tableLayoutPanel20.Controls.Add(this.textBoxUserSchedule, 0, 9);
            this.tableLayoutPanel20.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel20.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel20.Name = "tableLayoutPanel20";
            this.tableLayoutPanel20.RowCount = 12;
            this.tableLayoutPanel20.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel20.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel20.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel20.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel20.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel20.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel20.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel20.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel20.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel20.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel20.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel20.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel20.Size = new System.Drawing.Size(325, 608);
            this.tableLayoutPanel20.TabIndex = 1;
            // 
            // textBoxUserPatronymic
            // 
            this.textBoxUserPatronymic.AnimateReadOnly = true;
            this.textBoxUserPatronymic.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxUserPatronymic.Depth = 0;
            this.textBoxUserPatronymic.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxUserPatronymic.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.textBoxUserPatronymic.Hint = "Отчество";
            this.textBoxUserPatronymic.LeadingIcon = null;
            this.textBoxUserPatronymic.Location = new System.Drawing.Point(3, 103);
            this.textBoxUserPatronymic.MaxLength = 50;
            this.textBoxUserPatronymic.MouseState = MaterialSkin.MouseState.OUT;
            this.textBoxUserPatronymic.Multiline = false;
            this.textBoxUserPatronymic.Name = "textBoxUserPatronymic";
            this.textBoxUserPatronymic.ReadOnly = true;
            this.textBoxUserPatronymic.Size = new System.Drawing.Size(319, 50);
            this.textBoxUserPatronymic.TabIndex = 3;
            this.textBoxUserPatronymic.Text = "";
            this.textBoxUserPatronymic.TrailingIcon = null;
            // 
            // textBoxUserFirstName
            // 
            this.textBoxUserFirstName.AnimateReadOnly = true;
            this.textBoxUserFirstName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxUserFirstName.Depth = 0;
            this.textBoxUserFirstName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxUserFirstName.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.textBoxUserFirstName.Hint = "Имя";
            this.textBoxUserFirstName.LeadingIcon = null;
            this.textBoxUserFirstName.Location = new System.Drawing.Point(3, 53);
            this.textBoxUserFirstName.MaxLength = 50;
            this.textBoxUserFirstName.MouseState = MaterialSkin.MouseState.OUT;
            this.textBoxUserFirstName.Multiline = false;
            this.textBoxUserFirstName.Name = "textBoxUserFirstName";
            this.textBoxUserFirstName.ReadOnly = true;
            this.textBoxUserFirstName.Size = new System.Drawing.Size(319, 50);
            this.textBoxUserFirstName.TabIndex = 2;
            this.textBoxUserFirstName.Text = "";
            this.textBoxUserFirstName.TrailingIcon = null;
            // 
            // textBoxUserLastName
            // 
            this.textBoxUserLastName.AnimateReadOnly = true;
            this.textBoxUserLastName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxUserLastName.Depth = 0;
            this.textBoxUserLastName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxUserLastName.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.textBoxUserLastName.Hint = "Фамилия";
            this.textBoxUserLastName.LeadingIcon = null;
            this.textBoxUserLastName.Location = new System.Drawing.Point(3, 3);
            this.textBoxUserLastName.MaxLength = 50;
            this.textBoxUserLastName.MouseState = MaterialSkin.MouseState.OUT;
            this.textBoxUserLastName.Multiline = false;
            this.textBoxUserLastName.Name = "textBoxUserLastName";
            this.textBoxUserLastName.ReadOnly = true;
            this.textBoxUserLastName.Size = new System.Drawing.Size(319, 50);
            this.textBoxUserLastName.TabIndex = 1;
            this.textBoxUserLastName.Text = "";
            this.textBoxUserLastName.TrailingIcon = null;
            // 
            // textBoxUserContactPhone
            // 
            this.textBoxUserContactPhone.AnimateReadOnly = true;
            this.textBoxUserContactPhone.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxUserContactPhone.Depth = 0;
            this.textBoxUserContactPhone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxUserContactPhone.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.textBoxUserContactPhone.Hint = "Контактный телефон";
            this.textBoxUserContactPhone.LeadingIcon = null;
            this.textBoxUserContactPhone.Location = new System.Drawing.Point(3, 203);
            this.textBoxUserContactPhone.MaxLength = 50;
            this.textBoxUserContactPhone.MouseState = MaterialSkin.MouseState.OUT;
            this.textBoxUserContactPhone.Multiline = false;
            this.textBoxUserContactPhone.Name = "textBoxUserContactPhone";
            this.textBoxUserContactPhone.ReadOnly = true;
            this.textBoxUserContactPhone.Size = new System.Drawing.Size(319, 50);
            this.textBoxUserContactPhone.TabIndex = 6;
            this.textBoxUserContactPhone.Text = "";
            this.textBoxUserContactPhone.TrailingIcon = null;
            // 
            // textBoxUserStatus
            // 
            this.textBoxUserStatus.AnimateReadOnly = true;
            this.textBoxUserStatus.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxUserStatus.Depth = 0;
            this.textBoxUserStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxUserStatus.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.textBoxUserStatus.Hint = "Статус";
            this.textBoxUserStatus.LeadingIcon = null;
            this.textBoxUserStatus.Location = new System.Drawing.Point(3, 253);
            this.textBoxUserStatus.MaxLength = 50;
            this.textBoxUserStatus.MouseState = MaterialSkin.MouseState.OUT;
            this.textBoxUserStatus.Multiline = false;
            this.textBoxUserStatus.Name = "textBoxUserStatus";
            this.textBoxUserStatus.ReadOnly = true;
            this.textBoxUserStatus.Size = new System.Drawing.Size(319, 50);
            this.textBoxUserStatus.TabIndex = 7;
            this.textBoxUserStatus.Text = "";
            this.textBoxUserStatus.TrailingIcon = null;
            // 
            // textBoxUserPosition
            // 
            this.textBoxUserPosition.AnimateReadOnly = true;
            this.textBoxUserPosition.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxUserPosition.Depth = 0;
            this.textBoxUserPosition.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxUserPosition.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.textBoxUserPosition.Hint = "Занимаемая должность";
            this.textBoxUserPosition.LeadingIcon = null;
            this.textBoxUserPosition.Location = new System.Drawing.Point(3, 303);
            this.textBoxUserPosition.MaxLength = 50;
            this.textBoxUserPosition.MouseState = MaterialSkin.MouseState.OUT;
            this.textBoxUserPosition.Multiline = false;
            this.textBoxUserPosition.Name = "textBoxUserPosition";
            this.textBoxUserPosition.ReadOnly = true;
            this.textBoxUserPosition.Size = new System.Drawing.Size(319, 50);
            this.textBoxUserPosition.TabIndex = 8;
            this.textBoxUserPosition.Text = "";
            this.textBoxUserPosition.TrailingIcon = null;
            // 
            // textBoxUserAssigmentArea
            // 
            this.textBoxUserAssigmentArea.AnimateReadOnly = true;
            this.textBoxUserAssigmentArea.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxUserAssigmentArea.Depth = 0;
            this.textBoxUserAssigmentArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxUserAssigmentArea.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.textBoxUserAssigmentArea.Hint = "Рабочий участок";
            this.textBoxUserAssigmentArea.LeadingIcon = null;
            this.textBoxUserAssigmentArea.Location = new System.Drawing.Point(3, 353);
            this.textBoxUserAssigmentArea.MaxLength = 50;
            this.textBoxUserAssigmentArea.MouseState = MaterialSkin.MouseState.OUT;
            this.textBoxUserAssigmentArea.Multiline = false;
            this.textBoxUserAssigmentArea.Name = "textBoxUserAssigmentArea";
            this.textBoxUserAssigmentArea.ReadOnly = true;
            this.textBoxUserAssigmentArea.Size = new System.Drawing.Size(319, 50);
            this.textBoxUserAssigmentArea.TabIndex = 9;
            this.textBoxUserAssigmentArea.Text = "";
            this.textBoxUserAssigmentArea.TrailingIcon = null;
            // 
            // textBoxUserAssigmentEquip
            // 
            this.textBoxUserAssigmentEquip.AnimateReadOnly = true;
            this.textBoxUserAssigmentEquip.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxUserAssigmentEquip.Depth = 0;
            this.textBoxUserAssigmentEquip.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxUserAssigmentEquip.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.textBoxUserAssigmentEquip.Hint = "Рабочее место";
            this.textBoxUserAssigmentEquip.LeadingIcon = null;
            this.textBoxUserAssigmentEquip.Location = new System.Drawing.Point(3, 403);
            this.textBoxUserAssigmentEquip.MaxLength = 50;
            this.textBoxUserAssigmentEquip.MouseState = MaterialSkin.MouseState.OUT;
            this.textBoxUserAssigmentEquip.Multiline = false;
            this.textBoxUserAssigmentEquip.Name = "textBoxUserAssigmentEquip";
            this.textBoxUserAssigmentEquip.ReadOnly = true;
            this.textBoxUserAssigmentEquip.Size = new System.Drawing.Size(319, 50);
            this.textBoxUserAssigmentEquip.TabIndex = 10;
            this.textBoxUserAssigmentEquip.Text = "";
            this.textBoxUserAssigmentEquip.TrailingIcon = null;
            // 
            // textBoxUserSchedule
            // 
            this.textBoxUserSchedule.AnimateReadOnly = true;
            this.textBoxUserSchedule.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxUserSchedule.Depth = 0;
            this.textBoxUserSchedule.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxUserSchedule.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.textBoxUserSchedule.Hint = "Рабочий график";
            this.textBoxUserSchedule.LeadingIcon = null;
            this.textBoxUserSchedule.Location = new System.Drawing.Point(3, 453);
            this.textBoxUserSchedule.MaxLength = 50;
            this.textBoxUserSchedule.MouseState = MaterialSkin.MouseState.OUT;
            this.textBoxUserSchedule.Multiline = false;
            this.textBoxUserSchedule.Name = "textBoxUserSchedule";
            this.textBoxUserSchedule.ReadOnly = true;
            this.textBoxUserSchedule.Size = new System.Drawing.Size(319, 50);
            this.textBoxUserSchedule.TabIndex = 11;
            this.textBoxUserSchedule.Text = "";
            this.textBoxUserSchedule.TrailingIcon = null;
            // 
            // tableLayoutPanel32
            // 
            this.tableLayoutPanel32.ColumnCount = 1;
            this.tableLayoutPanel32.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel32.Controls.Add(this.gridEmployeeCalendar, 0, 2);
            this.tableLayoutPanel32.Controls.Add(this.labelEmployeeCalendar, 0, 0);
            this.tableLayoutPanel32.Controls.Add(this.gridEmployeeOverrides, 0, 4);
            this.tableLayoutPanel32.Controls.Add(this.tableLayoutPanel33, 0, 1);
            this.tableLayoutPanel32.Controls.Add(this.tableLayoutPanel34, 0, 3);
            this.tableLayoutPanel32.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel32.Location = new System.Drawing.Point(334, 3);
            this.tableLayoutPanel32.Name = "tableLayoutPanel32";
            this.tableLayoutPanel32.RowCount = 5;
            this.tableLayoutPanel32.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel32.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 49F));
            this.tableLayoutPanel32.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel32.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 49F));
            this.tableLayoutPanel32.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel32.Size = new System.Drawing.Size(611, 608);
            this.tableLayoutPanel32.TabIndex = 13;
            // 
            // gridEmployeeCalendar
            // 
            this.gridEmployeeCalendar.AllowUserToAddRows = false;
            this.gridEmployeeCalendar.AllowUserToDeleteRows = false;
            dataGridViewCellStyle82.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.gridEmployeeCalendar.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle82;
            this.gridEmployeeCalendar.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            this.gridEmployeeCalendar.BackgroundColor = System.Drawing.SystemColors.Control;
            this.gridEmployeeCalendar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle83.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle83.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle83.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle83.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle83.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle83.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle83.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridEmployeeCalendar.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle83;
            this.gridEmployeeCalendar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridEmployeeCalendar.ColumnHeadersVisible = false;
            this.gridEmployeeCalendar.Cursor = System.Windows.Forms.Cursors.Hand;
            dataGridViewCellStyle84.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle84.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle84.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle84.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle84.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle84.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle84.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridEmployeeCalendar.DefaultCellStyle = dataGridViewCellStyle84;
            this.gridEmployeeCalendar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridEmployeeCalendar.Location = new System.Drawing.Point(3, 77);
            this.gridEmployeeCalendar.MultiSelect = false;
            this.gridEmployeeCalendar.Name = "gridEmployeeCalendar";
            this.gridEmployeeCalendar.ReadOnly = true;
            this.gridEmployeeCalendar.RowHeadersVisible = false;
            this.gridEmployeeCalendar.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridEmployeeCalendar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.gridEmployeeCalendar.Size = new System.Drawing.Size(605, 236);
            this.gridEmployeeCalendar.TabIndex = 3;
            this.gridEmployeeCalendar.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.gridEmployeeCalendar_CellMouseDown);
            this.gridEmployeeCalendar.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.gridEmployeeCalendar_CellPainting);
            this.gridEmployeeCalendar.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gridEmployeeCalendar_RowPostPaint);
            this.gridEmployeeCalendar.SelectionChanged += new System.EventHandler(this.gridEmployeeCalendar_SelectionChanged);
            // 
            // labelEmployeeCalendar
            // 
            this.labelEmployeeCalendar.AutoSize = true;
            this.labelEmployeeCalendar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelEmployeeCalendar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelEmployeeCalendar.Location = new System.Drawing.Point(3, 0);
            this.labelEmployeeCalendar.Name = "labelEmployeeCalendar";
            this.labelEmployeeCalendar.Size = new System.Drawing.Size(605, 25);
            this.labelEmployeeCalendar.TabIndex = 4;
            this.labelEmployeeCalendar.Text = "Месяц Год";
            this.labelEmployeeCalendar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gridEmployeeOverrides
            // 
            this.gridEmployeeOverrides.AllowUserToAddRows = false;
            this.gridEmployeeOverrides.AllowUserToDeleteRows = false;
            dataGridViewCellStyle85.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.gridEmployeeOverrides.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle85;
            this.gridEmployeeOverrides.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            this.gridEmployeeOverrides.BackgroundColor = System.Drawing.SystemColors.Control;
            this.gridEmployeeOverrides.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle86.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle86.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle86.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle86.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle86.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle86.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle86.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridEmployeeOverrides.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle86;
            this.gridEmployeeOverrides.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridEmployeeOverrides.ColumnHeadersVisible = false;
            this.gridEmployeeOverrides.Cursor = System.Windows.Forms.Cursors.Hand;
            dataGridViewCellStyle87.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle87.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle87.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle87.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle87.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle87.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle87.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridEmployeeOverrides.DefaultCellStyle = dataGridViewCellStyle87;
            this.gridEmployeeOverrides.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridEmployeeOverrides.Location = new System.Drawing.Point(3, 368);
            this.gridEmployeeOverrides.MultiSelect = false;
            this.gridEmployeeOverrides.Name = "gridEmployeeOverrides";
            this.gridEmployeeOverrides.ReadOnly = true;
            this.gridEmployeeOverrides.RowHeadersVisible = false;
            this.gridEmployeeOverrides.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridEmployeeOverrides.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.gridEmployeeOverrides.Size = new System.Drawing.Size(605, 237);
            this.gridEmployeeOverrides.TabIndex = 5;
            this.gridEmployeeOverrides.SelectionChanged += new System.EventHandler(this.gridEmployeeOverrides_SelectionChanged);
            // 
            // tableLayoutPanel33
            // 
            this.tableLayoutPanel33.ColumnCount = 3;
            this.tableLayoutPanel33.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel33.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel33.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel33.Controls.Add(this.btnEmployeeCalendarPreview, 0, 0);
            this.tableLayoutPanel33.Controls.Add(this.btnEmployeeCalendarNext, 2, 0);
            this.tableLayoutPanel33.Controls.Add(this.btnEmployeeCalendarCurrent, 1, 0);
            this.tableLayoutPanel33.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel33.Location = new System.Drawing.Point(3, 28);
            this.tableLayoutPanel33.Name = "tableLayoutPanel33";
            this.tableLayoutPanel33.RowCount = 1;
            this.tableLayoutPanel33.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel33.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 43F));
            this.tableLayoutPanel33.Size = new System.Drawing.Size(605, 43);
            this.tableLayoutPanel33.TabIndex = 6;
            // 
            // btnEmployeeCalendarPreview
            // 
            this.btnEmployeeCalendarPreview.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnEmployeeCalendarPreview.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnEmployeeCalendarPreview.Depth = 0;
            this.btnEmployeeCalendarPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEmployeeCalendarPreview.Enabled = false;
            this.btnEmployeeCalendarPreview.HighEmphasis = true;
            this.btnEmployeeCalendarPreview.Icon = null;
            this.btnEmployeeCalendarPreview.Location = new System.Drawing.Point(4, 6);
            this.btnEmployeeCalendarPreview.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnEmployeeCalendarPreview.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnEmployeeCalendarPreview.Name = "btnEmployeeCalendarPreview";
            this.btnEmployeeCalendarPreview.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnEmployeeCalendarPreview.Size = new System.Drawing.Size(193, 31);
            this.btnEmployeeCalendarPreview.TabIndex = 0;
            this.btnEmployeeCalendarPreview.Text = "<<<";
            this.btnEmployeeCalendarPreview.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnEmployeeCalendarPreview.UseAccentColor = false;
            this.btnEmployeeCalendarPreview.UseVisualStyleBackColor = true;
            this.btnEmployeeCalendarPreview.Click += new System.EventHandler(this.btnEmployeeCalendarPreview_Click);
            // 
            // btnEmployeeCalendarNext
            // 
            this.btnEmployeeCalendarNext.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnEmployeeCalendarNext.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnEmployeeCalendarNext.Depth = 0;
            this.btnEmployeeCalendarNext.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEmployeeCalendarNext.Enabled = false;
            this.btnEmployeeCalendarNext.HighEmphasis = true;
            this.btnEmployeeCalendarNext.Icon = null;
            this.btnEmployeeCalendarNext.Location = new System.Drawing.Point(406, 6);
            this.btnEmployeeCalendarNext.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnEmployeeCalendarNext.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnEmployeeCalendarNext.Name = "btnEmployeeCalendarNext";
            this.btnEmployeeCalendarNext.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnEmployeeCalendarNext.Size = new System.Drawing.Size(195, 31);
            this.btnEmployeeCalendarNext.TabIndex = 1;
            this.btnEmployeeCalendarNext.Text = ">>>";
            this.btnEmployeeCalendarNext.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnEmployeeCalendarNext.UseAccentColor = false;
            this.btnEmployeeCalendarNext.UseVisualStyleBackColor = true;
            this.btnEmployeeCalendarNext.Click += new System.EventHandler(this.btnEmployeeCalendarNext_Click);
            // 
            // btnEmployeeCalendarCurrent
            // 
            this.btnEmployeeCalendarCurrent.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnEmployeeCalendarCurrent.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnEmployeeCalendarCurrent.Depth = 0;
            this.btnEmployeeCalendarCurrent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEmployeeCalendarCurrent.Enabled = false;
            this.btnEmployeeCalendarCurrent.HighEmphasis = true;
            this.btnEmployeeCalendarCurrent.Icon = null;
            this.btnEmployeeCalendarCurrent.Location = new System.Drawing.Point(205, 6);
            this.btnEmployeeCalendarCurrent.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnEmployeeCalendarCurrent.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnEmployeeCalendarCurrent.Name = "btnEmployeeCalendarCurrent";
            this.btnEmployeeCalendarCurrent.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnEmployeeCalendarCurrent.Size = new System.Drawing.Size(193, 31);
            this.btnEmployeeCalendarCurrent.TabIndex = 2;
            this.btnEmployeeCalendarCurrent.Text = "||";
            this.btnEmployeeCalendarCurrent.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnEmployeeCalendarCurrent.UseAccentColor = false;
            this.btnEmployeeCalendarCurrent.UseVisualStyleBackColor = true;
            this.btnEmployeeCalendarCurrent.Click += new System.EventHandler(this.btnEmployeeCalendarCurrent_Click);
            // 
            // tableLayoutPanel34
            // 
            this.tableLayoutPanel34.ColumnCount = 2;
            this.tableLayoutPanel34.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel34.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel34.Controls.Add(this.btnToggleOverrideStatus, 1, 0);
            this.tableLayoutPanel34.Controls.Add(this.btnToggleOverrideAdd, 0, 0);
            this.tableLayoutPanel34.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel34.Location = new System.Drawing.Point(3, 319);
            this.tableLayoutPanel34.Name = "tableLayoutPanel34";
            this.tableLayoutPanel34.RowCount = 1;
            this.tableLayoutPanel34.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel34.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 43F));
            this.tableLayoutPanel34.Size = new System.Drawing.Size(605, 43);
            this.tableLayoutPanel34.TabIndex = 7;
            // 
            // btnToggleOverrideStatus
            // 
            this.btnToggleOverrideStatus.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnToggleOverrideStatus.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnToggleOverrideStatus.Depth = 0;
            this.btnToggleOverrideStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnToggleOverrideStatus.HighEmphasis = true;
            this.btnToggleOverrideStatus.Icon = null;
            this.btnToggleOverrideStatus.Location = new System.Drawing.Point(306, 6);
            this.btnToggleOverrideStatus.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnToggleOverrideStatus.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnToggleOverrideStatus.Name = "btnToggleOverrideStatus";
            this.btnToggleOverrideStatus.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnToggleOverrideStatus.Size = new System.Drawing.Size(295, 31);
            this.btnToggleOverrideStatus.TabIndex = 0;
            this.btnToggleOverrideStatus.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnToggleOverrideStatus.UseAccentColor = false;
            this.btnToggleOverrideStatus.UseVisualStyleBackColor = true;
            this.btnToggleOverrideStatus.Click += new System.EventHandler(this.btnToggleOverrideStatus_Click);
            // 
            // btnToggleOverrideAdd
            // 
            this.btnToggleOverrideAdd.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnToggleOverrideAdd.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnToggleOverrideAdd.Depth = 0;
            this.btnToggleOverrideAdd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnToggleOverrideAdd.HighEmphasis = true;
            this.btnToggleOverrideAdd.Icon = null;
            this.btnToggleOverrideAdd.Location = new System.Drawing.Point(4, 6);
            this.btnToggleOverrideAdd.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnToggleOverrideAdd.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnToggleOverrideAdd.Name = "btnToggleOverrideAdd";
            this.btnToggleOverrideAdd.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnToggleOverrideAdd.Size = new System.Drawing.Size(294, 31);
            this.btnToggleOverrideAdd.TabIndex = 1;
            this.btnToggleOverrideAdd.Text = "Добавить назначение";
            this.btnToggleOverrideAdd.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnToggleOverrideAdd.UseAccentColor = false;
            this.btnToggleOverrideAdd.UseVisualStyleBackColor = true;
            this.btnToggleOverrideAdd.Click += new System.EventHandler(this.btnToggleOverrideAdd_Click);
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.tableLayoutPanel5);
            this.tabPage5.ImageKey = "free-icon-database-3914565.png";
            this.tabPage5.Location = new System.Drawing.Point(4, 39);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Size = new System.Drawing.Size(1266, 646);
            this.tabPage5.TabIndex = 7;
            this.tabPage5.Text = "Рабочие места";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.ColumnCount = 4;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tableLayoutPanel5.Controls.Add(this.tableLayoutPanel6, 0, 2);
            this.tableLayoutPanel5.Controls.Add(this.tableLayoutPanel7, 2, 2);
            this.tableLayoutPanel5.Controls.Add(this.materialLabel1, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.materialLabel2, 2, 0);
            this.tableLayoutPanel5.Controls.Add(this.listBoxAreas, 0, 1);
            this.tableLayoutPanel5.Controls.Add(this.tableLayoutPanel15, 1, 1);
            this.tableLayoutPanel5.Controls.Add(this.tableLayoutPanel16, 3, 1);
            this.tableLayoutPanel5.Controls.Add(this.listViewEquips, 2, 1);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 3;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 90F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(1266, 646);
            this.tableLayoutPanel5.TabIndex = 0;
            // 
            // tableLayoutPanel6
            // 
            this.tableLayoutPanel6.ColumnCount = 4;
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel6.Location = new System.Drawing.Point(3, 587);
            this.tableLayoutPanel6.Name = "tableLayoutPanel6";
            this.tableLayoutPanel6.RowCount = 1;
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel6.Size = new System.Drawing.Size(400, 56);
            this.tableLayoutPanel6.TabIndex = 0;
            // 
            // tableLayoutPanel7
            // 
            this.tableLayoutPanel7.ColumnCount = 4;
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel7.Location = new System.Drawing.Point(459, 587);
            this.tableLayoutPanel7.Name = "tableLayoutPanel7";
            this.tableLayoutPanel7.RowCount = 1;
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel7.Size = new System.Drawing.Size(748, 56);
            this.tableLayoutPanel7.TabIndex = 1;
            // 
            // materialLabel1
            // 
            this.materialLabel1.AutoSize = true;
            this.materialLabel1.Depth = 0;
            this.materialLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialLabel1.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel1.Location = new System.Drawing.Point(3, 0);
            this.materialLabel1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel1.Name = "materialLabel1";
            this.materialLabel1.Size = new System.Drawing.Size(400, 30);
            this.materialLabel1.TabIndex = 2;
            this.materialLabel1.Text = "Участки";
            this.materialLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // materialLabel2
            // 
            this.materialLabel2.AutoSize = true;
            this.materialLabel2.Depth = 0;
            this.materialLabel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialLabel2.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel2.Location = new System.Drawing.Point(459, 0);
            this.materialLabel2.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel2.Name = "materialLabel2";
            this.materialLabel2.Size = new System.Drawing.Size(748, 30);
            this.materialLabel2.TabIndex = 3;
            this.materialLabel2.Text = "Рабочее место";
            this.materialLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // listBoxAreas
            // 
            this.listBoxAreas.BackColor = System.Drawing.Color.White;
            this.listBoxAreas.BorderColor = System.Drawing.Color.LightGray;
            this.listBoxAreas.Depth = 0;
            this.listBoxAreas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBoxAreas.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.listBoxAreas.Location = new System.Drawing.Point(3, 33);
            this.listBoxAreas.MouseState = MaterialSkin.MouseState.HOVER;
            this.listBoxAreas.Name = "listBoxAreas";
            this.listBoxAreas.SelectedIndex = -1;
            this.listBoxAreas.SelectedItem = null;
            this.listBoxAreas.Size = new System.Drawing.Size(400, 548);
            this.listBoxAreas.TabIndex = 4;
            this.listBoxAreas.SelectedIndexChanged += new MaterialSkin.Controls.MaterialListBox.SelectedIndexChangedEventHandler(this.listBoxAreas_SelectedIndexChanged);
            // 
            // tableLayoutPanel15
            // 
            this.tableLayoutPanel15.ColumnCount = 1;
            this.tableLayoutPanel15.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel15.Controls.Add(this.buttonAreaMoveDown, 0, 4);
            this.tableLayoutPanel15.Controls.Add(this.buttonAreaMoveUp, 0, 3);
            this.tableLayoutPanel15.Controls.Add(this.buttonAreaDelete, 0, 2);
            this.tableLayoutPanel15.Controls.Add(this.buttonAreaEdit, 0, 1);
            this.tableLayoutPanel15.Controls.Add(this.buttonAreaAdd, 0, 0);
            this.tableLayoutPanel15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel15.Location = new System.Drawing.Point(409, 33);
            this.tableLayoutPanel15.Name = "tableLayoutPanel15";
            this.tableLayoutPanel15.RowCount = 6;
            this.tableLayoutPanel15.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tableLayoutPanel15.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tableLayoutPanel15.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tableLayoutPanel15.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tableLayoutPanel15.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tableLayoutPanel15.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tableLayoutPanel15.Size = new System.Drawing.Size(44, 548);
            this.tableLayoutPanel15.TabIndex = 6;
            // 
            // buttonAreaMoveDown
            // 
            this.buttonAreaMoveDown.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonAreaMoveDown.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.buttonAreaMoveDown.Depth = 0;
            this.buttonAreaMoveDown.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonAreaMoveDown.Enabled = false;
            this.buttonAreaMoveDown.HighEmphasis = true;
            this.buttonAreaMoveDown.Icon = null;
            this.buttonAreaMoveDown.Location = new System.Drawing.Point(4, 190);
            this.buttonAreaMoveDown.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonAreaMoveDown.MouseState = MaterialSkin.MouseState.HOVER;
            this.buttonAreaMoveDown.Name = "buttonAreaMoveDown";
            this.buttonAreaMoveDown.NoAccentTextColor = System.Drawing.Color.Empty;
            this.buttonAreaMoveDown.Size = new System.Drawing.Size(36, 34);
            this.buttonAreaMoveDown.TabIndex = 5;
            this.buttonAreaMoveDown.Text = "↓";
            this.buttonAreaMoveDown.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.buttonAreaMoveDown.UseAccentColor = false;
            this.buttonAreaMoveDown.UseVisualStyleBackColor = true;
            this.buttonAreaMoveDown.Click += new System.EventHandler(this.buttonAreaMoveDown_Click);
            // 
            // buttonAreaMoveUp
            // 
            this.buttonAreaMoveUp.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonAreaMoveUp.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.buttonAreaMoveUp.Depth = 0;
            this.buttonAreaMoveUp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonAreaMoveUp.Enabled = false;
            this.buttonAreaMoveUp.HighEmphasis = true;
            this.buttonAreaMoveUp.Icon = null;
            this.buttonAreaMoveUp.Location = new System.Drawing.Point(4, 144);
            this.buttonAreaMoveUp.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonAreaMoveUp.MouseState = MaterialSkin.MouseState.HOVER;
            this.buttonAreaMoveUp.Name = "buttonAreaMoveUp";
            this.buttonAreaMoveUp.NoAccentTextColor = System.Drawing.Color.Empty;
            this.buttonAreaMoveUp.Size = new System.Drawing.Size(36, 34);
            this.buttonAreaMoveUp.TabIndex = 4;
            this.buttonAreaMoveUp.Text = "↑";
            this.buttonAreaMoveUp.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.buttonAreaMoveUp.UseAccentColor = false;
            this.buttonAreaMoveUp.UseVisualStyleBackColor = true;
            this.buttonAreaMoveUp.Click += new System.EventHandler(this.buttonAreaMoveUp_Click);
            // 
            // buttonAreaDelete
            // 
            this.buttonAreaDelete.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonAreaDelete.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.buttonAreaDelete.Depth = 0;
            this.buttonAreaDelete.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonAreaDelete.Enabled = false;
            this.buttonAreaDelete.HighEmphasis = true;
            this.buttonAreaDelete.Icon = null;
            this.buttonAreaDelete.Location = new System.Drawing.Point(4, 98);
            this.buttonAreaDelete.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonAreaDelete.MouseState = MaterialSkin.MouseState.HOVER;
            this.buttonAreaDelete.Name = "buttonAreaDelete";
            this.buttonAreaDelete.NoAccentTextColor = System.Drawing.Color.Empty;
            this.buttonAreaDelete.Size = new System.Drawing.Size(36, 34);
            this.buttonAreaDelete.TabIndex = 3;
            this.buttonAreaDelete.Text = "❌";
            this.buttonAreaDelete.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.buttonAreaDelete.UseAccentColor = false;
            this.buttonAreaDelete.UseVisualStyleBackColor = true;
            this.buttonAreaDelete.Click += new System.EventHandler(this.buttonAreaDelete_Click);
            // 
            // buttonAreaEdit
            // 
            this.buttonAreaEdit.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonAreaEdit.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.buttonAreaEdit.Depth = 0;
            this.buttonAreaEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonAreaEdit.Enabled = false;
            this.buttonAreaEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonAreaEdit.HighEmphasis = true;
            this.buttonAreaEdit.Icon = null;
            this.buttonAreaEdit.Location = new System.Drawing.Point(4, 52);
            this.buttonAreaEdit.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonAreaEdit.MouseState = MaterialSkin.MouseState.HOVER;
            this.buttonAreaEdit.Name = "buttonAreaEdit";
            this.buttonAreaEdit.NoAccentTextColor = System.Drawing.Color.Empty;
            this.buttonAreaEdit.Size = new System.Drawing.Size(36, 34);
            this.buttonAreaEdit.TabIndex = 2;
            this.buttonAreaEdit.Text = "📝";
            this.buttonAreaEdit.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.buttonAreaEdit.UseAccentColor = false;
            this.buttonAreaEdit.UseVisualStyleBackColor = true;
            this.buttonAreaEdit.Click += new System.EventHandler(this.buttonAreaEdit_Click);
            // 
            // buttonAreaAdd
            // 
            this.buttonAreaAdd.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonAreaAdd.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.buttonAreaAdd.Depth = 0;
            this.buttonAreaAdd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonAreaAdd.HighEmphasis = true;
            this.buttonAreaAdd.Icon = null;
            this.buttonAreaAdd.Location = new System.Drawing.Point(4, 6);
            this.buttonAreaAdd.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonAreaAdd.MouseState = MaterialSkin.MouseState.HOVER;
            this.buttonAreaAdd.Name = "buttonAreaAdd";
            this.buttonAreaAdd.NoAccentTextColor = System.Drawing.Color.Empty;
            this.buttonAreaAdd.Size = new System.Drawing.Size(36, 34);
            this.buttonAreaAdd.TabIndex = 1;
            this.buttonAreaAdd.Text = "➕";
            this.buttonAreaAdd.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.buttonAreaAdd.UseAccentColor = false;
            this.buttonAreaAdd.UseVisualStyleBackColor = true;
            this.buttonAreaAdd.Click += new System.EventHandler(this.buttonAreaAdd_Click);
            // 
            // tableLayoutPanel16
            // 
            this.tableLayoutPanel16.ColumnCount = 1;
            this.tableLayoutPanel16.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel16.Controls.Add(this.buttonEquipMoveDown, 0, 4);
            this.tableLayoutPanel16.Controls.Add(this.buttonEquipMoveUp, 0, 3);
            this.tableLayoutPanel16.Controls.Add(this.buttonEquipDelete, 0, 2);
            this.tableLayoutPanel16.Controls.Add(this.buttonEquipEdit, 0, 1);
            this.tableLayoutPanel16.Controls.Add(this.buttonEquipAdd, 0, 0);
            this.tableLayoutPanel16.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel16.Location = new System.Drawing.Point(1213, 33);
            this.tableLayoutPanel16.Name = "tableLayoutPanel16";
            this.tableLayoutPanel16.RowCount = 6;
            this.tableLayoutPanel16.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tableLayoutPanel16.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tableLayoutPanel16.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tableLayoutPanel16.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tableLayoutPanel16.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tableLayoutPanel16.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tableLayoutPanel16.Size = new System.Drawing.Size(50, 548);
            this.tableLayoutPanel16.TabIndex = 7;
            // 
            // buttonEquipMoveDown
            // 
            this.buttonEquipMoveDown.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonEquipMoveDown.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.buttonEquipMoveDown.Depth = 0;
            this.buttonEquipMoveDown.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonEquipMoveDown.Enabled = false;
            this.buttonEquipMoveDown.HighEmphasis = true;
            this.buttonEquipMoveDown.Icon = null;
            this.buttonEquipMoveDown.Location = new System.Drawing.Point(4, 190);
            this.buttonEquipMoveDown.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonEquipMoveDown.MouseState = MaterialSkin.MouseState.HOVER;
            this.buttonEquipMoveDown.Name = "buttonEquipMoveDown";
            this.buttonEquipMoveDown.NoAccentTextColor = System.Drawing.Color.Empty;
            this.buttonEquipMoveDown.Size = new System.Drawing.Size(42, 34);
            this.buttonEquipMoveDown.TabIndex = 5;
            this.buttonEquipMoveDown.Text = "↓";
            this.buttonEquipMoveDown.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.buttonEquipMoveDown.UseAccentColor = false;
            this.buttonEquipMoveDown.UseVisualStyleBackColor = true;
            this.buttonEquipMoveDown.Click += new System.EventHandler(this.buttonEquipMoveDown_Click);
            // 
            // buttonEquipMoveUp
            // 
            this.buttonEquipMoveUp.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonEquipMoveUp.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.buttonEquipMoveUp.Depth = 0;
            this.buttonEquipMoveUp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonEquipMoveUp.Enabled = false;
            this.buttonEquipMoveUp.HighEmphasis = true;
            this.buttonEquipMoveUp.Icon = null;
            this.buttonEquipMoveUp.Location = new System.Drawing.Point(4, 144);
            this.buttonEquipMoveUp.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonEquipMoveUp.MouseState = MaterialSkin.MouseState.HOVER;
            this.buttonEquipMoveUp.Name = "buttonEquipMoveUp";
            this.buttonEquipMoveUp.NoAccentTextColor = System.Drawing.Color.Empty;
            this.buttonEquipMoveUp.Size = new System.Drawing.Size(42, 34);
            this.buttonEquipMoveUp.TabIndex = 4;
            this.buttonEquipMoveUp.Text = "↑";
            this.buttonEquipMoveUp.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.buttonEquipMoveUp.UseAccentColor = false;
            this.buttonEquipMoveUp.UseVisualStyleBackColor = true;
            this.buttonEquipMoveUp.Click += new System.EventHandler(this.buttonEquipMoveUp_Click);
            // 
            // buttonEquipDelete
            // 
            this.buttonEquipDelete.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonEquipDelete.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.buttonEquipDelete.Depth = 0;
            this.buttonEquipDelete.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonEquipDelete.Enabled = false;
            this.buttonEquipDelete.HighEmphasis = true;
            this.buttonEquipDelete.Icon = null;
            this.buttonEquipDelete.Location = new System.Drawing.Point(4, 98);
            this.buttonEquipDelete.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonEquipDelete.MouseState = MaterialSkin.MouseState.HOVER;
            this.buttonEquipDelete.Name = "buttonEquipDelete";
            this.buttonEquipDelete.NoAccentTextColor = System.Drawing.Color.Empty;
            this.buttonEquipDelete.Size = new System.Drawing.Size(42, 34);
            this.buttonEquipDelete.TabIndex = 3;
            this.buttonEquipDelete.Text = "❌";
            this.buttonEquipDelete.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.buttonEquipDelete.UseAccentColor = false;
            this.buttonEquipDelete.UseVisualStyleBackColor = true;
            this.buttonEquipDelete.Click += new System.EventHandler(this.buttonEquipDelete_Click);
            // 
            // buttonEquipEdit
            // 
            this.buttonEquipEdit.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonEquipEdit.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.buttonEquipEdit.Depth = 0;
            this.buttonEquipEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonEquipEdit.Enabled = false;
            this.buttonEquipEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonEquipEdit.HighEmphasis = true;
            this.buttonEquipEdit.Icon = null;
            this.buttonEquipEdit.Location = new System.Drawing.Point(4, 52);
            this.buttonEquipEdit.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonEquipEdit.MouseState = MaterialSkin.MouseState.HOVER;
            this.buttonEquipEdit.Name = "buttonEquipEdit";
            this.buttonEquipEdit.NoAccentTextColor = System.Drawing.Color.Empty;
            this.buttonEquipEdit.Size = new System.Drawing.Size(42, 34);
            this.buttonEquipEdit.TabIndex = 2;
            this.buttonEquipEdit.Text = "📝";
            this.buttonEquipEdit.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.buttonEquipEdit.UseAccentColor = false;
            this.buttonEquipEdit.UseVisualStyleBackColor = true;
            this.buttonEquipEdit.Click += new System.EventHandler(this.buttonEquipEdit_Click);
            // 
            // buttonEquipAdd
            // 
            this.buttonEquipAdd.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonEquipAdd.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.buttonEquipAdd.Depth = 0;
            this.buttonEquipAdd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonEquipAdd.Enabled = false;
            this.buttonEquipAdd.HighEmphasis = true;
            this.buttonEquipAdd.Icon = null;
            this.buttonEquipAdd.Location = new System.Drawing.Point(4, 6);
            this.buttonEquipAdd.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonEquipAdd.MouseState = MaterialSkin.MouseState.HOVER;
            this.buttonEquipAdd.Name = "buttonEquipAdd";
            this.buttonEquipAdd.NoAccentTextColor = System.Drawing.Color.Empty;
            this.buttonEquipAdd.Size = new System.Drawing.Size(42, 34);
            this.buttonEquipAdd.TabIndex = 1;
            this.buttonEquipAdd.Text = "➕";
            this.buttonEquipAdd.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.buttonEquipAdd.UseAccentColor = false;
            this.buttonEquipAdd.UseVisualStyleBackColor = true;
            this.buttonEquipAdd.Click += new System.EventHandler(this.buttonEquipAdd_Click);
            // 
            // listViewEquips
            // 
            this.listViewEquips.AutoSizeTable = false;
            this.listViewEquips.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.listViewEquips.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listViewEquips.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader11,
            this.columnHeader12,
            this.columnHeader15,
            this.columnHeader16,
            this.columnHeader6});
            this.listViewEquips.Depth = 0;
            this.listViewEquips.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewEquips.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.listViewEquips.FullRowSelect = true;
            this.listViewEquips.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listViewEquips.HideSelection = false;
            this.listViewEquips.Location = new System.Drawing.Point(459, 33);
            this.listViewEquips.MinimumSize = new System.Drawing.Size(200, 100);
            this.listViewEquips.MouseLocation = new System.Drawing.Point(-1, -1);
            this.listViewEquips.MouseState = MaterialSkin.MouseState.OUT;
            this.listViewEquips.MultiSelect = false;
            this.listViewEquips.Name = "listViewEquips";
            this.listViewEquips.OwnerDraw = true;
            this.listViewEquips.Size = new System.Drawing.Size(748, 548);
            this.listViewEquips.TabIndex = 8;
            this.listViewEquips.UseCompatibleStateImageBehavior = false;
            this.listViewEquips.View = System.Windows.Forms.View.Details;
            this.listViewEquips.SelectedIndexChanged += new System.EventHandler(this.listViewEquips_SelectedIndexChanged);
            this.listViewEquips.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.listViewEquips_MouseDoubleClick);
            // 
            // columnHeader11
            // 
            this.columnHeader11.Text = "№";
            this.columnHeader11.Width = 30;
            // 
            // columnHeader12
            // 
            this.columnHeader12.Text = "Название";
            this.columnHeader12.Width = 220;
            // 
            // columnHeader15
            // 
            this.columnHeader15.Text = "График работы";
            this.columnHeader15.Width = 200;
            // 
            // columnHeader16
            // 
            this.columnHeader16.Text = "Тип работы";
            this.columnHeader16.Width = 160;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "Статус";
            this.columnHeader6.Width = 120;
            // 
            // tabPage6
            // 
            this.tabPage6.Controls.Add(this.tableLayoutPanel22);
            this.tabPage6.ImageKey = "free-icon-indent-3917045.png";
            this.tabPage6.Location = new System.Drawing.Point(4, 39);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Size = new System.Drawing.Size(1266, 646);
            this.tabPage6.TabIndex = 8;
            this.tabPage6.Text = "Параметры";
            this.tabPage6.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel22
            // 
            this.tableLayoutPanel22.ColumnCount = 1;
            this.tableLayoutPanel22.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel22.Controls.Add(this.materialTabControl2, 0, 1);
            this.tableLayoutPanel22.Controls.Add(this.materialTabSelector1, 0, 0);
            this.tableLayoutPanel22.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel22.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel22.Name = "tableLayoutPanel22";
            this.tableLayoutPanel22.RowCount = 2;
            this.tableLayoutPanel22.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tableLayoutPanel22.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel22.Size = new System.Drawing.Size(1266, 646);
            this.tableLayoutPanel22.TabIndex = 2;
            // 
            // materialTabControl2
            // 
            this.materialTabControl2.Controls.Add(this.tabPageShiftSchedule);
            this.materialTabControl2.Controls.Add(this.tabPageAbsenceType);
            this.materialTabControl2.Controls.Add(this.tabPagePositions);
            this.materialTabControl2.Controls.Add(this.tabPageContact);
            this.materialTabControl2.Controls.Add(this.tabPageViewPage);
            this.materialTabControl2.Depth = 0;
            this.materialTabControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialTabControl2.Location = new System.Drawing.Point(3, 49);
            this.materialTabControl2.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialTabControl2.Multiline = true;
            this.materialTabControl2.Name = "materialTabControl2";
            this.materialTabControl2.SelectedIndex = 0;
            this.materialTabControl2.ShowToolTips = true;
            this.materialTabControl2.Size = new System.Drawing.Size(1260, 594);
            this.materialTabControl2.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.materialTabControl2.TabIndex = 1;
            this.materialTabControl2.SelectedIndexChanged += new System.EventHandler(this.materialTabControl2_SelectedIndexChanged);
            // 
            // tabPageShiftSchedule
            // 
            this.tabPageShiftSchedule.Controls.Add(this.tableLayoutPanel8);
            this.tabPageShiftSchedule.Location = new System.Drawing.Point(4, 22);
            this.tabPageShiftSchedule.Name = "tabPageShiftSchedule";
            this.tabPageShiftSchedule.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageShiftSchedule.Size = new System.Drawing.Size(1252, 568);
            this.tabPageShiftSchedule.TabIndex = 0;
            this.tabPageShiftSchedule.Text = "График смен";
            this.tabPageShiftSchedule.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel8
            // 
            this.tableLayoutPanel8.ColumnCount = 3;
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel8.Controls.Add(this.tableLayoutPanel9, 1, 0);
            this.tableLayoutPanel8.Controls.Add(this.tableLayoutPanel11, 1, 1);
            this.tableLayoutPanel8.Controls.Add(this.tableLayoutPanel13, 1, 2);
            this.tableLayoutPanel8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel8.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel8.Name = "tableLayoutPanel8";
            this.tableLayoutPanel8.RowCount = 3;
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel8.Size = new System.Drawing.Size(1246, 562);
            this.tableLayoutPanel8.TabIndex = 0;
            // 
            // tableLayoutPanel9
            // 
            this.tableLayoutPanel9.ColumnCount = 2;
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel9.Controls.Add(this.tableLayoutPanel10, 1, 1);
            this.tableLayoutPanel9.Controls.Add(this.listViewShiftsDef, 0, 1);
            this.tableLayoutPanel9.Controls.Add(this.materialLabel3, 0, 0);
            this.tableLayoutPanel9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel9.Location = new System.Drawing.Point(8, 3);
            this.tableLayoutPanel9.Name = "tableLayoutPanel9";
            this.tableLayoutPanel9.RowCount = 3;
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel9.Size = new System.Drawing.Size(1230, 181);
            this.tableLayoutPanel9.TabIndex = 0;
            // 
            // tableLayoutPanel10
            // 
            this.tableLayoutPanel10.ColumnCount = 1;
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel10.Controls.Add(this.buttonShiftEdit, 0, 1);
            this.tableLayoutPanel10.Controls.Add(this.buttonShiftAdd, 0, 0);
            this.tableLayoutPanel10.Controls.Add(this.buttonShiftDelete, 0, 2);
            this.tableLayoutPanel10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel10.Location = new System.Drawing.Point(1183, 23);
            this.tableLayoutPanel10.Name = "tableLayoutPanel10";
            this.tableLayoutPanel10.RowCount = 5;
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel10.Size = new System.Drawing.Size(44, 135);
            this.tableLayoutPanel10.TabIndex = 0;
            // 
            // buttonShiftEdit
            // 
            this.buttonShiftEdit.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonShiftEdit.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.buttonShiftEdit.Depth = 0;
            this.buttonShiftEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonShiftEdit.Enabled = false;
            this.buttonShiftEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonShiftEdit.HighEmphasis = true;
            this.buttonShiftEdit.Icon = null;
            this.buttonShiftEdit.Location = new System.Drawing.Point(4, 46);
            this.buttonShiftEdit.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonShiftEdit.MouseState = MaterialSkin.MouseState.HOVER;
            this.buttonShiftEdit.Name = "buttonShiftEdit";
            this.buttonShiftEdit.NoAccentTextColor = System.Drawing.Color.Empty;
            this.buttonShiftEdit.Size = new System.Drawing.Size(36, 28);
            this.buttonShiftEdit.TabIndex = 1;
            this.buttonShiftEdit.Text = "📝";
            this.buttonShiftEdit.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.buttonShiftEdit.UseAccentColor = false;
            this.buttonShiftEdit.UseVisualStyleBackColor = true;
            this.buttonShiftEdit.Click += new System.EventHandler(this.buttonShiftEdit_Click);
            // 
            // buttonShiftAdd
            // 
            this.buttonShiftAdd.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonShiftAdd.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.buttonShiftAdd.Depth = 0;
            this.buttonShiftAdd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonShiftAdd.HighEmphasis = true;
            this.buttonShiftAdd.Icon = null;
            this.buttonShiftAdd.Location = new System.Drawing.Point(4, 6);
            this.buttonShiftAdd.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonShiftAdd.MouseState = MaterialSkin.MouseState.HOVER;
            this.buttonShiftAdd.Name = "buttonShiftAdd";
            this.buttonShiftAdd.NoAccentTextColor = System.Drawing.Color.Empty;
            this.buttonShiftAdd.Size = new System.Drawing.Size(36, 28);
            this.buttonShiftAdd.TabIndex = 0;
            this.buttonShiftAdd.Text = "➕";
            this.buttonShiftAdd.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.buttonShiftAdd.UseAccentColor = false;
            this.buttonShiftAdd.UseVisualStyleBackColor = true;
            this.buttonShiftAdd.Click += new System.EventHandler(this.buttonShiftAdd_Click);
            // 
            // buttonShiftDelete
            // 
            this.buttonShiftDelete.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonShiftDelete.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.buttonShiftDelete.Depth = 0;
            this.buttonShiftDelete.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonShiftDelete.Enabled = false;
            this.buttonShiftDelete.HighEmphasis = true;
            this.buttonShiftDelete.Icon = null;
            this.buttonShiftDelete.Location = new System.Drawing.Point(4, 86);
            this.buttonShiftDelete.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonShiftDelete.MouseState = MaterialSkin.MouseState.HOVER;
            this.buttonShiftDelete.Name = "buttonShiftDelete";
            this.buttonShiftDelete.NoAccentTextColor = System.Drawing.Color.Empty;
            this.buttonShiftDelete.Size = new System.Drawing.Size(36, 28);
            this.buttonShiftDelete.TabIndex = 2;
            this.buttonShiftDelete.Text = "❌";
            this.buttonShiftDelete.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.buttonShiftDelete.UseAccentColor = false;
            this.buttonShiftDelete.UseVisualStyleBackColor = true;
            this.buttonShiftDelete.Click += new System.EventHandler(this.buttonShiftDelete_Click);
            // 
            // listViewShiftsDef
            // 
            this.listViewShiftsDef.AutoSizeTable = false;
            this.listViewShiftsDef.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.listViewShiftsDef.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listViewShiftsDef.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ColumnHeader1,
            this.ColumnHeader2,
            this.ColumnHeader3,
            this.ColumnHeader4,
            this.ColumnHeader5,
            this.columnHeader7});
            this.listViewShiftsDef.Depth = 0;
            this.listViewShiftsDef.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewShiftsDef.FullRowSelect = true;
            this.listViewShiftsDef.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listViewShiftsDef.HideSelection = false;
            this.listViewShiftsDef.Location = new System.Drawing.Point(3, 23);
            this.listViewShiftsDef.MinimumSize = new System.Drawing.Size(200, 100);
            this.listViewShiftsDef.MouseLocation = new System.Drawing.Point(-1, -1);
            this.listViewShiftsDef.MouseState = MaterialSkin.MouseState.OUT;
            this.listViewShiftsDef.MultiSelect = false;
            this.listViewShiftsDef.Name = "listViewShiftsDef";
            this.listViewShiftsDef.OwnerDraw = true;
            this.listViewShiftsDef.Size = new System.Drawing.Size(1174, 135);
            this.listViewShiftsDef.TabIndex = 1;
            this.listViewShiftsDef.UseCompatibleStateImageBehavior = false;
            this.listViewShiftsDef.View = System.Windows.Forms.View.Details;
            this.listViewShiftsDef.SelectedIndexChanged += new System.EventHandler(this.listViewShiftsDef_SelectedIndexChanged);
            this.listViewShiftsDef.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.listViewShiftsDef_MouseDoubleClick);
            // 
            // ColumnHeader1
            // 
            this.ColumnHeader1.Text = "№";
            this.ColumnHeader1.Width = 30;
            // 
            // ColumnHeader2
            // 
            this.ColumnHeader2.Text = "Смена";
            this.ColumnHeader2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.ColumnHeader2.Width = 70;
            // 
            // ColumnHeader3
            // 
            this.ColumnHeader3.Text = "Название";
            this.ColumnHeader3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.ColumnHeader3.Width = 300;
            // 
            // ColumnHeader4
            // 
            this.ColumnHeader4.Text = "Начало";
            this.ColumnHeader4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.ColumnHeader4.Width = 200;
            // 
            // ColumnHeader5
            // 
            this.ColumnHeader5.Text = "Завершение";
            this.ColumnHeader5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.ColumnHeader5.Width = 200;
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "Описание";
            this.columnHeader7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader7.Width = 300;
            // 
            // materialLabel3
            // 
            this.materialLabel3.AutoSize = true;
            this.materialLabel3.Depth = 0;
            this.materialLabel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialLabel3.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel3.Location = new System.Drawing.Point(3, 0);
            this.materialLabel3.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel3.Name = "materialLabel3";
            this.materialLabel3.Size = new System.Drawing.Size(1174, 20);
            this.materialLabel3.TabIndex = 2;
            this.materialLabel3.Text = "Список смен";
            // 
            // tableLayoutPanel11
            // 
            this.tableLayoutPanel11.ColumnCount = 2;
            this.tableLayoutPanel11.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel11.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel11.Controls.Add(this.materialLabel6, 0, 0);
            this.tableLayoutPanel11.Controls.Add(this.tableLayoutPanel12, 1, 1);
            this.tableLayoutPanel11.Controls.Add(this.listViewShiftCycle, 0, 1);
            this.tableLayoutPanel11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel11.Location = new System.Drawing.Point(8, 190);
            this.tableLayoutPanel11.Name = "tableLayoutPanel11";
            this.tableLayoutPanel11.RowCount = 3;
            this.tableLayoutPanel11.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel11.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel11.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel11.Size = new System.Drawing.Size(1230, 181);
            this.tableLayoutPanel11.TabIndex = 1;
            // 
            // materialLabel6
            // 
            this.materialLabel6.AutoSize = true;
            this.materialLabel6.Depth = 0;
            this.materialLabel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialLabel6.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel6.Location = new System.Drawing.Point(3, 0);
            this.materialLabel6.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel6.Name = "materialLabel6";
            this.materialLabel6.Size = new System.Drawing.Size(1174, 20);
            this.materialLabel6.TabIndex = 3;
            this.materialLabel6.Text = "Шаблоны";
            // 
            // tableLayoutPanel12
            // 
            this.tableLayoutPanel12.ColumnCount = 1;
            this.tableLayoutPanel12.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel12.Controls.Add(this.buttonTemplateDelete, 0, 2);
            this.tableLayoutPanel12.Controls.Add(this.buttonTemplateEdit, 0, 1);
            this.tableLayoutPanel12.Controls.Add(this.buttonTemplateAdd, 0, 0);
            this.tableLayoutPanel12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel12.Location = new System.Drawing.Point(1183, 23);
            this.tableLayoutPanel12.Name = "tableLayoutPanel12";
            this.tableLayoutPanel12.RowCount = 5;
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel12.Size = new System.Drawing.Size(44, 135);
            this.tableLayoutPanel12.TabIndex = 0;
            // 
            // buttonTemplateDelete
            // 
            this.buttonTemplateDelete.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonTemplateDelete.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.buttonTemplateDelete.Depth = 0;
            this.buttonTemplateDelete.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonTemplateDelete.Enabled = false;
            this.buttonTemplateDelete.HighEmphasis = true;
            this.buttonTemplateDelete.Icon = null;
            this.buttonTemplateDelete.Location = new System.Drawing.Point(4, 86);
            this.buttonTemplateDelete.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonTemplateDelete.MouseState = MaterialSkin.MouseState.HOVER;
            this.buttonTemplateDelete.Name = "buttonTemplateDelete";
            this.buttonTemplateDelete.NoAccentTextColor = System.Drawing.Color.Empty;
            this.buttonTemplateDelete.Size = new System.Drawing.Size(36, 28);
            this.buttonTemplateDelete.TabIndex = 3;
            this.buttonTemplateDelete.Text = "❌";
            this.buttonTemplateDelete.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.buttonTemplateDelete.UseAccentColor = false;
            this.buttonTemplateDelete.UseVisualStyleBackColor = true;
            this.buttonTemplateDelete.Click += new System.EventHandler(this.buttonTemplateDelete_Click);
            // 
            // buttonTemplateEdit
            // 
            this.buttonTemplateEdit.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonTemplateEdit.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.buttonTemplateEdit.Depth = 0;
            this.buttonTemplateEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonTemplateEdit.Enabled = false;
            this.buttonTemplateEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonTemplateEdit.HighEmphasis = true;
            this.buttonTemplateEdit.Icon = null;
            this.buttonTemplateEdit.Location = new System.Drawing.Point(4, 46);
            this.buttonTemplateEdit.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonTemplateEdit.MouseState = MaterialSkin.MouseState.HOVER;
            this.buttonTemplateEdit.Name = "buttonTemplateEdit";
            this.buttonTemplateEdit.NoAccentTextColor = System.Drawing.Color.Empty;
            this.buttonTemplateEdit.Size = new System.Drawing.Size(36, 28);
            this.buttonTemplateEdit.TabIndex = 2;
            this.buttonTemplateEdit.Text = "📝";
            this.buttonTemplateEdit.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.buttonTemplateEdit.UseAccentColor = false;
            this.buttonTemplateEdit.UseVisualStyleBackColor = true;
            this.buttonTemplateEdit.Click += new System.EventHandler(this.buttonTemplateEdit_Click);
            // 
            // buttonTemplateAdd
            // 
            this.buttonTemplateAdd.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonTemplateAdd.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.buttonTemplateAdd.Depth = 0;
            this.buttonTemplateAdd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonTemplateAdd.HighEmphasis = true;
            this.buttonTemplateAdd.Icon = null;
            this.buttonTemplateAdd.Location = new System.Drawing.Point(4, 6);
            this.buttonTemplateAdd.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonTemplateAdd.MouseState = MaterialSkin.MouseState.HOVER;
            this.buttonTemplateAdd.Name = "buttonTemplateAdd";
            this.buttonTemplateAdd.NoAccentTextColor = System.Drawing.Color.Empty;
            this.buttonTemplateAdd.Size = new System.Drawing.Size(36, 28);
            this.buttonTemplateAdd.TabIndex = 0;
            this.buttonTemplateAdd.Text = "➕";
            this.buttonTemplateAdd.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.buttonTemplateAdd.UseAccentColor = false;
            this.buttonTemplateAdd.UseVisualStyleBackColor = true;
            this.buttonTemplateAdd.Click += new System.EventHandler(this.buttonTemplateAdd_Click);
            // 
            // listViewShiftCycle
            // 
            this.listViewShiftCycle.AutoSizeTable = false;
            this.listViewShiftCycle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.listViewShiftCycle.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listViewShiftCycle.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader21,
            this.columnHeader22,
            this.columnHeader23,
            this.columnHeader24});
            this.listViewShiftCycle.Depth = 0;
            this.listViewShiftCycle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewShiftCycle.FullRowSelect = true;
            this.listViewShiftCycle.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listViewShiftCycle.HideSelection = false;
            this.listViewShiftCycle.Location = new System.Drawing.Point(3, 23);
            this.listViewShiftCycle.MinimumSize = new System.Drawing.Size(200, 100);
            this.listViewShiftCycle.MouseLocation = new System.Drawing.Point(-1, -1);
            this.listViewShiftCycle.MouseState = MaterialSkin.MouseState.OUT;
            this.listViewShiftCycle.MultiSelect = false;
            this.listViewShiftCycle.Name = "listViewShiftCycle";
            this.listViewShiftCycle.OwnerDraw = true;
            this.listViewShiftCycle.Size = new System.Drawing.Size(1174, 135);
            this.listViewShiftCycle.TabIndex = 1;
            this.listViewShiftCycle.UseCompatibleStateImageBehavior = false;
            this.listViewShiftCycle.View = System.Windows.Forms.View.Details;
            this.listViewShiftCycle.SelectedIndexChanged += new System.EventHandler(this.listViewShiftCycle_SelectedIndexChanged);
            this.listViewShiftCycle.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.listViewShiftCycle_MouseDoubleClick);
            // 
            // columnHeader21
            // 
            this.columnHeader21.Text = "№";
            this.columnHeader21.Width = 30;
            // 
            // columnHeader22
            // 
            this.columnHeader22.Text = "Название";
            this.columnHeader22.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader22.Width = 370;
            // 
            // columnHeader23
            // 
            this.columnHeader23.Text = "Продолжительность";
            this.columnHeader23.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader23.Width = 180;
            // 
            // columnHeader24
            // 
            this.columnHeader24.Text = "Шаблон";
            this.columnHeader24.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader24.Width = 400;
            // 
            // tableLayoutPanel13
            // 
            this.tableLayoutPanel13.ColumnCount = 2;
            this.tableLayoutPanel13.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel13.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel13.Controls.Add(this.materialLabel7, 0, 0);
            this.tableLayoutPanel13.Controls.Add(this.tableLayoutPanel14, 1, 1);
            this.tableLayoutPanel13.Controls.Add(this.listViewShiftTemplate, 0, 1);
            this.tableLayoutPanel13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel13.Location = new System.Drawing.Point(8, 377);
            this.tableLayoutPanel13.Name = "tableLayoutPanel13";
            this.tableLayoutPanel13.RowCount = 3;
            this.tableLayoutPanel13.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel13.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel13.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel13.Size = new System.Drawing.Size(1230, 182);
            this.tableLayoutPanel13.TabIndex = 2;
            // 
            // materialLabel7
            // 
            this.materialLabel7.AutoSize = true;
            this.materialLabel7.Depth = 0;
            this.materialLabel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialLabel7.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel7.Location = new System.Drawing.Point(3, 0);
            this.materialLabel7.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel7.Name = "materialLabel7";
            this.materialLabel7.Size = new System.Drawing.Size(1174, 20);
            this.materialLabel7.TabIndex = 3;
            this.materialLabel7.Text = "Список смен";
            // 
            // tableLayoutPanel14
            // 
            this.tableLayoutPanel14.ColumnCount = 1;
            this.tableLayoutPanel14.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel14.Controls.Add(this.buttonBrigadeDelete, 0, 2);
            this.tableLayoutPanel14.Controls.Add(this.buttonBrigadeEdit, 0, 1);
            this.tableLayoutPanel14.Controls.Add(this.buttonBrigadeAdd, 0, 0);
            this.tableLayoutPanel14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel14.Location = new System.Drawing.Point(1183, 23);
            this.tableLayoutPanel14.Name = "tableLayoutPanel14";
            this.tableLayoutPanel14.RowCount = 5;
            this.tableLayoutPanel14.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel14.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel14.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel14.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel14.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel14.Size = new System.Drawing.Size(44, 136);
            this.tableLayoutPanel14.TabIndex = 0;
            // 
            // buttonBrigadeDelete
            // 
            this.buttonBrigadeDelete.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonBrigadeDelete.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.buttonBrigadeDelete.Depth = 0;
            this.buttonBrigadeDelete.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonBrigadeDelete.Enabled = false;
            this.buttonBrigadeDelete.HighEmphasis = true;
            this.buttonBrigadeDelete.Icon = null;
            this.buttonBrigadeDelete.Location = new System.Drawing.Point(4, 86);
            this.buttonBrigadeDelete.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonBrigadeDelete.MouseState = MaterialSkin.MouseState.HOVER;
            this.buttonBrigadeDelete.Name = "buttonBrigadeDelete";
            this.buttonBrigadeDelete.NoAccentTextColor = System.Drawing.Color.Empty;
            this.buttonBrigadeDelete.Size = new System.Drawing.Size(36, 28);
            this.buttonBrigadeDelete.TabIndex = 3;
            this.buttonBrigadeDelete.Text = "❌";
            this.buttonBrigadeDelete.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.buttonBrigadeDelete.UseAccentColor = false;
            this.buttonBrigadeDelete.UseVisualStyleBackColor = true;
            this.buttonBrigadeDelete.Click += new System.EventHandler(this.buttonBrigadeDelete_Click);
            // 
            // buttonBrigadeEdit
            // 
            this.buttonBrigadeEdit.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonBrigadeEdit.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.buttonBrigadeEdit.Depth = 0;
            this.buttonBrigadeEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonBrigadeEdit.Enabled = false;
            this.buttonBrigadeEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonBrigadeEdit.HighEmphasis = true;
            this.buttonBrigadeEdit.Icon = null;
            this.buttonBrigadeEdit.Location = new System.Drawing.Point(4, 46);
            this.buttonBrigadeEdit.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonBrigadeEdit.MouseState = MaterialSkin.MouseState.HOVER;
            this.buttonBrigadeEdit.Name = "buttonBrigadeEdit";
            this.buttonBrigadeEdit.NoAccentTextColor = System.Drawing.Color.Empty;
            this.buttonBrigadeEdit.Size = new System.Drawing.Size(36, 28);
            this.buttonBrigadeEdit.TabIndex = 2;
            this.buttonBrigadeEdit.Text = "📝";
            this.buttonBrigadeEdit.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.buttonBrigadeEdit.UseAccentColor = false;
            this.buttonBrigadeEdit.UseVisualStyleBackColor = true;
            this.buttonBrigadeEdit.Click += new System.EventHandler(this.buttonBrigadeEdit_Click);
            // 
            // buttonBrigadeAdd
            // 
            this.buttonBrigadeAdd.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.buttonBrigadeAdd.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.buttonBrigadeAdd.Depth = 0;
            this.buttonBrigadeAdd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonBrigadeAdd.HighEmphasis = true;
            this.buttonBrigadeAdd.Icon = null;
            this.buttonBrigadeAdd.Location = new System.Drawing.Point(4, 6);
            this.buttonBrigadeAdd.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonBrigadeAdd.MouseState = MaterialSkin.MouseState.HOVER;
            this.buttonBrigadeAdd.Name = "buttonBrigadeAdd";
            this.buttonBrigadeAdd.NoAccentTextColor = System.Drawing.Color.Empty;
            this.buttonBrigadeAdd.Size = new System.Drawing.Size(36, 28);
            this.buttonBrigadeAdd.TabIndex = 0;
            this.buttonBrigadeAdd.Text = "➕";
            this.buttonBrigadeAdd.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.buttonBrigadeAdd.UseAccentColor = false;
            this.buttonBrigadeAdd.UseVisualStyleBackColor = true;
            this.buttonBrigadeAdd.Click += new System.EventHandler(this.buttonBrigadeAdd_Click);
            // 
            // listViewShiftTemplate
            // 
            this.listViewShiftTemplate.AutoSizeTable = false;
            this.listViewShiftTemplate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.listViewShiftTemplate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listViewShiftTemplate.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader31,
            this.columnHeader32,
            this.columnHeader33,
            this.columnHeader34,
            this.columnHeader8});
            this.listViewShiftTemplate.Depth = 0;
            this.listViewShiftTemplate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewShiftTemplate.FullRowSelect = true;
            this.listViewShiftTemplate.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listViewShiftTemplate.HideSelection = false;
            this.listViewShiftTemplate.Location = new System.Drawing.Point(3, 23);
            this.listViewShiftTemplate.MinimumSize = new System.Drawing.Size(200, 100);
            this.listViewShiftTemplate.MouseLocation = new System.Drawing.Point(-1, -1);
            this.listViewShiftTemplate.MouseState = MaterialSkin.MouseState.OUT;
            this.listViewShiftTemplate.MultiSelect = false;
            this.listViewShiftTemplate.Name = "listViewShiftTemplate";
            this.listViewShiftTemplate.OwnerDraw = true;
            this.listViewShiftTemplate.Size = new System.Drawing.Size(1174, 136);
            this.listViewShiftTemplate.TabIndex = 1;
            this.listViewShiftTemplate.UseCompatibleStateImageBehavior = false;
            this.listViewShiftTemplate.View = System.Windows.Forms.View.Details;
            this.listViewShiftTemplate.SelectedIndexChanged += new System.EventHandler(this.listViewShiftTemplate_SelectedIndexChanged);
            this.listViewShiftTemplate.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.listViewShiftTemplate_MouseDoubleClick);
            // 
            // columnHeader31
            // 
            this.columnHeader31.Text = "№";
            this.columnHeader31.Width = 30;
            // 
            // columnHeader32
            // 
            this.columnHeader32.Text = "Название";
            this.columnHeader32.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader32.Width = 370;
            // 
            // columnHeader33
            // 
            this.columnHeader33.Text = "Шаблон";
            this.columnHeader33.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader33.Width = 300;
            // 
            // columnHeader34
            // 
            this.columnHeader34.Text = "Начальная дата";
            this.columnHeader34.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader34.Width = 200;
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "Применимость";
            this.columnHeader8.Width = 400;
            // 
            // tabPageAbsenceType
            // 
            this.tabPageAbsenceType.Controls.Add(this.tableLayoutPanel17);
            this.tabPageAbsenceType.Location = new System.Drawing.Point(4, 22);
            this.tabPageAbsenceType.Name = "tabPageAbsenceType";
            this.tabPageAbsenceType.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageAbsenceType.Size = new System.Drawing.Size(1252, 568);
            this.tabPageAbsenceType.TabIndex = 1;
            this.tabPageAbsenceType.Text = "Причины отсутствия";
            this.tabPageAbsenceType.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel17
            // 
            this.tableLayoutPanel17.AutoScroll = true;
            this.tableLayoutPanel17.ColumnCount = 3;
            this.tableLayoutPanel17.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel17.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel17.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel17.Controls.Add(this.tableLayoutPanel18, 1, 3);
            this.tableLayoutPanel17.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel17.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel17.Name = "tableLayoutPanel17";
            this.tableLayoutPanel17.RowCount = 4;
            this.tableLayoutPanel17.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel17.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel17.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel17.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel17.Size = new System.Drawing.Size(1246, 562);
            this.tableLayoutPanel17.TabIndex = 4;
            // 
            // tableLayoutPanel18
            // 
            this.tableLayoutPanel18.ColumnCount = 1;
            this.tableLayoutPanel18.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel18.Controls.Add(this.tableLayoutPanel21, 0, 0);
            this.tableLayoutPanel18.Controls.Add(this.dataGridViewAbsences, 0, 1);
            this.tableLayoutPanel18.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel18.Location = new System.Drawing.Point(8, 3);
            this.tableLayoutPanel18.Name = "tableLayoutPanel18";
            this.tableLayoutPanel18.RowCount = 2;
            this.tableLayoutPanel18.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.tableLayoutPanel18.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel18.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel18.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel18.Size = new System.Drawing.Size(1230, 556);
            this.tableLayoutPanel18.TabIndex = 0;
            // 
            // tableLayoutPanel21
            // 
            this.tableLayoutPanel21.ColumnCount = 6;
            this.tableLayoutPanel21.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel21.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel21.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel21.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel21.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tableLayoutPanel21.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel21.Controls.Add(this.materialButtonAbsencesTypeAdd, 0, 0);
            this.tableLayoutPanel21.Controls.Add(this.materialButtonAbsencesTypeEdit, 1, 0);
            this.tableLayoutPanel21.Controls.Add(this.materialButtonAbsencesTypeDeactivate, 2, 0);
            this.tableLayoutPanel21.Controls.Add(this.materialButtonAbsencesTypeDelete, 3, 0);
            this.tableLayoutPanel21.Controls.Add(this.materialSwitchAbsencesTypeShowAll, 4, 0);
            this.tableLayoutPanel21.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel21.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel21.Name = "tableLayoutPanel21";
            this.tableLayoutPanel21.RowCount = 1;
            this.tableLayoutPanel21.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel21.Size = new System.Drawing.Size(1224, 49);
            this.tableLayoutPanel21.TabIndex = 0;
            // 
            // materialButtonAbsencesTypeAdd
            // 
            this.materialButtonAbsencesTypeAdd.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButtonAbsencesTypeAdd.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButtonAbsencesTypeAdd.Depth = 0;
            this.materialButtonAbsencesTypeAdd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialButtonAbsencesTypeAdd.HighEmphasis = true;
            this.materialButtonAbsencesTypeAdd.Icon = null;
            this.materialButtonAbsencesTypeAdd.Location = new System.Drawing.Point(4, 6);
            this.materialButtonAbsencesTypeAdd.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButtonAbsencesTypeAdd.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButtonAbsencesTypeAdd.Name = "materialButtonAbsencesTypeAdd";
            this.materialButtonAbsencesTypeAdd.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButtonAbsencesTypeAdd.Size = new System.Drawing.Size(152, 37);
            this.materialButtonAbsencesTypeAdd.TabIndex = 0;
            this.materialButtonAbsencesTypeAdd.Text = "Добавить";
            this.materialButtonAbsencesTypeAdd.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButtonAbsencesTypeAdd.UseAccentColor = false;
            this.materialButtonAbsencesTypeAdd.UseVisualStyleBackColor = true;
            this.materialButtonAbsencesTypeAdd.Click += new System.EventHandler(this.materialButtonAbsencesTypeAdd_Click);
            // 
            // materialButtonAbsencesTypeEdit
            // 
            this.materialButtonAbsencesTypeEdit.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButtonAbsencesTypeEdit.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButtonAbsencesTypeEdit.Depth = 0;
            this.materialButtonAbsencesTypeEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialButtonAbsencesTypeEdit.HighEmphasis = true;
            this.materialButtonAbsencesTypeEdit.Icon = null;
            this.materialButtonAbsencesTypeEdit.Location = new System.Drawing.Point(164, 6);
            this.materialButtonAbsencesTypeEdit.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButtonAbsencesTypeEdit.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButtonAbsencesTypeEdit.Name = "materialButtonAbsencesTypeEdit";
            this.materialButtonAbsencesTypeEdit.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButtonAbsencesTypeEdit.Size = new System.Drawing.Size(152, 37);
            this.materialButtonAbsencesTypeEdit.TabIndex = 1;
            this.materialButtonAbsencesTypeEdit.Text = "Редактировать";
            this.materialButtonAbsencesTypeEdit.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButtonAbsencesTypeEdit.UseAccentColor = false;
            this.materialButtonAbsencesTypeEdit.UseVisualStyleBackColor = true;
            this.materialButtonAbsencesTypeEdit.Click += new System.EventHandler(this.materialButtonAbsencesTypeEdit_Click);
            // 
            // materialButtonAbsencesTypeDeactivate
            // 
            this.materialButtonAbsencesTypeDeactivate.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButtonAbsencesTypeDeactivate.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButtonAbsencesTypeDeactivate.Depth = 0;
            this.materialButtonAbsencesTypeDeactivate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialButtonAbsencesTypeDeactivate.HighEmphasis = true;
            this.materialButtonAbsencesTypeDeactivate.Icon = null;
            this.materialButtonAbsencesTypeDeactivate.Location = new System.Drawing.Point(324, 6);
            this.materialButtonAbsencesTypeDeactivate.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButtonAbsencesTypeDeactivate.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButtonAbsencesTypeDeactivate.Name = "materialButtonAbsencesTypeDeactivate";
            this.materialButtonAbsencesTypeDeactivate.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButtonAbsencesTypeDeactivate.Size = new System.Drawing.Size(152, 37);
            this.materialButtonAbsencesTypeDeactivate.TabIndex = 2;
            this.materialButtonAbsencesTypeDeactivate.Text = "Деактивировать";
            this.materialButtonAbsencesTypeDeactivate.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButtonAbsencesTypeDeactivate.UseAccentColor = false;
            this.materialButtonAbsencesTypeDeactivate.UseVisualStyleBackColor = true;
            this.materialButtonAbsencesTypeDeactivate.Click += new System.EventHandler(this.materialButtonAbsencesTypeDeactivate_Click);
            // 
            // materialButtonAbsencesTypeDelete
            // 
            this.materialButtonAbsencesTypeDelete.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButtonAbsencesTypeDelete.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButtonAbsencesTypeDelete.Depth = 0;
            this.materialButtonAbsencesTypeDelete.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialButtonAbsencesTypeDelete.HighEmphasis = true;
            this.materialButtonAbsencesTypeDelete.Icon = null;
            this.materialButtonAbsencesTypeDelete.Location = new System.Drawing.Point(484, 6);
            this.materialButtonAbsencesTypeDelete.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButtonAbsencesTypeDelete.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButtonAbsencesTypeDelete.Name = "materialButtonAbsencesTypeDelete";
            this.materialButtonAbsencesTypeDelete.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButtonAbsencesTypeDelete.Size = new System.Drawing.Size(42, 37);
            this.materialButtonAbsencesTypeDelete.TabIndex = 3;
            this.materialButtonAbsencesTypeDelete.Text = "🗑";
            this.materialButtonAbsencesTypeDelete.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButtonAbsencesTypeDelete.UseAccentColor = true;
            this.materialButtonAbsencesTypeDelete.UseVisualStyleBackColor = true;
            this.materialButtonAbsencesTypeDelete.Click += new System.EventHandler(this.materialButtonAbsencesTypeDelete_Click);
            // 
            // materialSwitchAbsencesTypeShowAll
            // 
            this.materialSwitchAbsencesTypeShowAll.AutoSize = true;
            this.materialSwitchAbsencesTypeShowAll.Depth = 0;
            this.materialSwitchAbsencesTypeShowAll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialSwitchAbsencesTypeShowAll.Location = new System.Drawing.Point(530, 0);
            this.materialSwitchAbsencesTypeShowAll.Margin = new System.Windows.Forms.Padding(0);
            this.materialSwitchAbsencesTypeShowAll.MouseLocation = new System.Drawing.Point(-1, -1);
            this.materialSwitchAbsencesTypeShowAll.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialSwitchAbsencesTypeShowAll.Name = "materialSwitchAbsencesTypeShowAll";
            this.materialSwitchAbsencesTypeShowAll.Ripple = true;
            this.materialSwitchAbsencesTypeShowAll.Size = new System.Drawing.Size(200, 49);
            this.materialSwitchAbsencesTypeShowAll.TabIndex = 4;
            this.materialSwitchAbsencesTypeShowAll.Text = "  отображать все";
            this.materialSwitchAbsencesTypeShowAll.UseVisualStyleBackColor = true;
            this.materialSwitchAbsencesTypeShowAll.CheckedChanged += new System.EventHandler(this.materialSwitchAbsencesTypeShowAll_CheckedChanged);
            // 
            // dataGridViewAbsences
            // 
            this.dataGridViewAbsences.AllowUserToAddRows = false;
            this.dataGridViewAbsences.AllowUserToDeleteRows = false;
            this.dataGridViewAbsences.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dataGridViewAbsences.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewAbsences.ColumnHeadersVisible = false;
            this.dataGridViewAbsences.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dataGridViewAbsences.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewAbsences.Location = new System.Drawing.Point(3, 58);
            this.dataGridViewAbsences.MultiSelect = false;
            this.dataGridViewAbsences.Name = "dataGridViewAbsences";
            this.dataGridViewAbsences.ReadOnly = true;
            this.dataGridViewAbsences.RowHeadersVisible = false;
            this.dataGridViewAbsences.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewAbsences.Size = new System.Drawing.Size(1224, 495);
            this.dataGridViewAbsences.TabIndex = 2;
            this.dataGridViewAbsences.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewAbsences_CellDoubleClick);
            this.dataGridViewAbsences.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridViewAbsences_CellMouseDown);
            this.dataGridViewAbsences.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dataGridViewAbsences_CellPainting);
            this.dataGridViewAbsences.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dataGridViewAbsences_RowPostPaint);
            this.dataGridViewAbsences.SelectionChanged += new System.EventHandler(this.dataGridViewAbsences_SelectionChanged);
            // 
            // tabPagePositions
            // 
            this.tabPagePositions.Controls.Add(this.tableLayoutPanel27);
            this.tabPagePositions.Location = new System.Drawing.Point(4, 22);
            this.tabPagePositions.Name = "tabPagePositions";
            this.tabPagePositions.Padding = new System.Windows.Forms.Padding(3);
            this.tabPagePositions.Size = new System.Drawing.Size(1252, 568);
            this.tabPagePositions.TabIndex = 2;
            this.tabPagePositions.Text = "Должности";
            this.tabPagePositions.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel27
            // 
            this.tableLayoutPanel27.AutoScroll = true;
            this.tableLayoutPanel27.ColumnCount = 3;
            this.tableLayoutPanel27.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel27.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel27.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel27.Controls.Add(this.tableLayoutPanel28, 1, 3);
            this.tableLayoutPanel27.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel27.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel27.Name = "tableLayoutPanel27";
            this.tableLayoutPanel27.RowCount = 4;
            this.tableLayoutPanel27.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel27.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel27.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel27.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel27.Size = new System.Drawing.Size(1246, 562);
            this.tableLayoutPanel27.TabIndex = 5;
            // 
            // tableLayoutPanel28
            // 
            this.tableLayoutPanel28.ColumnCount = 1;
            this.tableLayoutPanel28.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel28.Controls.Add(this.tableLayoutPanel29, 0, 0);
            this.tableLayoutPanel28.Controls.Add(this.dataGridViewPositions, 0, 1);
            this.tableLayoutPanel28.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel28.Location = new System.Drawing.Point(8, 3);
            this.tableLayoutPanel28.Name = "tableLayoutPanel28";
            this.tableLayoutPanel28.RowCount = 2;
            this.tableLayoutPanel28.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.tableLayoutPanel28.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel28.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel28.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel28.Size = new System.Drawing.Size(1230, 556);
            this.tableLayoutPanel28.TabIndex = 0;
            // 
            // tableLayoutPanel29
            // 
            this.tableLayoutPanel29.ColumnCount = 6;
            this.tableLayoutPanel29.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel29.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel29.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel29.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel29.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tableLayoutPanel29.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel29.Controls.Add(this.materialButtonPositionAdd, 0, 0);
            this.tableLayoutPanel29.Controls.Add(this.materialButtonPositionEdit, 1, 0);
            this.tableLayoutPanel29.Controls.Add(this.materialButtonPositionDeactivate, 2, 0);
            this.tableLayoutPanel29.Controls.Add(this.materialButtonPositionDelete, 3, 0);
            this.tableLayoutPanel29.Controls.Add(this.materialSwitchShowAllPositions, 4, 0);
            this.tableLayoutPanel29.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel29.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel29.Name = "tableLayoutPanel29";
            this.tableLayoutPanel29.RowCount = 1;
            this.tableLayoutPanel29.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel29.Size = new System.Drawing.Size(1224, 49);
            this.tableLayoutPanel29.TabIndex = 0;
            // 
            // materialButtonPositionAdd
            // 
            this.materialButtonPositionAdd.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButtonPositionAdd.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButtonPositionAdd.Depth = 0;
            this.materialButtonPositionAdd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialButtonPositionAdd.HighEmphasis = true;
            this.materialButtonPositionAdd.Icon = null;
            this.materialButtonPositionAdd.Location = new System.Drawing.Point(4, 6);
            this.materialButtonPositionAdd.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButtonPositionAdd.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButtonPositionAdd.Name = "materialButtonPositionAdd";
            this.materialButtonPositionAdd.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButtonPositionAdd.Size = new System.Drawing.Size(152, 37);
            this.materialButtonPositionAdd.TabIndex = 0;
            this.materialButtonPositionAdd.Text = "Добавить";
            this.materialButtonPositionAdd.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButtonPositionAdd.UseAccentColor = false;
            this.materialButtonPositionAdd.UseVisualStyleBackColor = true;
            this.materialButtonPositionAdd.Click += new System.EventHandler(this.materialButtonPositionAdd_Click);
            // 
            // materialButtonPositionEdit
            // 
            this.materialButtonPositionEdit.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButtonPositionEdit.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButtonPositionEdit.Depth = 0;
            this.materialButtonPositionEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialButtonPositionEdit.HighEmphasis = true;
            this.materialButtonPositionEdit.Icon = null;
            this.materialButtonPositionEdit.Location = new System.Drawing.Point(164, 6);
            this.materialButtonPositionEdit.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButtonPositionEdit.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButtonPositionEdit.Name = "materialButtonPositionEdit";
            this.materialButtonPositionEdit.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButtonPositionEdit.Size = new System.Drawing.Size(152, 37);
            this.materialButtonPositionEdit.TabIndex = 1;
            this.materialButtonPositionEdit.Text = "Редактировать";
            this.materialButtonPositionEdit.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButtonPositionEdit.UseAccentColor = false;
            this.materialButtonPositionEdit.UseVisualStyleBackColor = true;
            this.materialButtonPositionEdit.Click += new System.EventHandler(this.materialButtonPositionEdit_Click);
            // 
            // materialButtonPositionDeactivate
            // 
            this.materialButtonPositionDeactivate.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButtonPositionDeactivate.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButtonPositionDeactivate.Depth = 0;
            this.materialButtonPositionDeactivate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialButtonPositionDeactivate.HighEmphasis = true;
            this.materialButtonPositionDeactivate.Icon = null;
            this.materialButtonPositionDeactivate.Location = new System.Drawing.Point(324, 6);
            this.materialButtonPositionDeactivate.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButtonPositionDeactivate.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButtonPositionDeactivate.Name = "materialButtonPositionDeactivate";
            this.materialButtonPositionDeactivate.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButtonPositionDeactivate.Size = new System.Drawing.Size(152, 37);
            this.materialButtonPositionDeactivate.TabIndex = 2;
            this.materialButtonPositionDeactivate.Text = "Деактивировать";
            this.materialButtonPositionDeactivate.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButtonPositionDeactivate.UseAccentColor = false;
            this.materialButtonPositionDeactivate.UseVisualStyleBackColor = true;
            this.materialButtonPositionDeactivate.Click += new System.EventHandler(this.materialButtonPositionDeactivate_Click);
            // 
            // materialButtonPositionDelete
            // 
            this.materialButtonPositionDelete.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButtonPositionDelete.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButtonPositionDelete.Depth = 0;
            this.materialButtonPositionDelete.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialButtonPositionDelete.HighEmphasis = true;
            this.materialButtonPositionDelete.Icon = null;
            this.materialButtonPositionDelete.Location = new System.Drawing.Point(484, 6);
            this.materialButtonPositionDelete.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButtonPositionDelete.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButtonPositionDelete.Name = "materialButtonPositionDelete";
            this.materialButtonPositionDelete.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButtonPositionDelete.Size = new System.Drawing.Size(42, 37);
            this.materialButtonPositionDelete.TabIndex = 3;
            this.materialButtonPositionDelete.Text = "🗑";
            this.materialButtonPositionDelete.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButtonPositionDelete.UseAccentColor = true;
            this.materialButtonPositionDelete.UseVisualStyleBackColor = true;
            this.materialButtonPositionDelete.Click += new System.EventHandler(this.materialButtonPositionDelete_Click);
            // 
            // materialSwitchShowAllPositions
            // 
            this.materialSwitchShowAllPositions.AutoSize = true;
            this.materialSwitchShowAllPositions.Depth = 0;
            this.materialSwitchShowAllPositions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialSwitchShowAllPositions.Location = new System.Drawing.Point(530, 0);
            this.materialSwitchShowAllPositions.Margin = new System.Windows.Forms.Padding(0);
            this.materialSwitchShowAllPositions.MouseLocation = new System.Drawing.Point(-1, -1);
            this.materialSwitchShowAllPositions.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialSwitchShowAllPositions.Name = "materialSwitchShowAllPositions";
            this.materialSwitchShowAllPositions.Ripple = true;
            this.materialSwitchShowAllPositions.Size = new System.Drawing.Size(200, 49);
            this.materialSwitchShowAllPositions.TabIndex = 4;
            this.materialSwitchShowAllPositions.Text = "  отображать все";
            this.materialSwitchShowAllPositions.UseVisualStyleBackColor = true;
            this.materialSwitchShowAllPositions.CheckedChanged += new System.EventHandler(this.materialSwitchShowAllPositions_CheckedChanged);
            // 
            // dataGridViewPositions
            // 
            this.dataGridViewPositions.AllowUserToAddRows = false;
            this.dataGridViewPositions.AllowUserToDeleteRows = false;
            this.dataGridViewPositions.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dataGridViewPositions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPositions.ColumnHeadersVisible = false;
            this.dataGridViewPositions.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dataGridViewPositions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewPositions.Location = new System.Drawing.Point(3, 58);
            this.dataGridViewPositions.MultiSelect = false;
            this.dataGridViewPositions.Name = "dataGridViewPositions";
            this.dataGridViewPositions.ReadOnly = true;
            this.dataGridViewPositions.RowHeadersVisible = false;
            this.dataGridViewPositions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewPositions.Size = new System.Drawing.Size(1224, 495);
            this.dataGridViewPositions.TabIndex = 2;
            this.dataGridViewPositions.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewPositions_CellDoubleClick);
            this.dataGridViewPositions.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridViewPositions_CellMouseDown);
            this.dataGridViewPositions.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dataGridViewPositions_CellPainting);
            this.dataGridViewPositions.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dataGridViewPositions_RowPostPaint);
            this.dataGridViewPositions.SelectionChanged += new System.EventHandler(this.dataGridViewPositions_SelectionChanged);
            // 
            // tabPageContact
            // 
            this.tabPageContact.Controls.Add(this.tableLayoutPanel35);
            this.tabPageContact.Location = new System.Drawing.Point(4, 22);
            this.tabPageContact.Name = "tabPageContact";
            this.tabPageContact.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageContact.Size = new System.Drawing.Size(1252, 568);
            this.tabPageContact.TabIndex = 3;
            this.tabPageContact.Text = "Дополнительные поля";
            this.tabPageContact.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel35
            // 
            this.tableLayoutPanel35.AutoScroll = true;
            this.tableLayoutPanel35.ColumnCount = 3;
            this.tableLayoutPanel35.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel35.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel35.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel35.Controls.Add(this.tableLayoutPanel36, 1, 3);
            this.tableLayoutPanel35.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel35.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel35.Name = "tableLayoutPanel35";
            this.tableLayoutPanel35.RowCount = 4;
            this.tableLayoutPanel35.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel35.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel35.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel35.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel35.Size = new System.Drawing.Size(1246, 562);
            this.tableLayoutPanel35.TabIndex = 6;
            // 
            // tableLayoutPanel36
            // 
            this.tableLayoutPanel36.ColumnCount = 1;
            this.tableLayoutPanel36.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel36.Controls.Add(this.tableLayoutPanel37, 0, 0);
            this.tableLayoutPanel36.Controls.Add(this.dataGridViewContact, 0, 1);
            this.tableLayoutPanel36.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel36.Location = new System.Drawing.Point(8, 3);
            this.tableLayoutPanel36.Name = "tableLayoutPanel36";
            this.tableLayoutPanel36.RowCount = 2;
            this.tableLayoutPanel36.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.tableLayoutPanel36.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel36.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel36.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel36.Size = new System.Drawing.Size(1230, 556);
            this.tableLayoutPanel36.TabIndex = 0;
            // 
            // tableLayoutPanel37
            // 
            this.tableLayoutPanel37.ColumnCount = 6;
            this.tableLayoutPanel37.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel37.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel37.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel37.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel37.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tableLayoutPanel37.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel37.Controls.Add(this.materialButtonContactAdd, 0, 0);
            this.tableLayoutPanel37.Controls.Add(this.materialButtonContactEdit, 1, 0);
            this.tableLayoutPanel37.Controls.Add(this.materialButtonContactDeactivate, 2, 0);
            this.tableLayoutPanel37.Controls.Add(this.materialButtonContactDelete, 3, 0);
            this.tableLayoutPanel37.Controls.Add(this.materialSwitchConatct, 4, 0);
            this.tableLayoutPanel37.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel37.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel37.Name = "tableLayoutPanel37";
            this.tableLayoutPanel37.RowCount = 1;
            this.tableLayoutPanel37.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel37.Size = new System.Drawing.Size(1224, 49);
            this.tableLayoutPanel37.TabIndex = 0;
            // 
            // materialButtonContactAdd
            // 
            this.materialButtonContactAdd.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButtonContactAdd.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButtonContactAdd.Depth = 0;
            this.materialButtonContactAdd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialButtonContactAdd.HighEmphasis = true;
            this.materialButtonContactAdd.Icon = null;
            this.materialButtonContactAdd.Location = new System.Drawing.Point(4, 6);
            this.materialButtonContactAdd.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButtonContactAdd.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButtonContactAdd.Name = "materialButtonContactAdd";
            this.materialButtonContactAdd.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButtonContactAdd.Size = new System.Drawing.Size(152, 37);
            this.materialButtonContactAdd.TabIndex = 0;
            this.materialButtonContactAdd.Text = "Добавить";
            this.materialButtonContactAdd.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButtonContactAdd.UseAccentColor = false;
            this.materialButtonContactAdd.UseVisualStyleBackColor = true;
            this.materialButtonContactAdd.Click += new System.EventHandler(this.materialButtonContactAdd_Click);
            // 
            // materialButtonContactEdit
            // 
            this.materialButtonContactEdit.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButtonContactEdit.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButtonContactEdit.Depth = 0;
            this.materialButtonContactEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialButtonContactEdit.HighEmphasis = true;
            this.materialButtonContactEdit.Icon = null;
            this.materialButtonContactEdit.Location = new System.Drawing.Point(164, 6);
            this.materialButtonContactEdit.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButtonContactEdit.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButtonContactEdit.Name = "materialButtonContactEdit";
            this.materialButtonContactEdit.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButtonContactEdit.Size = new System.Drawing.Size(152, 37);
            this.materialButtonContactEdit.TabIndex = 1;
            this.materialButtonContactEdit.Text = "Редактировать";
            this.materialButtonContactEdit.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButtonContactEdit.UseAccentColor = false;
            this.materialButtonContactEdit.UseVisualStyleBackColor = true;
            this.materialButtonContactEdit.Click += new System.EventHandler(this.materialButtonContactEdit_Click);
            // 
            // materialButtonContactDeactivate
            // 
            this.materialButtonContactDeactivate.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButtonContactDeactivate.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButtonContactDeactivate.Depth = 0;
            this.materialButtonContactDeactivate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialButtonContactDeactivate.HighEmphasis = true;
            this.materialButtonContactDeactivate.Icon = null;
            this.materialButtonContactDeactivate.Location = new System.Drawing.Point(324, 6);
            this.materialButtonContactDeactivate.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButtonContactDeactivate.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButtonContactDeactivate.Name = "materialButtonContactDeactivate";
            this.materialButtonContactDeactivate.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButtonContactDeactivate.Size = new System.Drawing.Size(152, 37);
            this.materialButtonContactDeactivate.TabIndex = 2;
            this.materialButtonContactDeactivate.Text = "Деактивировать";
            this.materialButtonContactDeactivate.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButtonContactDeactivate.UseAccentColor = false;
            this.materialButtonContactDeactivate.UseVisualStyleBackColor = true;
            this.materialButtonContactDeactivate.Click += new System.EventHandler(this.materialButtonContactDeactivate_Click);
            // 
            // materialButtonContactDelete
            // 
            this.materialButtonContactDelete.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButtonContactDelete.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButtonContactDelete.Depth = 0;
            this.materialButtonContactDelete.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialButtonContactDelete.HighEmphasis = true;
            this.materialButtonContactDelete.Icon = null;
            this.materialButtonContactDelete.Location = new System.Drawing.Point(484, 6);
            this.materialButtonContactDelete.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButtonContactDelete.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButtonContactDelete.Name = "materialButtonContactDelete";
            this.materialButtonContactDelete.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButtonContactDelete.Size = new System.Drawing.Size(42, 37);
            this.materialButtonContactDelete.TabIndex = 3;
            this.materialButtonContactDelete.Text = "🗑";
            this.materialButtonContactDelete.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButtonContactDelete.UseAccentColor = true;
            this.materialButtonContactDelete.UseVisualStyleBackColor = true;
            this.materialButtonContactDelete.Click += new System.EventHandler(this.materialButtonContactDelete_Click);
            // 
            // materialSwitchConatct
            // 
            this.materialSwitchConatct.AutoSize = true;
            this.materialSwitchConatct.Depth = 0;
            this.materialSwitchConatct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialSwitchConatct.Location = new System.Drawing.Point(530, 0);
            this.materialSwitchConatct.Margin = new System.Windows.Forms.Padding(0);
            this.materialSwitchConatct.MouseLocation = new System.Drawing.Point(-1, -1);
            this.materialSwitchConatct.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialSwitchConatct.Name = "materialSwitchConatct";
            this.materialSwitchConatct.Ripple = true;
            this.materialSwitchConatct.Size = new System.Drawing.Size(200, 49);
            this.materialSwitchConatct.TabIndex = 4;
            this.materialSwitchConatct.Text = "  отображать все";
            this.materialSwitchConatct.UseVisualStyleBackColor = true;
            this.materialSwitchConatct.CheckedChanged += new System.EventHandler(this.materialSwitchConatct_CheckedChanged);
            // 
            // dataGridViewContact
            // 
            this.dataGridViewContact.AllowUserToAddRows = false;
            this.dataGridViewContact.AllowUserToDeleteRows = false;
            this.dataGridViewContact.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dataGridViewContact.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewContact.ColumnHeadersVisible = false;
            this.dataGridViewContact.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dataGridViewContact.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewContact.Location = new System.Drawing.Point(3, 58);
            this.dataGridViewContact.MultiSelect = false;
            this.dataGridViewContact.Name = "dataGridViewContact";
            this.dataGridViewContact.ReadOnly = true;
            this.dataGridViewContact.RowHeadersVisible = false;
            this.dataGridViewContact.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewContact.Size = new System.Drawing.Size(1224, 495);
            this.dataGridViewContact.TabIndex = 2;
            this.dataGridViewContact.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewContact_CellContentClick);
            this.dataGridViewContact.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewContact_CellDoubleClick);
            this.dataGridViewContact.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridViewContact_CellMouseDown);
            this.dataGridViewContact.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dataGridViewContact_CellPainting);
            this.dataGridViewContact.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dataGridViewContact_RowPostPaint);
            this.dataGridViewContact.SelectionChanged += new System.EventHandler(this.dataGridViewContact_SelectionChanged);
            // 
            // tabPageViewPage
            // 
            this.tabPageViewPage.Controls.Add(this.tableLayoutPanel41);
            this.tabPageViewPage.Location = new System.Drawing.Point(4, 22);
            this.tabPageViewPage.Name = "tabPageViewPage";
            this.tabPageViewPage.Size = new System.Drawing.Size(1252, 568);
            this.tabPageViewPage.TabIndex = 4;
            this.tabPageViewPage.Text = "Отображение вкладок";
            this.tabPageViewPage.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel41
            // 
            this.tableLayoutPanel41.AutoScroll = true;
            this.tableLayoutPanel41.ColumnCount = 3;
            this.tableLayoutPanel41.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel41.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel41.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel41.Controls.Add(this.tableLayoutPanel42, 1, 3);
            this.tableLayoutPanel41.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel41.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel41.Name = "tableLayoutPanel41";
            this.tableLayoutPanel41.RowCount = 4;
            this.tableLayoutPanel41.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel41.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel41.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel41.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel41.Size = new System.Drawing.Size(1252, 568);
            this.tableLayoutPanel41.TabIndex = 7;
            // 
            // tableLayoutPanel42
            // 
            this.tableLayoutPanel42.ColumnCount = 1;
            this.tableLayoutPanel42.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel42.Controls.Add(this.gridTabPermissions, 0, 0);
            this.tableLayoutPanel42.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel42.Location = new System.Drawing.Point(8, 3);
            this.tableLayoutPanel42.Name = "tableLayoutPanel42";
            this.tableLayoutPanel42.RowCount = 1;
            this.tableLayoutPanel42.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel42.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 562F));
            this.tableLayoutPanel42.Size = new System.Drawing.Size(1236, 562);
            this.tableLayoutPanel42.TabIndex = 0;
            // 
            // gridTabPermissions
            // 
            this.gridTabPermissions.AllowUserToAddRows = false;
            this.gridTabPermissions.AllowUserToDeleteRows = false;
            this.gridTabPermissions.BackgroundColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle88.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle88.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle88.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle88.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle88.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle88.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle88.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridTabPermissions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle88;
            this.gridTabPermissions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridTabPermissions.ColumnHeadersVisible = false;
            this.gridTabPermissions.Cursor = System.Windows.Forms.Cursors.Hand;
            dataGridViewCellStyle89.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle89.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle89.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle89.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle89.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle89.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle89.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridTabPermissions.DefaultCellStyle = dataGridViewCellStyle89;
            this.gridTabPermissions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridTabPermissions.Location = new System.Drawing.Point(3, 3);
            this.gridTabPermissions.MultiSelect = false;
            this.gridTabPermissions.Name = "gridTabPermissions";
            this.gridTabPermissions.ReadOnly = true;
            dataGridViewCellStyle90.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle90.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle90.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle90.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle90.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle90.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle90.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridTabPermissions.RowHeadersDefaultCellStyle = dataGridViewCellStyle90;
            this.gridTabPermissions.RowHeadersVisible = false;
            this.gridTabPermissions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridTabPermissions.Size = new System.Drawing.Size(1230, 556);
            this.gridTabPermissions.TabIndex = 2;
            this.gridTabPermissions.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridTabPermissions_CellValueChanged);
            this.gridTabPermissions.CurrentCellDirtyStateChanged += new System.EventHandler(this.gridTabPermissions_CurrentCellDirtyStateChanged);
            // 
            // materialTabSelector1
            // 
            this.materialTabSelector1.BaseTabControl = this.materialTabControl2;
            this.materialTabSelector1.CharacterCasing = MaterialSkin.Controls.MaterialTabSelector.CustomCharacterCasing.Normal;
            this.materialTabSelector1.Depth = 0;
            this.materialTabSelector1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialTabSelector1.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialTabSelector1.Location = new System.Drawing.Point(3, 3);
            this.materialTabSelector1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialTabSelector1.Name = "materialTabSelector1";
            this.materialTabSelector1.Size = new System.Drawing.Size(1260, 40);
            this.materialTabSelector1.TabIndex = 2;
            this.materialTabSelector1.Text = "materialTabSelector1";
            // 
            // tabPage7
            // 
            this.tabPage7.Controls.Add(this.tableLayoutPanel38);
            this.tabPage7.ImageKey = "++++.png";
            this.tabPage7.Location = new System.Drawing.Point(4, 39);
            this.tabPage7.Name = "tabPage7";
            this.tabPage7.Size = new System.Drawing.Size(1266, 646);
            this.tabPage7.TabIndex = 9;
            this.tabPage7.Text = "Пользователи";
            this.tabPage7.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel38
            // 
            this.tableLayoutPanel38.AutoScroll = true;
            this.tableLayoutPanel38.ColumnCount = 3;
            this.tableLayoutPanel38.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel38.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel38.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel38.Controls.Add(this.tableLayoutPanel39, 1, 3);
            this.tableLayoutPanel38.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel38.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel38.Name = "tableLayoutPanel38";
            this.tableLayoutPanel38.RowCount = 4;
            this.tableLayoutPanel38.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel38.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel38.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel38.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel38.Size = new System.Drawing.Size(1266, 646);
            this.tableLayoutPanel38.TabIndex = 5;
            // 
            // tableLayoutPanel39
            // 
            this.tableLayoutPanel39.ColumnCount = 1;
            this.tableLayoutPanel39.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel39.Controls.Add(this.tableLayoutPanel40, 0, 0);
            this.tableLayoutPanel39.Controls.Add(this.gridUsersModeration, 0, 1);
            this.tableLayoutPanel39.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel39.Location = new System.Drawing.Point(8, 3);
            this.tableLayoutPanel39.Name = "tableLayoutPanel39";
            this.tableLayoutPanel39.RowCount = 2;
            this.tableLayoutPanel39.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.tableLayoutPanel39.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel39.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel39.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel39.Size = new System.Drawing.Size(1250, 640);
            this.tableLayoutPanel39.TabIndex = 0;
            // 
            // tableLayoutPanel40
            // 
            this.tableLayoutPanel40.ColumnCount = 6;
            this.tableLayoutPanel40.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel40.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel40.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel40.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel40.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tableLayoutPanel40.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel40.Controls.Add(this.btnApproveUser, 0, 0);
            this.tableLayoutPanel40.Controls.Add(this.btnToggleBlockUser, 1, 0);
            this.tableLayoutPanel40.Controls.Add(this.btnResetUserPassword, 2, 0);
            this.tableLayoutPanel40.Controls.Add(this.btnDeleteUser, 3, 0);
            this.tableLayoutPanel40.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel40.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel40.Name = "tableLayoutPanel40";
            this.tableLayoutPanel40.RowCount = 1;
            this.tableLayoutPanel40.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel40.Size = new System.Drawing.Size(1244, 49);
            this.tableLayoutPanel40.TabIndex = 0;
            // 
            // btnApproveUser
            // 
            this.btnApproveUser.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnApproveUser.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnApproveUser.Depth = 0;
            this.btnApproveUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnApproveUser.HighEmphasis = true;
            this.btnApproveUser.Icon = null;
            this.btnApproveUser.Location = new System.Drawing.Point(4, 6);
            this.btnApproveUser.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnApproveUser.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnApproveUser.Name = "btnApproveUser";
            this.btnApproveUser.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnApproveUser.Size = new System.Drawing.Size(152, 37);
            this.btnApproveUser.TabIndex = 0;
            this.btnApproveUser.Text = "Подтвердить заявку";
            this.btnApproveUser.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnApproveUser.UseAccentColor = false;
            this.btnApproveUser.UseVisualStyleBackColor = true;
            this.btnApproveUser.Click += new System.EventHandler(this.btnApproveUser_Click);
            // 
            // btnToggleBlockUser
            // 
            this.btnToggleBlockUser.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnToggleBlockUser.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnToggleBlockUser.Depth = 0;
            this.btnToggleBlockUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnToggleBlockUser.HighEmphasis = true;
            this.btnToggleBlockUser.Icon = null;
            this.btnToggleBlockUser.Location = new System.Drawing.Point(164, 6);
            this.btnToggleBlockUser.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnToggleBlockUser.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnToggleBlockUser.Name = "btnToggleBlockUser";
            this.btnToggleBlockUser.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnToggleBlockUser.Size = new System.Drawing.Size(152, 37);
            this.btnToggleBlockUser.TabIndex = 1;
            this.btnToggleBlockUser.Text = "Заблокировать";
            this.btnToggleBlockUser.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnToggleBlockUser.UseAccentColor = false;
            this.btnToggleBlockUser.UseVisualStyleBackColor = true;
            this.btnToggleBlockUser.Click += new System.EventHandler(this.btnToggleBlockUser_Click);
            // 
            // btnResetUserPassword
            // 
            this.btnResetUserPassword.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnResetUserPassword.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnResetUserPassword.Depth = 0;
            this.btnResetUserPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnResetUserPassword.HighEmphasis = true;
            this.btnResetUserPassword.Icon = null;
            this.btnResetUserPassword.Location = new System.Drawing.Point(324, 6);
            this.btnResetUserPassword.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnResetUserPassword.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnResetUserPassword.Name = "btnResetUserPassword";
            this.btnResetUserPassword.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnResetUserPassword.Size = new System.Drawing.Size(152, 37);
            this.btnResetUserPassword.TabIndex = 2;
            this.btnResetUserPassword.Text = "Сбросить пароль";
            this.btnResetUserPassword.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnResetUserPassword.UseAccentColor = false;
            this.btnResetUserPassword.UseVisualStyleBackColor = true;
            this.btnResetUserPassword.Click += new System.EventHandler(this.btnResetUserPassword_Click);
            // 
            // btnDeleteUser
            // 
            this.btnDeleteUser.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDeleteUser.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnDeleteUser.Depth = 0;
            this.btnDeleteUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDeleteUser.HighEmphasis = true;
            this.btnDeleteUser.Icon = null;
            this.btnDeleteUser.Location = new System.Drawing.Point(484, 6);
            this.btnDeleteUser.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnDeleteUser.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnDeleteUser.Name = "btnDeleteUser";
            this.btnDeleteUser.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnDeleteUser.Size = new System.Drawing.Size(42, 37);
            this.btnDeleteUser.TabIndex = 3;
            this.btnDeleteUser.Text = "🗑";
            this.btnDeleteUser.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnDeleteUser.UseAccentColor = true;
            this.btnDeleteUser.UseVisualStyleBackColor = true;
            this.btnDeleteUser.Click += new System.EventHandler(this.btnDeleteUser_Click);
            // 
            // gridUsersModeration
            // 
            this.gridUsersModeration.AllowUserToAddRows = false;
            this.gridUsersModeration.AllowUserToDeleteRows = false;
            this.gridUsersModeration.BackgroundColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle91.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle91.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle91.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle91.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle91.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle91.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle91.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridUsersModeration.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle91;
            this.gridUsersModeration.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridUsersModeration.ColumnHeadersVisible = false;
            this.gridUsersModeration.Cursor = System.Windows.Forms.Cursors.Hand;
            dataGridViewCellStyle92.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle92.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle92.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle92.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle92.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle92.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle92.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridUsersModeration.DefaultCellStyle = dataGridViewCellStyle92;
            this.gridUsersModeration.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridUsersModeration.Location = new System.Drawing.Point(3, 58);
            this.gridUsersModeration.MultiSelect = false;
            this.gridUsersModeration.Name = "gridUsersModeration";
            this.gridUsersModeration.ReadOnly = true;
            dataGridViewCellStyle93.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle93.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle93.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle93.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle93.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle93.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle93.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridUsersModeration.RowHeadersDefaultCellStyle = dataGridViewCellStyle93;
            this.gridUsersModeration.RowHeadersVisible = false;
            this.gridUsersModeration.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridUsersModeration.Size = new System.Drawing.Size(1244, 579);
            this.gridUsersModeration.TabIndex = 2;
            this.gridUsersModeration.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.gridUsersModeration_CellMouseDown);
            this.gridUsersModeration.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.gridUsersModeration_CellPainting);
            this.gridUsersModeration.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gridUsersModeration_RowPostPaint);
            this.gridUsersModeration.SelectionChanged += new System.EventHandler(this.gridUsersModeration_SelectionChanged);
            // 
            // tabPage8
            // 
            this.tabPage8.Controls.Add(this.tableLayoutPanel43);
            this.tabPage8.ImageKey = "free-icon-copy-alt-3914174.png";
            this.tabPage8.Location = new System.Drawing.Point(4, 39);
            this.tabPage8.Name = "tabPage8";
            this.tabPage8.Size = new System.Drawing.Size(1266, 646);
            this.tabPage8.TabIndex = 11;
            this.tabPage8.Text = "Черновики назначений";
            this.tabPage8.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel43
            // 
            this.tableLayoutPanel43.AutoScroll = true;
            this.tableLayoutPanel43.ColumnCount = 3;
            this.tableLayoutPanel43.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel43.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel43.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel43.Controls.Add(this.tableLayoutPanel44, 1, 3);
            this.tableLayoutPanel43.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel43.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel43.Name = "tableLayoutPanel43";
            this.tableLayoutPanel43.RowCount = 4;
            this.tableLayoutPanel43.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel43.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel43.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel43.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel43.Size = new System.Drawing.Size(1266, 646);
            this.tableLayoutPanel43.TabIndex = 6;
            // 
            // tableLayoutPanel44
            // 
            this.tableLayoutPanel44.ColumnCount = 1;
            this.tableLayoutPanel44.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel44.Controls.Add(this.tableLayoutPanel45, 0, 0);
            this.tableLayoutPanel44.Controls.Add(this.gridDrafts, 0, 1);
            this.tableLayoutPanel44.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel44.Location = new System.Drawing.Point(8, 3);
            this.tableLayoutPanel44.Name = "tableLayoutPanel44";
            this.tableLayoutPanel44.RowCount = 2;
            this.tableLayoutPanel44.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.tableLayoutPanel44.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel44.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel44.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel44.Size = new System.Drawing.Size(1250, 640);
            this.tableLayoutPanel44.TabIndex = 0;
            // 
            // tableLayoutPanel45
            // 
            this.tableLayoutPanel45.ColumnCount = 6;
            this.tableLayoutPanel45.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel45.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel45.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel45.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel45.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tableLayoutPanel45.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel45.Controls.Add(this.btnApproveDrafts, 0, 0);
            this.tableLayoutPanel45.Controls.Add(this.btnRejectDrafts, 1, 0);
            this.tableLayoutPanel45.Controls.Add(this.btnRefreshDrafts, 2, 0);
            this.tableLayoutPanel45.Controls.Add(this.materialButton6, 3, 0);
            this.tableLayoutPanel45.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel45.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel45.Name = "tableLayoutPanel45";
            this.tableLayoutPanel45.RowCount = 1;
            this.tableLayoutPanel45.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel45.Size = new System.Drawing.Size(1244, 49);
            this.tableLayoutPanel45.TabIndex = 0;
            // 
            // btnApproveDrafts
            // 
            this.btnApproveDrafts.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnApproveDrafts.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnApproveDrafts.Depth = 0;
            this.btnApproveDrafts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnApproveDrafts.HighEmphasis = true;
            this.btnApproveDrafts.Icon = null;
            this.btnApproveDrafts.Location = new System.Drawing.Point(4, 6);
            this.btnApproveDrafts.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnApproveDrafts.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnApproveDrafts.Name = "btnApproveDrafts";
            this.btnApproveDrafts.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnApproveDrafts.Size = new System.Drawing.Size(152, 37);
            this.btnApproveDrafts.TabIndex = 0;
            this.btnApproveDrafts.Text = "Утвердить выбранные";
            this.btnApproveDrafts.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnApproveDrafts.UseAccentColor = false;
            this.btnApproveDrafts.UseVisualStyleBackColor = true;
            this.btnApproveDrafts.Click += new System.EventHandler(this.btnApproveDrafts_Click);
            // 
            // btnRejectDrafts
            // 
            this.btnRejectDrafts.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnRejectDrafts.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnRejectDrafts.Depth = 0;
            this.btnRejectDrafts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRejectDrafts.HighEmphasis = true;
            this.btnRejectDrafts.Icon = null;
            this.btnRejectDrafts.Location = new System.Drawing.Point(164, 6);
            this.btnRejectDrafts.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnRejectDrafts.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnRejectDrafts.Name = "btnRejectDrafts";
            this.btnRejectDrafts.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnRejectDrafts.Size = new System.Drawing.Size(152, 37);
            this.btnRejectDrafts.TabIndex = 1;
            this.btnRejectDrafts.Text = "Отклонить";
            this.btnRejectDrafts.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnRejectDrafts.UseAccentColor = false;
            this.btnRejectDrafts.UseVisualStyleBackColor = true;
            this.btnRejectDrafts.Click += new System.EventHandler(this.btnRejectDrafts_Click);
            // 
            // btnRefreshDrafts
            // 
            this.btnRefreshDrafts.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnRefreshDrafts.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnRefreshDrafts.Depth = 0;
            this.btnRefreshDrafts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRefreshDrafts.HighEmphasis = true;
            this.btnRefreshDrafts.Icon = null;
            this.btnRefreshDrafts.Location = new System.Drawing.Point(324, 6);
            this.btnRefreshDrafts.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnRefreshDrafts.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnRefreshDrafts.Name = "btnRefreshDrafts";
            this.btnRefreshDrafts.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnRefreshDrafts.Size = new System.Drawing.Size(152, 37);
            this.btnRefreshDrafts.TabIndex = 2;
            this.btnRefreshDrafts.Text = "Обновить";
            this.btnRefreshDrafts.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnRefreshDrafts.UseAccentColor = false;
            this.btnRefreshDrafts.UseVisualStyleBackColor = true;
            this.btnRefreshDrafts.Click += new System.EventHandler(this.btnRefreshDrafts_Click);
            // 
            // materialButton6
            // 
            this.materialButton6.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButton6.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButton6.Depth = 0;
            this.materialButton6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialButton6.HighEmphasis = true;
            this.materialButton6.Icon = null;
            this.materialButton6.Location = new System.Drawing.Point(484, 6);
            this.materialButton6.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButton6.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButton6.Name = "materialButton6";
            this.materialButton6.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButton6.Size = new System.Drawing.Size(42, 37);
            this.materialButton6.TabIndex = 3;
            this.materialButton6.Text = "🗑";
            this.materialButton6.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButton6.UseAccentColor = true;
            this.materialButton6.UseVisualStyleBackColor = true;
            this.materialButton6.Visible = false;
            // 
            // gridDrafts
            // 
            this.gridDrafts.AllowUserToAddRows = false;
            this.gridDrafts.AllowUserToDeleteRows = false;
            this.gridDrafts.BackgroundColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle94.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle94.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle94.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle94.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle94.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle94.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle94.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridDrafts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle94;
            this.gridDrafts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridDrafts.ColumnHeadersVisible = false;
            this.gridDrafts.Cursor = System.Windows.Forms.Cursors.Hand;
            dataGridViewCellStyle95.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle95.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle95.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle95.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle95.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle95.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle95.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridDrafts.DefaultCellStyle = dataGridViewCellStyle95;
            this.gridDrafts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridDrafts.Location = new System.Drawing.Point(3, 58);
            this.gridDrafts.Name = "gridDrafts";
            this.gridDrafts.ReadOnly = true;
            dataGridViewCellStyle96.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle96.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle96.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle96.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle96.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle96.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle96.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridDrafts.RowHeadersDefaultCellStyle = dataGridViewCellStyle96;
            this.gridDrafts.RowHeadersVisible = false;
            this.gridDrafts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridDrafts.Size = new System.Drawing.Size(1244, 579);
            this.gridDrafts.TabIndex = 2;
            this.gridDrafts.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.gridDrafts_CellMouseDown);
            this.gridDrafts.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.gridDrafts_CellPainting);
            this.gridDrafts.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gridDrafts_RowPostPaint);
            this.gridDrafts.SelectionChanged += new System.EventHandler(this.gridDrafts_SelectionChanged);
            // 
            // tabPage9
            // 
            this.tabPage9.Controls.Add(this.tableLayoutPanel46);
            this.tabPage9.ImageKey = "free-icon-browser-3914415.png";
            this.tabPage9.Location = new System.Drawing.Point(4, 39);
            this.tabPage9.Name = "tabPage9";
            this.tabPage9.Size = new System.Drawing.Size(1266, 646);
            this.tabPage9.TabIndex = 12;
            this.tabPage9.Text = "Информация";
            // 
            // tableLayoutPanel46
            // 
            this.tableLayoutPanel46.ColumnCount = 2;
            this.tableLayoutPanel46.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel46.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel46.Controls.Add(this.gridMyUpcomingShifts, 1, 0);
            this.tableLayoutPanel46.Controls.Add(this.tableLayoutPanel47, 0, 0);
            this.tableLayoutPanel46.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel46.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel46.Name = "tableLayoutPanel46";
            this.tableLayoutPanel46.RowCount = 1;
            this.tableLayoutPanel46.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel46.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 646F));
            this.tableLayoutPanel46.Size = new System.Drawing.Size(1266, 646);
            this.tableLayoutPanel46.TabIndex = 0;
            // 
            // gridMyUpcomingShifts
            // 
            this.gridMyUpcomingShifts.AllowUserToAddRows = false;
            this.gridMyUpcomingShifts.AllowUserToDeleteRows = false;
            this.gridMyUpcomingShifts.BackgroundColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle73.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle73.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle73.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle73.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle73.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle73.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle73.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridMyUpcomingShifts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle73;
            this.gridMyUpcomingShifts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridMyUpcomingShifts.ColumnHeadersVisible = false;
            this.gridMyUpcomingShifts.Cursor = System.Windows.Forms.Cursors.Hand;
            dataGridViewCellStyle74.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle74.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle74.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle74.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle74.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle74.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle74.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridMyUpcomingShifts.DefaultCellStyle = dataGridViewCellStyle74;
            this.gridMyUpcomingShifts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridMyUpcomingShifts.Location = new System.Drawing.Point(636, 3);
            this.gridMyUpcomingShifts.Name = "gridMyUpcomingShifts";
            this.gridMyUpcomingShifts.ReadOnly = true;
            dataGridViewCellStyle75.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle75.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle75.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle75.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle75.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle75.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle75.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridMyUpcomingShifts.RowHeadersDefaultCellStyle = dataGridViewCellStyle75;
            this.gridMyUpcomingShifts.RowHeadersVisible = false;
            this.gridMyUpcomingShifts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridMyUpcomingShifts.Size = new System.Drawing.Size(627, 640);
            this.gridMyUpcomingShifts.TabIndex = 3;
            // 
            // tableLayoutPanel47
            // 
            this.tableLayoutPanel47.ColumnCount = 1;
            this.tableLayoutPanel47.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel47.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel47.Controls.Add(this.lblProfileLogin, 0, 0);
            this.tableLayoutPanel47.Controls.Add(this.lblProfileRole, 0, 1);
            this.tableLayoutPanel47.Controls.Add(this.tableLayoutPanel48, 0, 2);
            this.tableLayoutPanel47.Controls.Add(this.btnProfileChangePassword, 0, 3);
            this.tableLayoutPanel47.Controls.Add(this.lblProfileTelegramStatus, 0, 4);
            this.tableLayoutPanel47.Controls.Add(this.tableLayoutPanel49, 0, 5);
            this.tableLayoutPanel47.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel47.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel47.Name = "tableLayoutPanel47";
            this.tableLayoutPanel47.RowCount = 7;
            this.tableLayoutPanel47.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.tableLayoutPanel47.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.tableLayoutPanel47.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.tableLayoutPanel47.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.tableLayoutPanel47.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.tableLayoutPanel47.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.tableLayoutPanel47.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel47.Size = new System.Drawing.Size(627, 640);
            this.tableLayoutPanel47.TabIndex = 0;
            // 
            // imageList
            // 
            this.imageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList.ImageStream")));
            this.imageList.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList.Images.SetKeyName(0, "++++.png");
            this.imageList.Images.SetKeyName(1, "exchange-6407194.png");
            this.imageList.Images.SetKeyName(2, "free-icon-align-justify-3917034.png");
            this.imageList.Images.SetKeyName(3, "free-icon-browser-3914415.png");
            this.imageList.Images.SetKeyName(4, "free-icon-copy-alt-3914174.png");
            this.imageList.Images.SetKeyName(5, "free-icon-database-3914565.png");
            this.imageList.Images.SetKeyName(6, "free-icon-form-3914182.png");
            this.imageList.Images.SetKeyName(7, "free-icon-indent-3917045.png");
            this.imageList.Images.SetKeyName(8, "free-icon-shuffle-3917134.png");
            this.imageList.Images.SetKeyName(9, "free-icon-sign-in-3917365.png");
            this.imageList.Images.SetKeyName(10, "free-icon-sign-in-alt-5528136.png");
            this.imageList.Images.SetKeyName(11, "free-icon-sign-out-3917349.png");
            this.imageList.Images.SetKeyName(12, "free-icon-subtitles-3916608.png");
            this.imageList.Images.SetKeyName(13, "free-icon-user-3917688.png");
            this.imageList.Images.SetKeyName(14, "free-icon-user-add-3917698.png");
            this.imageList.Images.SetKeyName(15, "free-icon-user-delete-3914336.png");
            this.imageList.Images.SetKeyName(16, "free-icon-user-remove-3914320.png");
            // 
            // btnAuthAction
            // 
            this.btnAuthAction.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAuthAction.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnAuthAction.Depth = 0;
            this.btnAuthAction.HighEmphasis = true;
            this.btnAuthAction.Icon = null;
            this.btnAuthAction.Location = new System.Drawing.Point(1094, 33);
            this.btnAuthAction.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnAuthAction.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnAuthAction.Name = "btnAuthAction";
            this.btnAuthAction.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnAuthAction.Size = new System.Drawing.Size(64, 36);
            this.btnAuthAction.TabIndex = 5;
            this.btnAuthAction.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Text;
            this.btnAuthAction.UseAccentColor = false;
            this.btnAuthAction.UseVisualStyleBackColor = true;
            this.btnAuthAction.Click += new System.EventHandler(this.btnAuthAction_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnLogout.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnLogout.Depth = 0;
            this.btnLogout.HighEmphasis = true;
            this.btnLogout.Icon = null;
            this.btnLogout.Location = new System.Drawing.Point(1166, 33);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnLogout.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnLogout.Size = new System.Drawing.Size(64, 36);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Text;
            this.btnLogout.UseAccentColor = true;
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // materialCheckbox1
            // 
            this.materialCheckbox1.Depth = 0;
            this.materialCheckbox1.Location = new System.Drawing.Point(0, 0);
            this.materialCheckbox1.Margin = new System.Windows.Forms.Padding(0);
            this.materialCheckbox1.MouseLocation = new System.Drawing.Point(-1, -1);
            this.materialCheckbox1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCheckbox1.Name = "materialCheckbox1";
            this.materialCheckbox1.ReadOnly = false;
            this.materialCheckbox1.Ripple = true;
            this.materialCheckbox1.Size = new System.Drawing.Size(104, 37);
            this.materialCheckbox1.TabIndex = 0;
            this.materialCheckbox1.Text = "materialCheckbox1";
            this.materialCheckbox1.UseVisualStyleBackColor = true;
            // 
            // materialCheckbox2
            // 
            this.materialCheckbox2.Depth = 0;
            this.materialCheckbox2.Location = new System.Drawing.Point(0, 0);
            this.materialCheckbox2.Margin = new System.Windows.Forms.Padding(0);
            this.materialCheckbox2.MouseLocation = new System.Drawing.Point(-1, -1);
            this.materialCheckbox2.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCheckbox2.Name = "materialCheckbox2";
            this.materialCheckbox2.ReadOnly = false;
            this.materialCheckbox2.Ripple = true;
            this.materialCheckbox2.Size = new System.Drawing.Size(104, 37);
            this.materialCheckbox2.TabIndex = 0;
            this.materialCheckbox2.Text = "materialCheckbox2";
            this.materialCheckbox2.UseVisualStyleBackColor = true;
            // 
            // materialCheckbox3
            // 
            this.materialCheckbox3.Depth = 0;
            this.materialCheckbox3.Location = new System.Drawing.Point(0, 0);
            this.materialCheckbox3.Margin = new System.Windows.Forms.Padding(0);
            this.materialCheckbox3.MouseLocation = new System.Drawing.Point(-1, -1);
            this.materialCheckbox3.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCheckbox3.Name = "materialCheckbox3";
            this.materialCheckbox3.ReadOnly = false;
            this.materialCheckbox3.Ripple = true;
            this.materialCheckbox3.Size = new System.Drawing.Size(104, 37);
            this.materialCheckbox3.TabIndex = 0;
            this.materialCheckbox3.Text = "materialCheckbox3";
            this.materialCheckbox3.UseVisualStyleBackColor = true;
            // 
            // materialCheckbox4
            // 
            this.materialCheckbox4.Depth = 0;
            this.materialCheckbox4.Location = new System.Drawing.Point(0, 0);
            this.materialCheckbox4.Margin = new System.Windows.Forms.Padding(0);
            this.materialCheckbox4.MouseLocation = new System.Drawing.Point(-1, -1);
            this.materialCheckbox4.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCheckbox4.Name = "materialCheckbox4";
            this.materialCheckbox4.ReadOnly = false;
            this.materialCheckbox4.Ripple = true;
            this.materialCheckbox4.Size = new System.Drawing.Size(104, 37);
            this.materialCheckbox4.TabIndex = 0;
            this.materialCheckbox4.Text = "materialCheckbox4";
            this.materialCheckbox4.UseVisualStyleBackColor = true;
            // 
            // materialCheckbox5
            // 
            this.materialCheckbox5.Depth = 0;
            this.materialCheckbox5.Location = new System.Drawing.Point(0, 0);
            this.materialCheckbox5.Margin = new System.Windows.Forms.Padding(0);
            this.materialCheckbox5.MouseLocation = new System.Drawing.Point(-1, -1);
            this.materialCheckbox5.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCheckbox5.Name = "materialCheckbox5";
            this.materialCheckbox5.ReadOnly = false;
            this.materialCheckbox5.Ripple = true;
            this.materialCheckbox5.Size = new System.Drawing.Size(104, 37);
            this.materialCheckbox5.TabIndex = 0;
            this.materialCheckbox5.Text = "materialCheckbox5";
            this.materialCheckbox5.UseVisualStyleBackColor = true;
            // 
            // materialCheckbox6
            // 
            this.materialCheckbox6.Depth = 0;
            this.materialCheckbox6.Location = new System.Drawing.Point(0, 0);
            this.materialCheckbox6.Margin = new System.Windows.Forms.Padding(0);
            this.materialCheckbox6.MouseLocation = new System.Drawing.Point(-1, -1);
            this.materialCheckbox6.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCheckbox6.Name = "materialCheckbox6";
            this.materialCheckbox6.ReadOnly = false;
            this.materialCheckbox6.Ripple = true;
            this.materialCheckbox6.Size = new System.Drawing.Size(104, 37);
            this.materialCheckbox6.TabIndex = 0;
            this.materialCheckbox6.Text = "materialCheckbox6";
            this.materialCheckbox6.UseVisualStyleBackColor = true;
            // 
            // materialCheckbox7
            // 
            this.materialCheckbox7.Depth = 0;
            this.materialCheckbox7.Location = new System.Drawing.Point(0, 0);
            this.materialCheckbox7.Margin = new System.Windows.Forms.Padding(0);
            this.materialCheckbox7.MouseLocation = new System.Drawing.Point(-1, -1);
            this.materialCheckbox7.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCheckbox7.Name = "materialCheckbox7";
            this.materialCheckbox7.ReadOnly = false;
            this.materialCheckbox7.Ripple = true;
            this.materialCheckbox7.Size = new System.Drawing.Size(104, 37);
            this.materialCheckbox7.TabIndex = 0;
            this.materialCheckbox7.Text = "materialCheckbox7";
            this.materialCheckbox7.UseVisualStyleBackColor = true;
            // 
            // materialCheckbox8
            // 
            this.materialCheckbox8.Depth = 0;
            this.materialCheckbox8.Location = new System.Drawing.Point(0, 0);
            this.materialCheckbox8.Margin = new System.Windows.Forms.Padding(0);
            this.materialCheckbox8.MouseLocation = new System.Drawing.Point(-1, -1);
            this.materialCheckbox8.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCheckbox8.Name = "materialCheckbox8";
            this.materialCheckbox8.ReadOnly = false;
            this.materialCheckbox8.Ripple = true;
            this.materialCheckbox8.Size = new System.Drawing.Size(104, 37);
            this.materialCheckbox8.TabIndex = 0;
            this.materialCheckbox8.Text = "materialCheckbox8";
            this.materialCheckbox8.UseVisualStyleBackColor = true;
            // 
            // materialCheckbox9
            // 
            this.materialCheckbox9.Depth = 0;
            this.materialCheckbox9.Location = new System.Drawing.Point(0, 0);
            this.materialCheckbox9.Margin = new System.Windows.Forms.Padding(0);
            this.materialCheckbox9.MouseLocation = new System.Drawing.Point(-1, -1);
            this.materialCheckbox9.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCheckbox9.Name = "materialCheckbox9";
            this.materialCheckbox9.ReadOnly = false;
            this.materialCheckbox9.Ripple = true;
            this.materialCheckbox9.Size = new System.Drawing.Size(104, 37);
            this.materialCheckbox9.TabIndex = 0;
            this.materialCheckbox9.Text = "materialCheckbox9";
            this.materialCheckbox9.ThreeState = true;
            this.materialCheckbox9.UseVisualStyleBackColor = true;
            // 
            // labelCurrentUser
            // 
            this.labelCurrentUser.AutoSize = true;
            this.labelCurrentUser.BackColor = System.Drawing.Color.Transparent;
            this.labelCurrentUser.Font = new System.Drawing.Font("Yu Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelCurrentUser.Location = new System.Drawing.Point(993, 33);
            this.labelCurrentUser.Name = "labelCurrentUser";
            this.labelCurrentUser.Size = new System.Drawing.Size(67, 25);
            this.labelCurrentUser.TabIndex = 7;
            this.labelCurrentUser.Text = "label1";
            // 
            // lblProfileLogin
            // 
            this.lblProfileLogin.AutoSize = true;
            this.lblProfileLogin.Depth = 0;
            this.lblProfileLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblProfileLogin.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblProfileLogin.Location = new System.Drawing.Point(3, 0);
            this.lblProfileLogin.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblProfileLogin.Name = "lblProfileLogin";
            this.lblProfileLogin.Size = new System.Drawing.Size(621, 55);
            this.lblProfileLogin.TabIndex = 0;
            this.lblProfileLogin.Text = "lblProfileLogin";
            this.lblProfileLogin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblProfileRole
            // 
            this.lblProfileRole.AutoSize = true;
            this.lblProfileRole.Depth = 0;
            this.lblProfileRole.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblProfileRole.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblProfileRole.Location = new System.Drawing.Point(3, 55);
            this.lblProfileRole.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblProfileRole.Name = "lblProfileRole";
            this.lblProfileRole.Size = new System.Drawing.Size(621, 55);
            this.lblProfileRole.TabIndex = 1;
            this.lblProfileRole.Text = "lblProfileRole";
            this.lblProfileRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel48
            // 
            this.tableLayoutPanel48.ColumnCount = 2;
            this.tableLayoutPanel48.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 75F));
            this.tableLayoutPanel48.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel48.Controls.Add(this.comboBoxProfileEmployee, 0, 0);
            this.tableLayoutPanel48.Controls.Add(this.btnSaveProfileEmployee, 1, 0);
            this.tableLayoutPanel48.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel48.Location = new System.Drawing.Point(3, 113);
            this.tableLayoutPanel48.Name = "tableLayoutPanel48";
            this.tableLayoutPanel48.RowCount = 1;
            this.tableLayoutPanel48.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel48.Size = new System.Drawing.Size(621, 49);
            this.tableLayoutPanel48.TabIndex = 2;
            // 
            // comboBoxProfileEmployee
            // 
            this.comboBoxProfileEmployee.AutoResize = false;
            this.comboBoxProfileEmployee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.comboBoxProfileEmployee.Depth = 0;
            this.comboBoxProfileEmployee.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboBoxProfileEmployee.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.comboBoxProfileEmployee.DropDownHeight = 174;
            this.comboBoxProfileEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxProfileEmployee.DropDownWidth = 121;
            this.comboBoxProfileEmployee.Font = new System.Drawing.Font("Roboto Medium", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.comboBoxProfileEmployee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.comboBoxProfileEmployee.FormattingEnabled = true;
            this.comboBoxProfileEmployee.Hint = "Сотрудник";
            this.comboBoxProfileEmployee.IntegralHeight = false;
            this.comboBoxProfileEmployee.ItemHeight = 43;
            this.comboBoxProfileEmployee.Location = new System.Drawing.Point(3, 3);
            this.comboBoxProfileEmployee.MaxDropDownItems = 4;
            this.comboBoxProfileEmployee.MouseState = MaterialSkin.MouseState.OUT;
            this.comboBoxProfileEmployee.Name = "comboBoxProfileEmployee";
            this.comboBoxProfileEmployee.Size = new System.Drawing.Size(459, 49);
            this.comboBoxProfileEmployee.StartIndex = 0;
            this.comboBoxProfileEmployee.TabIndex = 0;
            // 
            // btnSaveProfileEmployee
            // 
            this.btnSaveProfileEmployee.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnSaveProfileEmployee.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnSaveProfileEmployee.Depth = 0;
            this.btnSaveProfileEmployee.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSaveProfileEmployee.HighEmphasis = true;
            this.btnSaveProfileEmployee.Icon = null;
            this.btnSaveProfileEmployee.Location = new System.Drawing.Point(469, 6);
            this.btnSaveProfileEmployee.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnSaveProfileEmployee.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnSaveProfileEmployee.Name = "btnSaveProfileEmployee";
            this.btnSaveProfileEmployee.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnSaveProfileEmployee.Size = new System.Drawing.Size(148, 37);
            this.btnSaveProfileEmployee.TabIndex = 1;
            this.btnSaveProfileEmployee.Text = "Сохранить привязку";
            this.btnSaveProfileEmployee.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnSaveProfileEmployee.UseAccentColor = false;
            this.btnSaveProfileEmployee.UseVisualStyleBackColor = true;
            this.btnSaveProfileEmployee.Click += new System.EventHandler(this.btnSaveProfileEmployee_Click);
            // 
            // btnProfileChangePassword
            // 
            this.btnProfileChangePassword.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnProfileChangePassword.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnProfileChangePassword.Depth = 0;
            this.btnProfileChangePassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnProfileChangePassword.HighEmphasis = true;
            this.btnProfileChangePassword.Icon = null;
            this.btnProfileChangePassword.Location = new System.Drawing.Point(4, 171);
            this.btnProfileChangePassword.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnProfileChangePassword.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnProfileChangePassword.Name = "btnProfileChangePassword";
            this.btnProfileChangePassword.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnProfileChangePassword.Size = new System.Drawing.Size(619, 43);
            this.btnProfileChangePassword.TabIndex = 3;
            this.btnProfileChangePassword.Text = "Сменить пароль";
            this.btnProfileChangePassword.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnProfileChangePassword.UseAccentColor = false;
            this.btnProfileChangePassword.UseVisualStyleBackColor = true;
            this.btnProfileChangePassword.Click += new System.EventHandler(this.btnProfileChangePassword_Click);
            // 
            // lblProfileTelegramStatus
            // 
            this.lblProfileTelegramStatus.AutoSize = true;
            this.lblProfileTelegramStatus.Depth = 0;
            this.lblProfileTelegramStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblProfileTelegramStatus.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblProfileTelegramStatus.Location = new System.Drawing.Point(3, 220);
            this.lblProfileTelegramStatus.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblProfileTelegramStatus.Name = "lblProfileTelegramStatus";
            this.lblProfileTelegramStatus.Size = new System.Drawing.Size(621, 55);
            this.lblProfileTelegramStatus.TabIndex = 4;
            this.lblProfileTelegramStatus.Text = "lblProfileTelegramStatus";
            this.lblProfileTelegramStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel49
            // 
            this.tableLayoutPanel49.ColumnCount = 2;
            this.tableLayoutPanel49.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel49.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel49.Controls.Add(this.btnGenerateTelegramCode, 0, 0);
            this.tableLayoutPanel49.Controls.Add(this.btnUnlinkTelegram, 1, 0);
            this.tableLayoutPanel49.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel49.Location = new System.Drawing.Point(3, 278);
            this.tableLayoutPanel49.Name = "tableLayoutPanel49";
            this.tableLayoutPanel49.RowCount = 1;
            this.tableLayoutPanel49.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel49.Size = new System.Drawing.Size(621, 49);
            this.tableLayoutPanel49.TabIndex = 5;
            // 
            // btnGenerateTelegramCode
            // 
            this.btnGenerateTelegramCode.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnGenerateTelegramCode.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnGenerateTelegramCode.Depth = 0;
            this.btnGenerateTelegramCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnGenerateTelegramCode.HighEmphasis = true;
            this.btnGenerateTelegramCode.Icon = null;
            this.btnGenerateTelegramCode.Location = new System.Drawing.Point(4, 6);
            this.btnGenerateTelegramCode.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnGenerateTelegramCode.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnGenerateTelegramCode.Name = "btnGenerateTelegramCode";
            this.btnGenerateTelegramCode.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnGenerateTelegramCode.Size = new System.Drawing.Size(302, 37);
            this.btnGenerateTelegramCode.TabIndex = 0;
            this.btnGenerateTelegramCode.Text = "Получить код для Telegram";
            this.btnGenerateTelegramCode.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnGenerateTelegramCode.UseAccentColor = false;
            this.btnGenerateTelegramCode.UseVisualStyleBackColor = true;
            this.btnGenerateTelegramCode.Click += new System.EventHandler(this.btnGenerateTelegramCode_Click);
            // 
            // btnUnlinkTelegram
            // 
            this.btnUnlinkTelegram.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnUnlinkTelegram.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnUnlinkTelegram.Depth = 0;
            this.btnUnlinkTelegram.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnUnlinkTelegram.HighEmphasis = true;
            this.btnUnlinkTelegram.Icon = null;
            this.btnUnlinkTelegram.Location = new System.Drawing.Point(314, 6);
            this.btnUnlinkTelegram.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnUnlinkTelegram.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnUnlinkTelegram.Name = "btnUnlinkTelegram";
            this.btnUnlinkTelegram.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnUnlinkTelegram.Size = new System.Drawing.Size(303, 37);
            this.btnUnlinkTelegram.TabIndex = 1;
            this.btnUnlinkTelegram.Text = "Отвязать";
            this.btnUnlinkTelegram.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnUnlinkTelegram.UseAccentColor = false;
            this.btnUnlinkTelegram.UseVisualStyleBackColor = true;
            this.btnUnlinkTelegram.Click += new System.EventHandler(this.btnUnlinkTelegram_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 780);
            this.Controls.Add(this.labelCurrentUser);
            this.Controls.Add(this.materialTabControl1);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnAuthAction);
            this.DrawerShowIconsWhenHidden = true;
            this.DrawerTabControl = this.materialTabControl1;
            this.DrawerUseColors = true;
            this.DrawerWidth = 340;
            this.FormStyle = MaterialSkin.Controls.MaterialForm.FormStyles.ActionBar_64;
            this.Name = "Form1";
            this.Padding = new System.Windows.Forms.Padding(3, 88, 3, 3);
            this.Text = "Производственный план";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Shown += new System.EventHandler(this.Form1_Shown);
            this.materialTabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridPlanning)).EndInit();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPlan)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tableLayoutPanel24.ResumeLayout(false);
            this.tableLayoutPanel25.ResumeLayout(false);
            this.tableLayoutPanel25.PerformLayout();
            this.tableLayoutPanel26.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridViewAbsence)).EndInit();
            this.tabPage4.ResumeLayout(false);
            this.tableLayoutPanel19.ResumeLayout(false);
            this.tableLayoutPanel30.ResumeLayout(false);
            this.tableLayoutPanel31.ResumeLayout(false);
            this.tableLayoutPanel31.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.tableLayoutPanel23.ResumeLayout(false);
            this.tableLayoutPanel20.ResumeLayout(false);
            this.tableLayoutPanel32.ResumeLayout(false);
            this.tableLayoutPanel32.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridEmployeeCalendar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridEmployeeOverrides)).EndInit();
            this.tableLayoutPanel33.ResumeLayout(false);
            this.tableLayoutPanel33.PerformLayout();
            this.tableLayoutPanel34.ResumeLayout(false);
            this.tableLayoutPanel34.PerformLayout();
            this.tabPage5.ResumeLayout(false);
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            this.tableLayoutPanel15.ResumeLayout(false);
            this.tableLayoutPanel15.PerformLayout();
            this.tableLayoutPanel16.ResumeLayout(false);
            this.tableLayoutPanel16.PerformLayout();
            this.tabPage6.ResumeLayout(false);
            this.tableLayoutPanel22.ResumeLayout(false);
            this.materialTabControl2.ResumeLayout(false);
            this.tabPageShiftSchedule.ResumeLayout(false);
            this.tableLayoutPanel8.ResumeLayout(false);
            this.tableLayoutPanel9.ResumeLayout(false);
            this.tableLayoutPanel9.PerformLayout();
            this.tableLayoutPanel10.ResumeLayout(false);
            this.tableLayoutPanel10.PerformLayout();
            this.tableLayoutPanel11.ResumeLayout(false);
            this.tableLayoutPanel11.PerformLayout();
            this.tableLayoutPanel12.ResumeLayout(false);
            this.tableLayoutPanel12.PerformLayout();
            this.tableLayoutPanel13.ResumeLayout(false);
            this.tableLayoutPanel13.PerformLayout();
            this.tableLayoutPanel14.ResumeLayout(false);
            this.tableLayoutPanel14.PerformLayout();
            this.tabPageAbsenceType.ResumeLayout(false);
            this.tableLayoutPanel17.ResumeLayout(false);
            this.tableLayoutPanel18.ResumeLayout(false);
            this.tableLayoutPanel21.ResumeLayout(false);
            this.tableLayoutPanel21.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAbsences)).EndInit();
            this.tabPagePositions.ResumeLayout(false);
            this.tableLayoutPanel27.ResumeLayout(false);
            this.tableLayoutPanel28.ResumeLayout(false);
            this.tableLayoutPanel29.ResumeLayout(false);
            this.tableLayoutPanel29.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPositions)).EndInit();
            this.tabPageContact.ResumeLayout(false);
            this.tableLayoutPanel35.ResumeLayout(false);
            this.tableLayoutPanel36.ResumeLayout(false);
            this.tableLayoutPanel37.ResumeLayout(false);
            this.tableLayoutPanel37.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewContact)).EndInit();
            this.tabPageViewPage.ResumeLayout(false);
            this.tableLayoutPanel41.ResumeLayout(false);
            this.tableLayoutPanel42.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridTabPermissions)).EndInit();
            this.tabPage7.ResumeLayout(false);
            this.tableLayoutPanel38.ResumeLayout(false);
            this.tableLayoutPanel39.ResumeLayout(false);
            this.tableLayoutPanel40.ResumeLayout(false);
            this.tableLayoutPanel40.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridUsersModeration)).EndInit();
            this.tabPage8.ResumeLayout(false);
            this.tableLayoutPanel43.ResumeLayout(false);
            this.tableLayoutPanel44.ResumeLayout(false);
            this.tableLayoutPanel45.ResumeLayout(false);
            this.tableLayoutPanel45.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDrafts)).EndInit();
            this.tabPage9.ResumeLayout(false);
            this.tableLayoutPanel46.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridMyUpcomingShifts)).EndInit();
            this.tableLayoutPanel47.ResumeLayout(false);
            this.tableLayoutPanel47.PerformLayout();
            this.tableLayoutPanel48.ResumeLayout(false);
            this.tableLayoutPanel48.PerformLayout();
            this.tableLayoutPanel49.ResumeLayout(false);
            this.tableLayoutPanel49.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private MaterialSkin.Controls.MaterialComboBox planComboBoxYear;
        private MaterialSkin.Controls.MaterialComboBox planComboBoxMonth;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private MaterialSkin.Controls.MaterialButton materialButton1;
        private DoubleBufferedDataGridView dataGridViewPlan;
        private ImageList imageList;
        private MaterialSkin.Controls.MaterialComboBox workPlanAreaComboBox;
        private MaterialSkin.Controls.MaterialComboBox workPlanEquipComboBox;
        private TabPage tabPage4;
        private TabPage tabPage5;
        private TabPage tabPage6;
        private TabPage tabPage7;
        private TableLayoutPanel tableLayoutPanel5;
        private TableLayoutPanel tableLayoutPanel6;
        private TableLayoutPanel tableLayoutPanel7;
        private MaterialSkin.Controls.MaterialLabel materialLabel1;
        private MaterialSkin.Controls.MaterialLabel materialLabel2;
        private MaterialSkin.Controls.MaterialCheckbox materialCheckbox1;
        private MaterialSkin.Controls.MaterialCheckbox materialCheckbox2;
        private MaterialSkin.Controls.MaterialCheckbox materialCheckbox3;
        private MaterialSkin.Controls.MaterialCheckbox materialCheckbox4;
        private MaterialSkin.Controls.MaterialCheckbox materialCheckbox5;
        private MaterialSkin.Controls.MaterialCheckbox materialCheckbox6;
        private MaterialSkin.Controls.MaterialCheckbox materialCheckbox7;
        private MaterialSkin.Controls.MaterialCheckbox materialCheckbox8;
        private MaterialSkin.Controls.MaterialCheckbox materialCheckbox9;
        private MaterialSkin.Controls.MaterialListBox listBoxAreas;
        private DoubleBufferedDataGridView dataGridPlanning;
        private MaterialSkin.Controls.MaterialComboBox planComboBoxAreas;
        private MaterialSkin.Controls.MaterialButton materialButton2;
        private TabPage tabPage3;
        private TableLayoutPanel tableLayoutPanel8;
        private TableLayoutPanel tableLayoutPanel9;
        private TableLayoutPanel tableLayoutPanel10;
        private MaterialSkin.Controls.MaterialButton buttonShiftAdd;
        private MaterialSkin.Controls.MaterialListView listViewShiftsDef;
        private ColumnHeader ColumnHeader1;
        private ColumnHeader ColumnHeader2;
        private ColumnHeader ColumnHeader3;
        private ColumnHeader ColumnHeader4;
        private ColumnHeader ColumnHeader5;
        private MaterialSkin.Controls.MaterialLabel materialLabel3;
        private TableLayoutPanel tableLayoutPanel11;
        private TableLayoutPanel tableLayoutPanel12;
        private MaterialSkin.Controls.MaterialListView listViewShiftCycle;
        private ColumnHeader columnHeader21;
        private ColumnHeader columnHeader22;
        private ColumnHeader columnHeader23;
        private ColumnHeader columnHeader24;
        private MaterialSkin.Controls.MaterialButton buttonTemplateAdd;
        private TableLayoutPanel tableLayoutPanel13;
        private TableLayoutPanel tableLayoutPanel14;
        private MaterialSkin.Controls.MaterialListView listViewShiftTemplate;
        private ColumnHeader columnHeader31;
        private ColumnHeader columnHeader32;
        private ColumnHeader columnHeader33;
        private ColumnHeader columnHeader34;
        private MaterialSkin.Controls.MaterialButton buttonBrigadeAdd;
        private MaterialSkin.Controls.MaterialButton buttonShiftEdit;
        private MaterialSkin.Controls.MaterialButton buttonShiftDelete;
        private MaterialSkin.Controls.MaterialButton buttonTemplateDelete;
        private MaterialSkin.Controls.MaterialButton buttonTemplateEdit;
        private MaterialSkin.Controls.MaterialButton buttonBrigadeDelete;
        private MaterialSkin.Controls.MaterialButton buttonBrigadeEdit;
        private TableLayoutPanel tableLayoutPanel15;
        private TableLayoutPanel tableLayoutPanel16;
        private MaterialSkin.Controls.MaterialButton buttonAreaMoveDown;
        private MaterialSkin.Controls.MaterialButton buttonAreaMoveUp;
        private MaterialSkin.Controls.MaterialButton buttonAreaDelete;
        private MaterialSkin.Controls.MaterialButton buttonAreaEdit;
        private MaterialSkin.Controls.MaterialButton buttonAreaAdd;
        private MaterialSkin.Controls.MaterialButton buttonEquipMoveDown;
        private MaterialSkin.Controls.MaterialButton buttonEquipMoveUp;
        private MaterialSkin.Controls.MaterialButton buttonEquipDelete;
        private MaterialSkin.Controls.MaterialButton buttonEquipEdit;
        private MaterialSkin.Controls.MaterialButton buttonEquipAdd;
        private MaterialSkin.Controls.MaterialListView listViewEquips;
        private ColumnHeader columnHeader11;
        private ColumnHeader columnHeader12;
        private ColumnHeader columnHeader15;
        private ColumnHeader columnHeader16;
        private ColumnHeader columnHeader6;
        private TableLayoutPanel tableLayoutPanel19;
        private MaterialSkin.Controls.MaterialListBox listBoxUsers;
        private TableLayoutPanel tableLayoutPanel20;
        private MaterialSkin.Controls.MaterialTextBox textBoxUserLastName;
        private MaterialSkin.Controls.MaterialTextBox textBoxUserFirstName;
        private MaterialSkin.Controls.MaterialTextBox textBoxUserPatronymic;
        private MaterialSkin.Controls.MaterialTextBox textBoxUserContactPhone;
        private MaterialSkin.Controls.MaterialTextBox textBoxUserStatus;
        private MaterialSkin.Controls.MaterialTextBox textBoxUserPosition;
        private MaterialSkin.Controls.MaterialTextBox textBoxUserAssigmentArea;
        private MaterialSkin.Controls.MaterialTextBox textBoxUserAssigmentEquip;
        private MaterialSkin.Controls.MaterialTextBox textBoxUserSchedule;
        private MaterialSkin.Controls.MaterialButton materialButtonUserViewFullCard;
        private MaterialSkin.Controls.MaterialButton materialButtonUserAdd;
        private MaterialSkin.Controls.MaterialComboBox comboBoxUserPosition;
        private TableLayoutPanel tableLayoutPanel24;
        private TableLayoutPanel tableLayoutPanel25;
        private MaterialSkin.Controls.MaterialComboBox comboBoxAbsenceYear;
        private MaterialSkin.Controls.MaterialComboBox comboBoxAbsenceMonth;
        private MaterialSkin.Controls.MaterialButton buttonAbsenceCurrentMonth;
        private MaterialSkin.Controls.MaterialButton buttonAbsenceNew;
        private TableLayoutPanel tableLayoutPanel26;
        private DoubleBufferedDataGridView gridViewAbsence;
        private MaterialSkin.Controls.MaterialButton buttonAbsenceDelete;
        private MaterialSkin.Controls.MaterialButton buttonUserAbsenceAdd;
        private MaterialSkin.Controls.MaterialTabControl materialTabControl2;
        private TabPage tabPageShiftSchedule;
        private TabPage tabPageAbsenceType;
        private TabPage tabPagePositions;
        private TableLayoutPanel tableLayoutPanel17;
        private TableLayoutPanel tableLayoutPanel18;
        private TableLayoutPanel tableLayoutPanel21;
        private MaterialSkin.Controls.MaterialButton materialButtonAbsencesTypeAdd;
        private MaterialSkin.Controls.MaterialButton materialButtonAbsencesTypeEdit;
        private MaterialSkin.Controls.MaterialButton materialButtonAbsencesTypeDeactivate;
        private MaterialSkin.Controls.MaterialButton materialButtonAbsencesTypeDelete;
        private MaterialSkin.Controls.MaterialSwitch materialSwitchAbsencesTypeShowAll;
        private DoubleBufferedDataGridView dataGridViewAbsences;
        private TableLayoutPanel tableLayoutPanel22;
        private MaterialSkin.Controls.MaterialTabSelector materialTabSelector1;
        private TableLayoutPanel tableLayoutPanel27;
        private TableLayoutPanel tableLayoutPanel28;
        private TableLayoutPanel tableLayoutPanel29;
        private MaterialSkin.Controls.MaterialButton materialButtonPositionAdd;
        private MaterialSkin.Controls.MaterialButton materialButtonPositionEdit;
        private MaterialSkin.Controls.MaterialButton materialButtonPositionDeactivate;
        private MaterialSkin.Controls.MaterialButton materialButtonPositionDelete;
        private MaterialSkin.Controls.MaterialSwitch materialSwitchShowAllPositions;
        private DoubleBufferedDataGridView dataGridViewPositions;
        private MaterialSkin.Controls.MaterialLabel materialLabel6;
        private MaterialSkin.Controls.MaterialLabel materialLabel7;
        private ColumnHeader columnHeader7;
        private ColumnHeader columnHeader8;
        private TableLayoutPanel tableLayoutPanel30;
        private TableLayoutPanel tableLayoutPanel31;
        private Panel panel1;
        private TableLayoutPanel tableLayoutPanel23;
        private TableLayoutPanel tableLayoutPanel32;
        private DoubleBufferedDataGridView gridEmployeeCalendar;
        private Label labelEmployeeCalendar;
        private DoubleBufferedDataGridView gridEmployeeOverrides;
        private MaterialSkin.Controls.MaterialButton btnToggleOverrideStatus;
        private TableLayoutPanel tableLayoutPanel33;
        private MaterialSkin.Controls.MaterialButton btnEmployeeCalendarPreview;
        private MaterialSkin.Controls.MaterialButton btnEmployeeCalendarNext;
        private MaterialSkin.Controls.MaterialButton btnEmployeeCalendarCurrent;
        private TableLayoutPanel tableLayoutPanel34;
        private MaterialSkin.Controls.MaterialButton btnToggleOverrideAdd;
        private TabPage tabPageContact;
        private TableLayoutPanel tableLayoutPanel35;
        private TableLayoutPanel tableLayoutPanel36;
        private TableLayoutPanel tableLayoutPanel37;
        private MaterialSkin.Controls.MaterialButton materialButtonContactAdd;
        private MaterialSkin.Controls.MaterialButton materialButtonContactEdit;
        private MaterialSkin.Controls.MaterialButton materialButtonContactDeactivate;
        private MaterialSkin.Controls.MaterialButton materialButtonContactDelete;
        private MaterialSkin.Controls.MaterialSwitch materialSwitchConatct;
        private DoubleBufferedDataGridView dataGridViewContact;
        private MaterialSkin.Controls.MaterialButton btnAuthAction;
        private MaterialSkin.Controls.MaterialButton btnLogout;
        private Label labelCurrentUser;
        private TabPage tabPage8;
        private TabPage tabPage9;
        private TabPage tabPageViewPage;
        private TableLayoutPanel tableLayoutPanel38;
        private TableLayoutPanel tableLayoutPanel39;
        private TableLayoutPanel tableLayoutPanel40;
        private MaterialSkin.Controls.MaterialButton btnApproveUser;
        private MaterialSkin.Controls.MaterialButton btnToggleBlockUser;
        private MaterialSkin.Controls.MaterialButton btnResetUserPassword;
        private MaterialSkin.Controls.MaterialButton btnDeleteUser;
        private DoubleBufferedDataGridView gridUsersModeration;
        private TableLayoutPanel tableLayoutPanel41;
        private TableLayoutPanel tableLayoutPanel42;
        private DoubleBufferedDataGridView gridTabPermissions;
        private TableLayoutPanel tableLayoutPanel43;
        private TableLayoutPanel tableLayoutPanel44;
        private TableLayoutPanel tableLayoutPanel45;
        private MaterialSkin.Controls.MaterialButton btnApproveDrafts;
        private MaterialSkin.Controls.MaterialButton btnRejectDrafts;
        private MaterialSkin.Controls.MaterialButton btnRefreshDrafts;
        private MaterialSkin.Controls.MaterialButton materialButton6;
        private DoubleBufferedDataGridView gridDrafts;
        private TableLayoutPanel tableLayoutPanel46;
        private DoubleBufferedDataGridView gridMyUpcomingShifts;
        private TableLayoutPanel tableLayoutPanel47;
        private MaterialSkin.Controls.MaterialTabControl materialTabControl1;
        private MaterialSkin.Controls.MaterialLabel lblProfileLogin;
        private MaterialSkin.Controls.MaterialLabel lblProfileRole;
        private TableLayoutPanel tableLayoutPanel48;
        private MaterialSkin.Controls.MaterialComboBox comboBoxProfileEmployee;
        private MaterialSkin.Controls.MaterialButton btnSaveProfileEmployee;
        private MaterialSkin.Controls.MaterialButton btnProfileChangePassword;
        private MaterialSkin.Controls.MaterialLabel lblProfileTelegramStatus;
        private TableLayoutPanel tableLayoutPanel49;
        private MaterialSkin.Controls.MaterialButton btnGenerateTelegramCode;
        private MaterialSkin.Controls.MaterialButton btnUnlinkTelegram;
    }
}

