using AuthLib;

namespace TestApp;

public sealed class LoginForm : Form
{
    private readonly UserAuth _auth;
    private readonly TextBox _userTextBox;
    private readonly TextBox _passwordTextBox;
    private readonly Label _capsLabel;

    public LoginForm(UserAuth auth)
    {
        _auth = auth;
        Text = "АИС Отдел кадров";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(520, 250);

        var title = new Label
        {
            Text = "Введите имя пользователя и пароль",
            Font = new Font(Font.FontFamily, 10, FontStyle.Bold),
            AutoSize = true,
            Left = 120,
            Top = 20
        };

        var userLabel = new Label { Text = "Имя пользователя", Left = 30, Top = 70, AutoSize = true };
        _userTextBox = new TextBox { Left = 170, Top = 66, Width = 300 };

        var passwordLabel = new Label { Text = "Пароль", Left = 30, Top = 110, AutoSize = true };
        _passwordTextBox = new TextBox { Left = 170, Top = 106, Width = 300, PasswordChar = '*' };
        _passwordTextBox.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                TryLogin();
            }
        };

        var loginButton = new Button { Text = "Вход", Left = 170, Top = 160, Width = 90 };
        loginButton.Click += (_, _) => TryLogin();
        var cancelButton = new Button { Text = "Отмена", Left = 380, Top = 160, Width = 90 };
        cancelButton.Click += (_, _) => Close();

        _capsLabel = new Label { Left = 170, Top = 205, AutoSize = true };
        UpdateCapsState();
        _passwordTextBox.KeyUp += (_, _) => UpdateCapsState();

        Controls.AddRange(
        [
            title,
            userLabel,
            _userTextBox,
            passwordLabel,
            _passwordTextBox,
            loginButton,
            cancelButton,
            _capsLabel
        ]);
    }

    public AuthorizedUser? AuthorizedUser { get; private set; }

    private void TryLogin()
    {
        if (_auth.TryAuthorize(_userTextBox.Text.Trim(), _passwordTextBox.Text, out var user))
        {
            AuthorizedUser = user;
            DialogResult = DialogResult.OK;
            Close();
            return;
        }

        MessageBox.Show("Неверное имя пользователя или пароль.", "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void UpdateCapsState()
    {
        _capsLabel.Text = Control.IsKeyLocked(Keys.CapsLock)
            ? "Клавиша CapsLock нажата"
            : "Клавиша CapsLock выключена";
    }
}
