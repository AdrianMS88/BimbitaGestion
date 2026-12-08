using BimbitaGestion.Datos.BaseDatos;

namespace BimbitaGestion.Negocio.Servicio
{
    /// <summary>
    /// Servicio de negocio encargado de realizar
    /// las comprobaciones relacionadas con la base de datos.
    /// </summary>
    public class DatabaseService
    {
        /// <summary>
        /// Comprueba si la aplicación puede conectarse
        /// correctamente con la base de datos SQLite.
        /// </summary>
        /// <returns>
        /// True si la conexión se establece correctamente.
        /// </returns>
        public bool ComprobarConexion()
        {
            // Delegamos la comprobación a la capa de datos.
            // La lógica de conexión permanece separada
            // de la lógica de negocio.
            return DatabaseConnection.TestConnection();
        }

            }
}
