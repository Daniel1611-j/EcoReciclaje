using System.Collections.Generic;
using System.Data.SqlClient;
using EcoReciclaje.Models;

namespace EcoReciclaje.Datos
{
    public class RegistroReciclajeDAO
    {
        public void Insertar(RegistroReciclaje registro)
        {
            using (SqlConnection conexion =
                Conexion.ObtenerConexion())
            {
                conexion.Open();

                SqlTransaction transaccion =
                    conexion.BeginTransaction();

                try
                {
                    string consultaRegistro =
                        "INSERT INTO RegistrosReciclaje " +
                        "(IdUsuario, IdMaterial, CantidadKg, " +
                        "Fecha, PuntosObtenidos) " +
                        "VALUES " +
                        "(@IdUsuario, @IdMaterial, @CantidadKg, " +
                        "@Fecha, @PuntosObtenidos)";

                    SqlCommand comandoRegistro =
                        new SqlCommand(
                            consultaRegistro,
                            conexion,
                            transaccion
                        );

                    comandoRegistro.Parameters.AddWithValue(
                        "@IdUsuario",
                        registro.IdUsuario
                    );

                    comandoRegistro.Parameters.AddWithValue(
                        "@IdMaterial",
                        registro.IdMaterial
                    );

                    comandoRegistro.Parameters.AddWithValue(
                        "@CantidadKg",
                        registro.CantidadKg
                    );

                    comandoRegistro.Parameters.AddWithValue(
                        "@Fecha",
                        registro.Fecha
                    );

                    comandoRegistro.Parameters.AddWithValue(
                        "@PuntosObtenidos",
                        registro.PuntosObtenidos
                    );

                    comandoRegistro.ExecuteNonQuery();


                    string consultaPuntos =
                        "UPDATE Usuarios " +
                        "SET PuntosAcumulados = " +
                        "PuntosAcumulados + @Puntos " +
                        "WHERE IdUsuario = @IdUsuario";

                    SqlCommand comandoPuntos =
                        new SqlCommand(
                            consultaPuntos,
                            conexion,
                            transaccion
                        );

                    comandoPuntos.Parameters.AddWithValue(
                        "@Puntos",
                        registro.PuntosObtenidos
                    );

                    comandoPuntos.Parameters.AddWithValue(
                        "@IdUsuario",
                        registro.IdUsuario
                    );

                    comandoPuntos.ExecuteNonQuery();

                    transaccion.Commit();
                }
                catch
                {
                    transaccion.Rollback();
                    throw;
                }
            }
        }


        public List<RegistroReciclaje> Listar()
        {
            List<RegistroReciclaje> lista =
                new List<RegistroReciclaje>();

            using (SqlConnection conexion =
                Conexion.ObtenerConexion())
            {
                string consulta =
                    "SELECT IdRegistro, IdUsuario, IdMaterial, " +
                    "CantidadKg, Fecha, PuntosObtenidos " +
                    "FROM RegistrosReciclaje " +
                    "ORDER BY Fecha DESC";

                SqlCommand comando =
                    new SqlCommand(consulta, conexion);

                conexion.Open();

                SqlDataReader lector =
                    comando.ExecuteReader();

                while (lector.Read())
                {
                    RegistroReciclaje registro =
                        new RegistroReciclaje();

                    registro.IdRegistro =
                        (int)lector["IdRegistro"];

                    registro.IdUsuario =
                        (int)lector["IdUsuario"];

                    registro.IdMaterial =
                        (int)lector["IdMaterial"];

                    registro.CantidadKg =
                        (decimal)lector["CantidadKg"];

                    registro.Fecha =
                        (System.DateTime)lector["Fecha"];

                    registro.PuntosObtenidos =
                        (int)lector["PuntosObtenidos"];

                    lista.Add(registro);
                }
            }

            return lista;
        }


        public EstadisticaReciclaje ObtenerEstadisticas()
        {
            EstadisticaReciclaje estadistica =
                new EstadisticaReciclaje();

            using (SqlConnection conexion =
                Conexion.ObtenerConexion())
            {
                string consulta =
                    "SELECT " +
                    "ISNULL(SUM(CantidadKg), 0) AS TotalKg, " +
                    "ISNULL(SUM(PuntosObtenidos), 0) AS TotalPuntos, " +
                    "COUNT(*) AS TotalRegistros " +
                    "FROM RegistrosReciclaje";

                SqlCommand comando =
                    new SqlCommand(consulta, conexion);

                conexion.Open();

                SqlDataReader lector =
                    comando.ExecuteReader();

                if (lector.Read())
                {
                    estadistica.TotalKg =
                        (decimal)lector["TotalKg"];

                    estadistica.TotalPuntos =
                        (int)lector["TotalPuntos"];

                    estadistica.TotalRegistros =
                        (int)lector["TotalRegistros"];
                }
            }

            return estadistica;
        }
    }
}