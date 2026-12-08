using System;
using System.Collections.Generic;
using System.Text;

using BimbitaGestion.Datos.Repositorios;
using BimbitaGestion.Datos.Modelos;
using BimbitaGestion.Negocio.Seguridad;

namespace BimbitaGestion.Negocio.Servicio
{
    public class AuthService
    {
        private readonly UsuarioRepository _usuarioRepository = new();

        public Usuario? IniciarSesion(string nombreUsuario, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) ||
                string.IsNullOrWhiteSpace(contrasena))
                return null;

            Usuario? usuario = _usuarioRepository
                .ObtenerPorNombreUsuario(nombreUsuario.Trim());

            if (usuario == null || !usuario.Activo)
                return null;

            bool contraseñaCorrecta;

            if (usuario.HashContrasena.StartsWith("PBKDF2$"))
            {
                contraseñaCorrecta = PasswordHasher.VerifyPassword(
                    contrasena,
                    usuario.HashContrasena);
            }
            else
            {
                // Compatibilidad con contraseñas antiguas en texto plano.
                contraseñaCorrecta =
                    contrasena == usuario.HashContrasena;

                // Si es correcta, se actualiza al formato seguro.
                if (contraseñaCorrecta)
                {
                    string nuevoHash =
                        PasswordHasher.HashPassword(contrasena);

                    _usuarioRepository.ActualizarHashContrasena(
                        usuario.UsuarioId,
                        nuevoHash);
                }
            }

            return contraseñaCorrecta ? usuario : null;
        }
    }
}