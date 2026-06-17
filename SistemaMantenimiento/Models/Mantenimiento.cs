namespace SistemaMantenimiento.Models
{
    public class Mantenimiento
    {
        public int Id { get; set; }

        public DateTime Fecha { get; set; }

        public string Observacion { get; set; }

        public DateTime? ProximaVisita { get; set; }

        public int EquipoId { get; set; }

        public Equipo? Equipo { get; set; }
    }
}