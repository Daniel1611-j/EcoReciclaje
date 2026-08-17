using System.Collections.Generic;
using System.Data.SqlClient;
using EcoReciclaje.Models;

namespace EcoReciclaje.Datos
{
    public class UsuarioDAO
    {
        public void Insertar(Usuario usuario)
        {
            using (SqlConnection conexion = Conexion.ObtenerConexion())
            {
                string consulta =
                    "INSERT INTO Usuarios " +
                    "(Nombre, Correo, Telefono, PuntosAcumulados) " +
                    "VALUES " +
                    "(@Nombre, @Correo, @Telefono, @PuntosAcumulados)";

                SqlCommand comando =
                    new SqlCommand(consulta, conexion);

                comando.Parameters.AddWithValue(
                    "@Nombre",
                    usuario.Nombre
                );

                comando.Parameters.AddWithValue(
                    "@Correo",
                    usuario.Correo
                );

                comando.Parameters.AddWithValue(
                    "@Telefono",
                    usuario.Telefono ?? ""
                );

                comando.Parameters.AddWithValue(
                    "@PuntosAcumulados",
                    usuario.PuntosAcumulados
                );

                conexion.Open();

                comando.ExecuteNonQuery();
            }
        }


        public List<Usuario> Listar()
        {
            List<Usuario> lista =
                new List<Usuario>();

            using (SqlConnection conexion =
                Conexion.ObtenerConexion())
            {
                string consulta =
                    "SELECT IdUsuario, Nombre, Correo, " +
                    "Telefono, PuntosAcumulados " +
                    "FROM Usuarios";

                SqlCommand comando =
                    new SqlCommand(consulta, conexion);

                conexion.Open();

                SqlDataReader lector =
                    comando.ExecuteReader();

                while (lector.Read())
                {
                    Usuario usuario =
                        new Usuario();

                    usuario.IdUsuario =
                        (int)lector["IdUsuario"];

                    usuario.Nombre =
                        lector["Nombre"].ToString();

                    usuario.Correo =
                        lector["Correo"].ToString();

                    usuario.Telefono =
                        lector["Telefono"].ToString();

                    usuario.PuntosAcumulados =
                        (int)lector["PuntosAcumulados"];

                    lista.Add(usuario);
                }
            }

            return lista;
        }


        public Usuario ObtenerPorId(int idUsuario)
        {
            Usuario usuario = null;

            using (SqlConnection conexion =
                Conexion.ObtenerConexion())
            {
                string consulta =
                    "SELECT IdUsuario, Nombre, Correo, Telefono, " +
                    "PuntosAcumulados " +
                    "FROM Usuarios " +
                    "WHERE IdUsuario = @IdUsuario";

                SqlCommand comando =
                    new SqlCommand(consulta, conexion);

                comando.Parameters.AddWithValue(
                    "@IdUsuario",
                    idUsuario
                );

                conexion.Open();

                SqlDataReader lector =
                    comando.ExecuteReader();

                if (lector.Read())
                {
                    usuario = new Usuario();

                    usuario.IdUsuario =
                        (int)lector["IdUsuario"];

                    usuario.Nombre =
                        lector["Nombre"].ToString();

                    usuario.Correo =
                        lector["Correo"].ToString();

                    usuario.Telefono =
                        lector["Telefono"].ToString();

                    usuario.PuntosAcumulados =
                        (int)lector["PuntosAcumulados"];
                }
            }

            return usuario;
        }
    }
}