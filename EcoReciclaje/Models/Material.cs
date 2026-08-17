namespace EcoReciclaje.Models
{
    public class Material
    {
        public int IdMaterial { get; set; }

        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public int PuntosPorKg { get; set; }

        public Material()
        {
        }

        public Material(
            int idMaterial,
            string nombre,
            string descripcion,
            int puntosPorKg)
        {
            IdMaterial = idMaterial;
            Nombre = nombre;
            Descripcion = descripcion;
            PuntosPorKg = puntosPorKg;
        }

        public int CalcularPuntos(decimal cantidadKg)
        {
            return (int)(cantidadKg * PuntosPorKg);
        }
    }
}