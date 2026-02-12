WinFormsGestionadordeServicios\Persona.cs
namespace GestionadorDeServicios
{
    public abstract class Persona
    {
        private int _id;
        private string _apellido;
        private string _nombre;
        private string _telefono;

        public int Id => _id;

        public string Nombre
        {
            get => _nombre;
            set => _nombre = value;
        }

        public string Apellido
        {
            get => _apellido;
            set => _apellido = value;
        }

        public string Telefono
        {
            get => _telefono;
            set => _telefono = value;
        }

        public Persona(int id, string nombre, string apellido, string telefono)
        {
            _id = id;
            _nombre = nombre;
            _apellido = apellido;
            _telefono = telefono;
        }

        // Devuelve la información como texto para que la UI la muestre.
        public virtual string MostrarInformacion()
        {
            return $"Persona: {Nombre} Apellido: {Apellido} | Tel: {Telefono}";
        }

        public override string ToString() => MostrarInformacion();
    }
}