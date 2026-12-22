using data;
using database;
using MaterialSkin.Controls;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Production_planning
{
    public enum AuthFormMode
    {
        Login,
        Register,
        ChangePassword
    }

    public partial class FormAuth : MaterialForm
    {
        private AuthFormMode _mode;
        private readonly ConnectionParameter _param = new ConnectionParameter();

        public FormAuth(AuthFormMode initialMode = AuthFormMode.Login)
        {
            InitializeComponent();
            _mode = initialMode;
        }

        private async void FormAuth_Load(object sender, EventArgs e)
        {
            await ApplyModeUIAsync();
        }

        /// <summary>
        /// Переключает видимость полей и подписи в зависимости от текущего режима
        /// </summary>
        private async Task ApplyModeUIAsync()
        {
            textBoxFirst.Text = string.Empty;
            textBoxPassword.Text = string.Empty;
            textBoxConfirmPassword.Text = string.Empty;

            checkBoxRememberMe.Visible = (_mode == AuthFormMode.Login);

            switch (_mode)
            {
                case AuthFormMode.Login:
                    this.Text = "Вход в систему";
                    textBoxFirst.Hint = "Логин";
                    textBoxFirst.Password = false;

                    textBoxPassword.Hint = "Пароль";

                    textBoxConfirmPassword.Visible = false;
                    comboBoxEmployees.Visible = false;

                    btnSubmit.Text = "Войти";
                    btnSwitchMode.Text = "Регистрация";
                    btnSwitchMode.Visible = true;
                    break;

                case AuthFormMode.Register:
                    var authService = new AuthService(_param.GetMySQLConnectionString());
                    bool isFirstAdmin = await authService.IsFirstUserSetupAsync();

                    this.Text = isFirstAdmin ? "Создание администратора системы" : "Регистрация нового пользователя";
                    textBoxFirst.Hint = "Придумайте логин";
                    textBoxFirst.Password = false;

                    textBoxPassword.Hint = "Пароль";
                    textBoxConfirmPassword.Hint = "Подтвердите пароль";
                    textBoxConfirmPassword.Visible = true;
                    checkBoxRememberMe.Visible = false;

                    if (isFirstAdmin)
                    {
                        // Для первого администратора список сотрудников не нужен и скрыт
                        comboBoxEmployees.Visible = false;
                    }
                    else
                    {
                        comboBoxEmployees.Visible = true;
                        await LoadFreeEmployeesAsync();
                    }

                    btnSubmit.Text = isFirstAdmin ? "Создать администратора" : "Зарегистрироваться";
                    btnSwitchMode.Text = "Назад ко входу";
                    btnSwitchMode.Visible = true;
                    break;

                case AuthFormMode.ChangePassword:
                    this.Text = $"Смена пароля ({UserSession.Login})";
                    textBoxFirst.Hint = "Текущий пароль";
                    textBoxFirst.Password = true; // Скрываем ввод старого пароля точками

                    textBoxPassword.Hint = "Новый пароль";

                    textBoxConfirmPassword.Hint = "Подтвердите новый пароль";
                    textBoxConfirmPassword.Visible = true;

                    comboBoxEmployees.Visible = false;

                    btnSubmit.Text = "Изменить пароль";
                    btnSwitchMode.Visible = false; // При смене пароля переключатель на регистрацию не нужен
                    break;
            }
        }

        private async Task LoadFreeEmployeesAsync()
        {
            try
            {
                var authService = new AuthService(_param.GetMySQLConnectionString());
                var employees = await authService.GetAvailableEmployeesForRegisterAsync();

                comboBoxEmployees.DataSource = employees;
                comboBoxEmployees.DisplayMember = "DisplayText";
                comboBoxEmployees.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки списка сотрудников: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Переключение между Входом и Регистрацией
        private async void btnSwitchMode_Click(object sender, EventArgs e)
        {
            _mode = (_mode == AuthFormMode.Login) ? AuthFormMode.Register : AuthFormMode.Login;
            await ApplyModeUIAsync();
        }

        // Главная кнопка действия
        private async void btnSubmit_Click(object sender, EventArgs e)
        {
            var authService = new AuthService(_param.GetMySQLConnectionString());

            try
            {
                btnSubmit.Enabled = false;

                if (_mode == AuthFormMode.Login)
                {
                    var result = await authService.LoginAsync(textBoxFirst.Text, textBoxPassword.Text, checkBoxRememberMe.Checked);

                    if (result.IsSuccess)
                    {
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show(result.ErrorMessage, "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else if (_mode == AuthFormMode.Register)
                {
                    if (textBoxPassword.Text != textBoxConfirmPassword.Text)
                    {
                        MessageBox.Show("Пароль и подтверждение пароля не совпадают!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Проверяем выбор сотрудника ТОЛЬКО если список видим (т.е. это не первый администратор)
                    ulong? empId = null;
                    if (comboBoxEmployees.Visible)
                    {
                        if (comboBoxEmployees.SelectedValue == null)
                        {
                            MessageBox.Show("Выберите себя из списка сотрудников!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        empId = (ulong)comboBoxEmployees.SelectedValue;
                    }

                    var result = await authService.RegisterUserAsync(textBoxFirst.Text, textBoxPassword.Text, empId);

                    if (result.IsSuccess)
                    {
                        MessageBox.Show(result.ErrorMessage, "Регистрация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        string registeredLogin = textBoxFirst.Text.Trim();
                        _mode = AuthFormMode.Login;
                        await ApplyModeUIAsync();
                        textBoxFirst.Text = registeredLogin;
                        textBoxPassword.Focus();
                    }
                    else
                    {
                        MessageBox.Show(result.ErrorMessage, "Ошибка регистрации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else if (_mode == AuthFormMode.ChangePassword)
                {
                    if (textBoxPassword.Text != textBoxConfirmPassword.Text)
                    {
                        MessageBox.Show("Новый пароль и его подтверждение не совпадают!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var result = await authService.ChangePasswordAsync(UserSession.UserId, textBoxFirst.Text, textBoxPassword.Text);
                    if (result.IsSuccess)
                    {
                        MessageBox.Show(result.ErrorMessage, "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show(result.ErrorMessage, "Ошибка смены пароля", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            finally
            {
                btnSubmit.Enabled = true;
            }
        }

        private async void btnSwitchMode_CheckedChanged(object sender, EventArgs e)
        {
            _mode = (_mode == AuthFormMode.Login) ? AuthFormMode.Register : AuthFormMode.Login;
            await ApplyModeUIAsync();
        }

        private void materialButton2_Click(object sender, EventArgs e)
        {

        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            btnSwitchMode.Checked = false;
            buttonLogin.UseAccentColor = true;
            buttonRegistration.UseAccentColor = false;
        }

        private void buttonRegistration_Click(object sender, EventArgs e)
        {
            btnSwitchMode.Checked = true;
            buttonLogin.UseAccentColor = false;
            buttonRegistration.UseAccentColor = true;
        }
    }
}
