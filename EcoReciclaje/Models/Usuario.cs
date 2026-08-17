namespace EcoReciclaje.Models
{
    public class Usuario : Persona
    {
        public int IdUsuario { get; set; }

        public string Telefono { get; set; }

        public int PuntosAcumulados { get; set; }

        public Usuario()
        {
        }

        public Usuario(
            int idUsuario,
            string nombre,
            string correo,
            string telefono,
            int puntosAcumulados)
            : base(nombre, correo)
        {
            IdUsuario = idUsuario;
            Telefono = telefono;
            PuntosAcumulados = puntosAcumulados;
        }

        public void AgregarPuntos(int puntos)
        {
            if (puntos > 0)
            {
                PuntosAcumulados += puntos;
            }
        }

        public override string MostrarInformacion()
        {
            return Nombre
                + " - "
                + Correo
                + " - Puntos: "
                + PuntosAcumulados;
        }
    }
}