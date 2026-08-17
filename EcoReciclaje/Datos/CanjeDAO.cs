using System;
using System.Data.SqlClient;
using EcoReciclaje.Models;

namespace EcoReciclaje.Datos
{
    public class CanjeDAO
    {
        public void RealizarCanje(
            Canje canje,
            int puntosNecesarios)
        {
            using (SqlConnection conexion =
                Conexion.ObtenerConexion())
            {
                conexion.Open();

                SqlTransaction transaccion =
                    conexion.BeginTransaction();

                try
                {
                    // Restar puntos al usuario
                    string consultaUsuario =
                        "UPDATE Usuarios " +
                        "SET PuntosAcumulados = " +
                        "PuntosAcumulados - @Puntos " +
                        "WHERE IdUsuario = @IdUsuario";

                    SqlCommand comandoUsuario =
                        new SqlCommand(
                            consultaUsuario,
                            conexion,
                            transaccion
                        );

                    comandoUsuario.Parameters.AddWithValue(
                        "@Puntos",
                        puntosNecesarios
                    );

                    comandoUsuario.Parameters.AddWithValue(
                        "@IdUsuario",
                        canje.IdUsuario
                    );

                    comandoUsuario.ExecuteNonQuery();


                    // Restar una unidad del stock
                    string consultaRecompensa =
                        "UPDATE Recompensas " +
                        "SET Stock = Stock - 1 " +
                        "WHERE IdRecompensa = @IdRecompensa";

                    SqlCommand comandoRecompensa =
                        new SqlCommand(
                            consultaRecompensa,
                            conexion,
                            transaccion
                        );

                    comandoRecompensa.Parameters.AddWithValue(
                        "@IdRecompensa",
                        canje.IdRecompensa
                    );

                    comandoRecompensa.ExecuteNonQuery();


                    // Guardar el canje
                    string consultaCanje =
                        "INSERT INTO Canjes " +
                        "(IdUsuario, IdRecompensa, Fecha, " +
                        "PuntosUtilizados) " +
                        "VALUES " +
                        "(@IdUsuario, @IdRecompensa, @Fecha, " +
                        "@PuntosUtilizados)";

                    SqlCommand comandoCanje =
                        new SqlCommand(
                            consultaCanje,
                            conexion,
                            transaccion
                        );

                    comandoCanje.Parameters.AddWithValue(
                        "@IdUsuario",
                        canje.IdUsuario
                    );

                    comandoCanje.Parameters.AddWithValue(
                        "@IdRecompensa",
                        canje.IdRecompensa
                    );

                    comandoCanje.Parameters.AddWithValue(
                        "@Fecha",
                        canje.Fecha
                    );

                    comandoCanje.Parameters.AddWithValue(
                        "@PuntosUtilizados",
                        puntosNecesarios
                    );

                    comandoCanje.ExecuteNonQuery();


                    // Confirmar las tres operaciones
                    transaccion.Commit();
                }
                catch
                {
                    transaccion.Rollback();

                    throw;
                }
            }
        }
    }
}