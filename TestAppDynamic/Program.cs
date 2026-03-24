using System.Reflection;

namespace TestAppDynamic;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            var authAssembly = Assembly.LoadFrom(Path.Combine(AppContext.BaseDirectory, "AuthLib.dll"));
            var menuAssembly = Assembly.LoadFrom(Path.Combine(AppContext.BaseDirectory, "MenuLib.dll"));

            using var login = new LoginForm(authAssembly);
            if (login.ShowDialog() != DialogResult.OK || login.LoginResult is null)
            {
                return;
            }

            Application.Run(new MainForm(menuAssembly, login.LoginResult));
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось запустить приложение: {ex.Message}",
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
