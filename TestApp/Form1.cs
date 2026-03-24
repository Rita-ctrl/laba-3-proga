using AuthLib;
using MenuLib;

namespace TestApp;

public partial class Form1 : Form
{
    private readonly AuthorizedUser _user;
    private readonly Label _statusLabel;

    public Form1(AuthorizedUser user)
    {
        _user = user;
        InitializeComponent();

        _statusLabel = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font(Font.FontFamily, 12),
            Text = $"Пользователь: {_user.UserName}"
        };
        Controls.Add(_statusLabel);
        _statusLabel.BringToFront();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        var builder = new MenuBuilder("menu.txt");
        builder.Build(menuStrip1, _user.StatusByItem, OnMenuAction);
    }

    private void OnMenuAction(string caption, string handlerName)
    {
        _statusLabel.Text = $"Выбрано: {caption}";
        var method = GetType().GetMethod(handlerName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        if (method is not null)
        {
            method.Invoke(this, null);
            return;
        }

        MessageBox.Show($"Обработчик '{handlerName}' не найден.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void Others() => Notify("Разное");
    private void Stuff() => Notify("Сотрудники");
    private void Orders() => Notify("Приказы");
    private void Docs() => Notify("Документы");
    private void Departs() => Notify("Справочники/Отделы");
    private void Towns() => Notify("Справочники/Города");
    private void Posts() => Notify("Справочники/Должности");
    private void Window() => Notify("Окно");
    private void Help() => Notify("Справка");
    private void Content() => Notify("Справка/Оглавление");
    private void About() => Notify("Справка/О программе");

    private static void Notify(string itemName)
    {
        MessageBox.Show($"Обработан пункт: {itemName}", "Menu handler", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
