using data;
using MaterialSkin.Controls;
using System;
using System.Windows.Forms;

namespace Production_planning
{
    public partial class FormAddContactType : MaterialForm
    {
        private readonly bool _isEdit;
        private readonly ContactTypeModel _model;

        public ContactTypeModel ResultModel { get; private set; }

        public FormAddContactType(ContactTypeModel model = null)
        {
            InitializeComponent();

            _isEdit = model != null;
            _model = model ?? new ContactTypeModel();

            this.Text = _isEdit ? "Редактирование дополнительного поля" : "Добавление дополнительного поля";
            btnSave.Text = _isEdit ? "Сохранить" : "Добавить";
        }

        private void FormAddContactType_Load(object sender, EventArgs e)
        {
            // Привязываем словарь форматов данных к MaterialComboBox
            comboBoxDataType.DataSource = new BindingSource(ContactTypeModel.DataTypeDisplayNames, null);
            comboBoxDataType.DisplayMember = "Value";
            comboBoxDataType.ValueMember = "Key";

            if (_isEdit)
            {
                textBoxFieldName.Text = _model.Name;
                textBoxDescription.Text = _model.Description;

                if (!string.IsNullOrEmpty(_model.DataType) && ContactTypeModel.DataTypeDisplayNames.ContainsKey(_model.DataType))
                {
                    comboBoxDataType.SelectedValue = _model.DataType;
                }
                else
                {
                    comboBoxDataType.SelectedIndex = 0;
                }

                // Для системного поля "phone" блокируем смену формата данных
                if (_model.Code == "phone")
                {
                    comboBoxDataType.Enabled = false;
                }
            }
            else
            {
                comboBoxDataType.SelectedIndex = 0; // По умолчанию "Текст (строка)"
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxFieldName.Text))
            {
                MessageBox.Show("Пожалуйста, укажите наименование поля!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                textBoxFieldName.Focus();
                return;
            }

            if (comboBoxDataType.SelectedValue == null)
            {
                MessageBox.Show("Выберите формат данных!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }

            ResultModel = new ContactTypeModel
            {
                Id = _model.Id,
                Code = _model.Code, // При создании сервис сгенерирует его сам, при редактировании сохранится старый
                Name = textBoxFieldName.Text.Trim(),
                DataType = comboBoxDataType.SelectedValue.ToString(),
                Description = textBoxDescription.Text.Trim(),
                IsActive = _isEdit ? _model.IsActive : true
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
