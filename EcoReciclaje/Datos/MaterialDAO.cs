using System.Collections.Generic;
using System.Data.SqlClient;
using EcoReciclaje.Models;

namespace EcoReciclaje.Datos
{
    public class MaterialDAO
    {
        public List<Material> Listar()
        {
            List<Material> lista = new List<Material>();

            using (SqlConnection conexion = Conexion.ObtenerConexion())
            {
                string consulta =
                    "SELECT IdMaterial, Nombre, Descripcion, PuntosPorKg " +
                    "FROM Materiales";

                SqlCommand comando =
                    new SqlCommand(consulta, conexion);

                conexion.Open();

                SqlDataReader lector =
                    comando.ExecuteReader();

                while (lector.Read())
                {
                    Material material = new Material();

                    material.IdMaterial =
                        (int)lector["IdMaterial"];

                    material.Nombre =
                        lector["Nombre"].ToString();

                    material.Descripcion =
                        lector["Descripcion"].ToString();

                    material.PuntosPorKg =
                        (int)lector["PuntosPorKg"];

                    lista.Add(material);
                }
            }

            return lista;
        }


        public Material ObtenerPorId(int idMaterial)
        {
            Material material = null;

            using (SqlConnection conexion =
                Conexion.ObtenerConexion())
            {
                string consulta =
                    "SELECT IdMaterial, Nombre, Descripcion, PuntosPorKg " +
                    "FROM Materiales " +
                    "WHERE IdMaterial = @IdMaterial";

                SqlCommand comando =
                    new SqlCommand(consulta, conexion);

                comando.Parameters.AddWithValue(
                    "@IdMaterial",
                    idMaterial
                );

                conexion.Open();

                SqlDataReader lector =
                    comando.ExecuteReader();

                if (lector.Read())
                {
                    material = new Material();

                    material.IdMaterial =
                        (int)lector["IdMaterial"];

                    material.Nombre =
                        lector["Nombre"].ToString();

                    material.Descripcion =
                        lector["Descripcion"].ToString();

                    material.PuntosPorKg =
                        (int)lector["PuntosPorKg"];
                }
            }

            return material;
        }
    }
}