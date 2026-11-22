using System;
using System.Collections.Generic;
using System.Text;

using BimbitaGestion.Data.Database;

namespace BimbitaGestion.Business.Services
{
    // HU-01: Prueba de vinculación entre Jira y GitHub.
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
            // Delegamos la comprobación a la capa de acceso a datos.
            // De esta forma, la lógica de conexión permanece
            // separada de la lógica de negocio.
            return DatabaseConnection.TestConnection();
        }
    }
}
