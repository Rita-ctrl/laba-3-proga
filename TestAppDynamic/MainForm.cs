using System.Reflection;

namespace TestAppDynamic;

public sealed class MainForm : Form
{
    private readonly Assembly _menuAssembly;
    private readonly LoginResult _login;
    private readonly MenuStrip _menuStrip;
    private readonly Label _status;

    public MainForm(Assembly menuAssembly, LoginResult login)
    {
        _menuAssembly = menuAssembly;
        _login = login;

        Text = "АИС Отдел кадров - явное связывание";
        StartPosition = FormStartPosition.CenterScreen;
        Width = 900;
        Height = 520;

        _menuStrip = new MenuStrip { Dock = DockStyle.Top };
        Controls.Add(_menuStrip);

        _status = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font(Font.FontFamily, 12),
            Text = $"Пользователь: {_login.UserName}"
        };
        Controls.Add(_status);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        var builderType = _menuAssembly.GetType("MenuLib.MenuBuilder")
            ?? throw new InvalidOperationException("Тип MenuLib.MenuBuilder не найден в MenuLib.dll.");

        var builder = Activator.CreateInstance(builderType, "menu.txt")
            ?? throw new InvalidOperationException("Не удалось создать MenuBuilder.");

        var buildMethod = builderType.GetMethod("Build")
            ?? throw new InvalidOperationException("Метод Build не найден.");

        Action<string, string> callback = OnMenuAction;
        buildMethod.Invoke(builder, [_menuStrip, _login.StatusByItem, callback]);
    }

    private void OnMenuAction(string caption, string handlerName)
    {
        _status.Text = $"Выбрано: {caption}";
        MessageBox.Show(
            $"Обработчик: {handlerName}\nПункт: {caption}",
            "Menu handler",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}
