WinFormsGestionadordeServicios\Empleado.cs
namespace GestionadorDeServicios
{
    public class Empleado : Persona
    {
        private string _especialidad;
        private string _ciudad;

        public string Especialidad
        {
            get => _especialidad;
            set => _especialidad = value;
        }

        public string Ciudad
        {
            get => _ciudad;
            set => _ciudad = value;
        }

        public Empleado(int id, string nombre, string apellido, string telefono, string especialidad, string ciudad)
            : base(id, nombre, apellido, telefono)
        {
            _especialidad = especialidad;
            _ciudad = ciudad;
        }

        public override string MostrarInformacion()
        {
            return $"Empleado: {Nombre} {Apellido} | Esp: {Especialidad} | Ciudad: {Ciudad}";
        }

        public override string ToString() => MostrarInformacion();
    }
}