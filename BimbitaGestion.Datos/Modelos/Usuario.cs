using System;
using System.Collections.Generic;
using System.Text;

namespace BimbitaGestion.Datos.Modelos
{
    /// <summary>
    /// Representa un usuario del sistema.
    /// </summary>
    public class Usuario
    {
        public int UsuarioId { get; set; }

        public int RolId { get; set; }

        public string NombreUsuario { get; set; } = string.Empty;

        public string NombreCompleto { get; set; } = string.Empty;

        public string HashContrasena { get; set; } = string.Empty;

        public bool Activo { get; set; }

        public string NombreRol { get; set; } = string.Empty;
    }
}
