namespace SistemaMantenimiento.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalClientes { get; set; }

        public int TotalEquipos { get; set; }

        public int TotalMantenimientos { get; set; }

        public List<ProximoMantenimientoViewModel>? ProximosMantenimientos { get; set; }
    }
}