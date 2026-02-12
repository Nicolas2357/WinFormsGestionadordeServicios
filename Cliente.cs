WinFormsGestionadordeServicios\Cliente.cs
namespace GestionadorDeServicios
{
    public class Cliente : Persona
    {
        private string _direccion;

        public string Direccion
        {
            get => _direccion;
            set => _direccion = value;
        }

        public Cliente(int id, string nombre, string apellido, string telefono, string direccion)
            : base(id, nombre, apellido, telefono)
        {
            _direccion = direccion;
        }

        public override string MostrarInformacion()
        {
            return $"Cliente: {Nombre} {Apellido} | Tel: {Telefono} | Dir: {Direccion}";
        }

        public override string ToString() => MostrarInformacion();
    }
}