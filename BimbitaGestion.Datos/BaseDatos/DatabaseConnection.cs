using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace BimbitaGestion.Datos.BaseDatos
{
    /// <summary>
    /// Gestiona las conexiones con la base de datos SQLite.
    /// </summary>
    public static class DatabaseConnection
    {
        private static readonly string DatabaseDirectory =
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "BimbitaGestion"
            );

        private static readonly string DatabasePath =
            Path.Combine(
                DatabaseDirectory,
                "Bimbita_Gestion.db"
            );

        private static readonly string ConnectionString =
            $"Data Source={DatabasePath};Foreign Keys=True";

        /// <summary>
        /// Inicializa la base de datos si todavía no existe.
        /// </summary>
        public static void InitializeDatabase()
        {
            Directory.CreateDirectory(DatabaseDirectory);

            if (!File.Exists(DatabasePath))
            {
                string sourcePath = Path.Combine(
                    AppContext.BaseDirectory,
                    "BaseDatos",
                    "Bimbita_Gestion.db"
                );

                if (!File.Exists(sourcePath))
                {
                    throw new FileNotFoundException(
                        "No se encuentra la base de datos inicial.",
                        sourcePath
                    );
                }

                File.Copy(sourcePath, DatabasePath);
            }
        }

        /// <summary>
        /// Crea una nueva conexión con SQLite.
        /// </summary>
        public static SqliteConnection GetConnection()
        {
            InitializeDatabase();

            return new SqliteConnection(ConnectionString);
        }

        /// <summary>
        /// Comprueba la conexión con SQLite.
        /// </summary>
        public static bool TestConnection()
        {
            try
            {
                using var connection = GetConnection();

                connection.Open();

                using var command = connection.CreateCommand();

                command.CommandText = "SELECT 1;";

                command.ExecuteScalar();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Error al conectar con SQLite: " + ex.Message);

                return false;
            }
        }
    }
}