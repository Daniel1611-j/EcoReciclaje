namespace EcoReciclaje.Models
{
    public class Recompensa
    {
        public int IdRecompensa { get; set; }

        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public int PuntosNecesarios { get; set; }

        public int Stock { get; set; }

        public bool Disponible()
        {
            return Stock > 0;
        }
    }
}