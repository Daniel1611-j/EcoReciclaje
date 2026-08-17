using System.Configuration;
using System.Data.SqlClient;

namespace EcoReciclaje.Datos
{
    public class Conexion
    {
        public static SqlConnection ObtenerConexion()
        {
            string cadena =
                ConfigurationManager
                .ConnectionStrings["EcoReciclajeConnection"]
                .ConnectionString;

            return new SqlConnection(cadena);
        }
    }
}