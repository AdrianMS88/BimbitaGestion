using BimbitaGestion.UI.Forms;

namespace BimbitaGestion.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                using LoginForm login = new();

                // Mostrar formulario de inicio de sesión.
                if (login.ShowDialog() != DialogResult.OK)
                    return;

                // Acceso al formulario principal.
                Application.Run(new Form1());

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error de aplicación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}