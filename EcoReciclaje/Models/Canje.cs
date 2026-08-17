using System;

namespace EcoReciclaje.Models
{
    public class Canje
    {
        public int IdCanje { get; set; }

        public int IdUsuario { get; set; }

        public int IdRecompensa { get; set; }

        public DateTime Fecha { get; set; }

        public int PuntosUtilizados { get; set; }

        public Canje()
        {
            Fecha = DateTime.Now;
        }
    }
}