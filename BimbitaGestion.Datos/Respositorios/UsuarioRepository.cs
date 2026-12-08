using System;
using System.Collections.Generic;
using System.Text;

using BimbitaGestion.Datos.BaseDatos;
using BimbitaGestion.Datos.Modelos;

namespace BimbitaGestion.Datos.Repositorios
{
    /// <summary>
    /// Gestiona las consultas de usuarios en SQLite.
    /// </summary>
    public class UsuarioRepository
    {
        /// <summary>
        /// Busca un usuario por su nombre de usuario.
        /// </summary>
        public Usuario? ObtenerPorNombreUsuario(string nombreUsuario)
        {
            using var connection = DatabaseConnection.GetConnection();

            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT
                    U.usuario_id,
                    U.rol_id,
                    U.nombre_usuario,
                    U.nombre_completo,
                    U.hash_contrasena,
                    U.activo,
                    R.nombre
                FROM USUARIOS U
                INNER JOIN ROLES R ON U.rol_id = R.rol_id
                WHERE U.nombre_usuario = @nombreUsuario
                LIMIT 1;
            ";

            command.Parameters.AddWithValue(
                "@nombreUsuario", nombreUsuario);

            using var reader = command.ExecuteReader();

            if (!reader.Read())
                return null;

            return new Usuario
            {
                UsuarioId = reader.GetInt32(0),
                RolId = reader.GetInt32(1),
                NombreUsuario = reader.GetString(2),
                NombreCompleto = reader.GetString(3),
                HashContrasena = reader.GetString(4),
                Activo = reader.GetInt32(5) == 1,
                NombreRol = reader.GetString(6)
            };
        }
        public void ActualizarHashContrasena(int usuarioId, string nuevoHash)
        {
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
        UPDATE USUARIOS
        SET hash_contrasena = @hash
        WHERE usuario_id = @usuarioId;";

            command.Parameters.AddWithValue("@hash", nuevoHash);
            command.Parameters.AddWithValue("@usuarioId", usuarioId);

            command.ExecuteNonQuery();
        }
    }
}

