using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

using Microsoft.Data.Sqlite;

namespace BimbitaGestion.Data.Database
{
    /// <summary>
    /// Clase encargada de gestionar las conexiones
    /// con la base de datos SQLite de Bimbita Gestión.
    /// </summary>
    public static class DatabaseConnection
    {
        // Obtenemos la ruta del archivo de base de datos.
        // AppContext.BaseDirectory devuelve la carpeta
        // desde la que se ejecuta la aplicación.
        private static readonly string DatabasePath =
            Path.Combine(
                AppContext.BaseDirectory,
                "BaseDatos",
                "Bimbita_Gestion.db"
            );

        // Cadena de conexión utilizada para acceder a SQLite.
        // Foreign Keys=True activa la comprobación de claves foráneas.
        private static readonly string ConnectionString =
            $"Data Source={DatabasePath};Foreign Keys=True";

        /// <summary>
        /// Crea y devuelve una nueva conexión con SQLite.
        /// La conexión se abrirá posteriormente desde el servicio
        /// o repositorio que necesite utilizarla.
        /// </summary>
        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(ConnectionString);
        }

        /// <summary>
        /// Comprueba si es posible establecer una conexión
        /// con la base de datos ejecutando una consulta sencilla.
        /// </summary>
        /// <returns>
        /// True si la conexión funciona correctamente.
        /// </returns>
        public static bool TestConnection()
        {
            try
            {
                // Creamos la conexión utilizando el bloque using.
                // Esto garantiza que se liberen los recursos
                // cuando terminemos de utilizarla.
                using (var connection = GetConnection())
                {
                    // Abrimos la conexión con SQLite.
                    connection.Open();

                    // Creamos un comando SQL para comprobar la conexión.
                    using (var command = connection.CreateCommand())
                    {
                        // SELECT 1 devuelve un valor constante.
                        // No modifica ningún dato de la base de datos.
                        command.CommandText = "SELECT 1;";

                        // Ejecutamos la consulta y obtenemos el resultado.
                        command.ExecuteScalar();
                    }
                }

                // Si no se ha producido ningún error,
                // consideramos que la conexión funciona.
                return true;
            }
            catch (Exception ex)
            {
                // Si se produce un error, lo comunicamos
                // para facilitar su identificación.
                throw new Exception(
                    "Error al conectar con SQLite: " + ex.Message
                );
            }
        }
    }
}