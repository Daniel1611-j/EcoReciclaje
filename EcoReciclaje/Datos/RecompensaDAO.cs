using System.Collections.Generic;
using System.Data.SqlClient;
using EcoReciclaje.Models;

namespace EcoReciclaje.Datos
{
    public class RecompensaDAO
    {
        public List<Recompensa> Listar()
        {
            List<Recompensa> lista =
                new List<Recompensa>();

            using (SqlConnection conexion =
                Conexion.ObtenerConexion())
            {
                string consulta =
                    "SELECT IdRecompensa, Nombre, Descripcion, " +
                    "PuntosNecesarios, Stock " +
                    "FROM Recompensas";

                SqlCommand comando =
                    new SqlCommand(consulta, conexion);

                conexion.Open();

                SqlDataReader lector =
                    comando.ExecuteReader();

                while (lector.Read())
                {
                    Recompensa recompensa =
                        new Recompensa();

                    recompensa.IdRecompensa =
                        (int)lector["IdRecompensa"];

                    recompensa.Nombre =
                        lector["Nombre"].ToString();

                    recompensa.Descripcion =
                        lector["Descripcion"].ToString();

                    recompensa.PuntosNecesarios =
                        (int)lector["PuntosNecesarios"];

                    recompensa.Stock =
                        (int)lector["Stock"];

                    lista.Add(recompensa);
                }
            }

            return lista;
        }


        public Recompensa ObtenerPorId(int idRecompensa)
        {
            Recompensa recompensa = null;

            using (SqlConnection conexion =
                Conexion.ObtenerConexion())
            {
                string consulta =
                    "SELECT IdRecompensa, Nombre, Descripcion, " +
                    "PuntosNecesarios, Stock " +
                    "FROM Recompensas " +
                    "WHERE IdRecompensa = @IdRecompensa";

                SqlCommand comando =
                    new SqlCommand(consulta, conexion);

                comando.Parameters.AddWithValue(
                    "@IdRecompensa",
                    idRecompensa
                );

                conexion.Open();

                SqlDataReader lector =
                    comando.ExecuteReader();

                if (lector.Read())
                {
                    recompensa =
                        new Recompensa();

                    recompensa.IdRecompensa =
                        (int)lector["IdRecompensa"];

                    recompensa.Nombre =
                        lector["Nombre"].ToString();

                    recompensa.Descripcion =
                        lector["Descripcion"].ToString();

                    recompensa.PuntosNecesarios =
                        (int)lector["PuntosNecesarios"];

                    recompensa.Stock =
                        (int)lector["Stock"];
                }
            }

            return recompensa;
        }
    }
}