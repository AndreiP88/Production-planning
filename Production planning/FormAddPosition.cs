using data;
using MaterialSkin.Controls;
using System;
using System.Windows.Forms;

namespace Production_planning
{
    public partial class FormAddPosition : MaterialForm
    {
        private readonly bool _isEdit;
        private readonly PositionModel _model;

        // Готовая заполненная модель, которую заберет главная форма после нажатия "Сохранить"
        public PositionModel ResultModel { get; private set; }

        public FormAddPosition(PositionModel model = null)
        {
            InitializeComponent();

            _isEdit = model != null;
            _model = model ?? new PositionModel();

            this.Text = _isEdit ? "Редактирование должности" : "Добавление новой должности";
            btnSave.Text = _isEdit ? "Сохранить" : "Добавить";
        }

        private void FormAddPosition_Load(object sender, EventArgs e)
        {
            // Привязываем словарь ролей к MaterialComboBox
            // Key = системное имя для БД ("worker"), Value = русский текст ("Рабочий (Исполнитель)")
            comboBoxSystemRole.DataSource = new BindingSource(PositionModel.RoleDisplayNames, null);
            comboBoxSystemRole.DisplayMember = "Value";
            comboBoxSystemRole.ValueMember = "Key";

            if (_isEdit)
            {
                textBoxPositionName.Text = _model.Name;
                textBoxDescription.Text = _model.Description;

                // Выбираем в комбобоксе текущую роль редактируемой должности
                if (!string.IsNullOrEmpty(_model.SystemRole) && PositionModel.RoleDisplayNames.ContainsKey(_model.SystemRole))
                {
                    comboBoxSystemRole.SelectedValue = _model.SystemRole;
                }
                else
                {
                    comboBoxSystemRole.SelectedIndex = 0;
                }
            }
            else
            {
                // При создании новой должности по умолчанию ставим роль "worker" (первая в словаре)
                comboBoxSystemRole.SelectedIndex = 0;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Проверка заполнения обязательного поля
            if (string.IsNullOrWhiteSpace(textBoxPositionName.Text))
            {
                MessageBox.Show("Пожалуйста, укажите наименование должности!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None; // Не даем форме закрыться
                textBoxPositionName.Focus();
                return;
            }

            if (comboBoxSystemRole.SelectedValue == null)
            {
                MessageBox.Show("Выберите уровень доступа (системную роль)!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }

            // Собираем итоговую модель
            ResultModel = new PositionModel
            {
                Id = _model.Id,
                Name = textBoxPositionName.Text.Trim(),
                SystemRole = comboBoxSystemRole.SelectedValue.ToString(), // Забираем "worker", "master" или "chief"
                Description = textBoxDescription.Text.Trim(),
                IsActive = _isEdit ? _model.IsActive : true
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

        }
    }
}
