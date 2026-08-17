namespace EcoReciclaje.Models
{
    public class Persona
    {
        public string Nombre { get; set; }
        public string Correo { get; set; }

        public Persona()
        {
        }

        public Persona(string nombre, string correo)
        {
            Nombre = nombre;
            Correo = correo;
        }

        public virtual string MostrarInformacion()
        {
            return Nombre + " - " + Correo;
        }
    }
}