namespace TestApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                var auth = new AuthLib.UserAuth("USERS.txt");
                using var login = new LoginForm(auth);
                if (login.ShowDialog() != DialogResult.OK || login.AuthorizedUser is null)
                {
                    return;
                }

                Application.Run(new Form1(login.AuthorizedUser));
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
}