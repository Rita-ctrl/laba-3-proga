using System.Reflection;

namespace TestAppDynamic;

public sealed class LoginForm : Form
{
    private readonly object _authService;
    private readonly MethodInfo _tryAuthorizeMethod;
    private readonly TextBox _userTextBox;
    private readonly TextBox _passwordTextBox;

    public LoginForm(Assembly authAssembly)
    {
        var authType = authAssembly.GetType("AuthLib.UserAuth")
            ?? throw new InvalidOperationException("Тип AuthLib.UserAuth не найден в AuthLib.dll.");

        _authService = Activator.CreateInstance(authType, "USERS.txt")
            ?? throw new InvalidOperationException("Не удалось создать экземпляр UserAuth.");

        _tryAuthorizeMethod = authType.GetMethod("TryAuthorize")
            ?? throw new InvalidOperationException("Метод TryAuthorize не найден.");

        Text = "АИС Отдел кадров";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(520, 220);

        Controls.Add(new Label
        {
            Text = "Введите имя пользователя и пароль",
            Left = 120,
            Top = 20,
            AutoSize = true,
            Font = new Font(Font.FontFamily, 10, FontStyle.Bold)
        });

        Controls.Add(new Label { Text = "Имя пользователя", Left = 30, Top = 70, AutoSize = true });
        _userTextBox = new TextBox { Left = 170, Top = 66, Width = 300 };
        Controls.Add(_userTextBox);

        Controls.Add(new Label { Text = "Пароль", Left = 30, Top = 110, AutoSize = true });
        _passwordTextBox = new TextBox { Left = 170, Top = 106, Width = 300, PasswordChar = '*' };
        _passwordTextBox.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                TryLogin();
            }
        };
        Controls.Add(_passwordTextBox);

        var loginButton = new Button { Text = "Вход", Left = 170, Top = 160, Width = 90 };
        loginButton.Click += (_, _) => TryLogin();
        var cancelButton = new Button { Text = "Отмена", Left = 380, Top = 160, Width = 90 };
        cancelButton.Click += (_, _) => Close();
        Controls.Add(loginButton);
        Controls.Add(cancelButton);
    }

    public LoginResult? LoginResult { get; private set; }

    private void TryLogin()
    {
        var args = new object?[] { _userTextBox.Text.Trim(), _passwordTextBox.Text, null };
        var ok = (bool)(_tryAuthorizeMethod.Invoke(_authService, args) ?? false);

        if (!ok || args[2] is null)
        {
            MessageBox.Show("Неверное имя пользователя или пароль.", "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var authorizedUser = args[2]!;
        var userType = authorizedUser.GetType();
        var userName = userType.GetProperty("UserName")?.GetValue(authorizedUser)?.ToString() ?? string.Empty;
        var statusDict = userType.GetProperty("StatusByItem")?.GetValue(authorizedUser);

        LoginResult = new LoginResult(userName, statusDict!);
        DialogResult = DialogResult.OK;
        Close();
    }
}

public sealed class LoginResult
{
    public LoginResult(string userName, object statusByItem)
    {
        UserName = userName;
        StatusByItem = statusByItem;
    }

    public string UserName { get; }
    public object StatusByItem { get; }
}
