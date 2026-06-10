using System;
using System.Configuration;

namespace DataAccess
{
    public class Conexion
    {
        public string CadenaConexion { get; private set; }

        public Conexion()
        {
            try
            {
                CadenaConexion = ConfigurationManager.ConnectionStrings["BDMarinaConnectionString"].ConnectionString;
            }
            catch (Exception)
            {
                throw new ArgumentException("Error al configurar la cadena de conexión");
            }
        }
    }
}