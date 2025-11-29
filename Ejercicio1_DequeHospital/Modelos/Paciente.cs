namespace Ejercicio1_DequeHospital.Modelos
{
    public class Paciente
    {
        public int IdPaciente { get; }
        public string Nombre { get; }
        public string Prioridad { get; }

        public Paciente(int id, string nombre, string prioridad)
        {
            IdPaciente = id;
            Nombre = nombre;
            Prioridad = prioridad;
        }

        public override string ToString()
        {
            return $"{Nombre} (ID {IdPaciente}, {Prioridad})";
        }
    }
}
