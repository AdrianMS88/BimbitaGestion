using System;
using System.Windows.Forms;

using BimbitaGestion.Business.Services;

/*
 * 
 * Utilizaremos principalmente comentarios XML (/// <summary>) para documentar las clases y métodos,
 * y comentarios normales (//) para explicar las partes importantes del código.
 * 
*/

// Prueba de integración entre Jira y GitHub para HU-01.

namespace BimbitaGestion.UI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            // Inicializa los componentes visuales del formulario.
            InitializeComponent();

            // Asociamos el evento Load con el método
            // que comprobará la conexión al iniciar el formulario.
            this.Load += Form1_Load;
        }

        /// <summary>
        /// Evento que se ejecuta cuando se carga el formulario.
        /// Comprueba la conexión con la base de datos SQLite.
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                // Creamos una instancia del servicio de base de datos.
                DatabaseService servicio = new DatabaseService();

                // Comprobamos si la conexión se establece correctamente.
                if (servicio.ComprobarConexion())
                {
                    // Mostramos un mensaje informativo al usuario.
                    MessageBox.Show(
                        "Conexión con SQLite realizada correctamente.",
                        "Bimbita Gestión",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                // Si ocurre algún problema durante la conexión,
                // mostramos el mensaje de error correspondiente.
                MessageBox.Show(
                    ex.Message,
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
