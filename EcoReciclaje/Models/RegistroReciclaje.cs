using System;

namespace EcoReciclaje.Models
{
    public class RegistroReciclaje
    {
        public int IdRegistro { get; set; }

        public int IdUsuario { get; set; }

        public int IdMaterial { get; set; }

        public decimal CantidadKg { get; set; }

        public DateTime Fecha { get; set; }

        public int PuntosObtenidos { get; set; }

        public RegistroReciclaje()
        {
            Fecha = DateTime.Now;
        }

        public RegistroReciclaje(
            int idUsuario,
            int idMaterial,
            decimal cantidadKg,
            int puntosObtenidos)
        {
            IdUsuario = idUsuario;
            IdMaterial = idMaterial;
            CantidadKg = cantidadKg;
            PuntosObtenidos = puntosObtenidos;
            Fecha = DateTime.Now;
        }
    }
}