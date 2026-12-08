using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using BimbitaGestion.Negocio.Servicio;
using BimbitaGestion.Datos.Modelos;

namespace BimbitaGestion.UI.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _authService = new();

        private TextBox txtUsuario = new();
        private TextBox txtContrasena = new();

        private Button btnAcceder = new();
        private Label lblMensaje = new();

        public Usuario? UsuarioAutenticado { get; private set; }

        public LoginForm()
        {
            ConfigurarFormulario();
        }

        private void LoginForm_load(object sender, EventArgs e)
        {
            // Inicialización del formulario.
        }

        private void ConfigurarFormulario()
        {
            Text = "Bimbita Gestión - Iniciar sesión";

            Size = new Size(450, 390);

            StartPosition = FormStartPosition.CenterScreen;

            FormBorderStyle = FormBorderStyle.FixedDialog;

            MaximizeBox = false;

            BackColor = Color.White;

            Label lblTitulo = new()
            {
                Text = "BIMBITA GESTIÓN",
                Font = new Font("Segoe UI", 19, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 55, 72),
                AutoSize = true,
                Location = new Point(95, 35)
            };

            Label lblSubtitulo = new()
            {
                Text = "Acceso al sistema",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(165, 75)
            };

            CrearCampo("Usuario", txtUsuario, 125);

            CrearCampo("Contraseña", txtContrasena, 195, true);

            btnAcceder = new Button
            {
                Text = "INICIAR SESIÓN",
                Location = new Point(105, 275),
                Size = new Size(220, 42),
                BackColor = Color.FromArgb(45, 55, 72),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnAcceder.FlatAppearance.BorderSize = 0;

            btnAcceder.Click += BtnAcceder_Click;

            lblMensaje = new Label
            {
                Location = new Point(45, 325),
                Size = new Size(350, 25),
                ForeColor = Color.Red,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Controls.Add(lblTitulo);
            Controls.Add(lblSubtitulo);
            Controls.Add(btnAcceder);
            Controls.Add(lblMensaje);

            AcceptButton = btnAcceder;
        }

        private void CrearCampo(
            string texto,
            TextBox campo,
            int posicionY,
            bool ocultar = false)
        {
            Label etiqueta = new()
            {
                Text = texto,
                Location = new Point(45, posicionY),
                AutoSize = true,
                Font = new Font("Segoe UI", 9)
            };

            campo.Location = new Point(45, posicionY + 25);

            campo.Size = new Size(345, 28);

            campo.Font = new Font("Segoe UI", 10);

            campo.UseSystemPasswordChar = ocultar;

            Controls.Add(etiqueta);
            Controls.Add(campo);
        }

        private void BtnAcceder_Click(object? sender, EventArgs e)
        {
            lblMensaje.Text = "";

            try
            {
                Usuario? usuario = _authService.IniciarSesion(
                    txtUsuario.Text,
                    txtContrasena.Text
                );

                if (usuario == null)
                {
                    lblMensaje.Text =
                        "Usuario o contraseña incorrectos.";

                    txtContrasena.Clear();

                    txtContrasena.Focus();

                    return;
                }

                UsuarioAutenticado = usuario;

                DialogResult = DialogResult.OK;

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se ha podido realizar el inicio de sesión.\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}