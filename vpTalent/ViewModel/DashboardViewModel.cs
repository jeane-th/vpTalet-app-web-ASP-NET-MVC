using vpTalent.Models;

namespace vpTalent.ViewModel
{
    public class DashboardViewModel
    {
        // =========================
        // USUARIO
        // =========================

        public string NombreUsuario { get; set; } = "";
        public string RolUsuario { get; set; } = "";


        // =========================
        // RESUMEN DE PROCESOS
        // =========================

        public int ProcesosActivos { get; set; }

        public int ProcesosEnEvaluacionCliente { get; set; }


        // =========================
        // RESUMEN DE ENTREVISTAS
        // =========================

        public int EntrevistasProgramadas { get; set; }

        public int EntrevistasHoy { get; set; }

        public int EntrevistasPendientesResultado { get; set; }


        // =========================
        // LISTADOS DEL DASHBOARD
        // =========================

        public IEnumerable<Proceso> ProcesosRecientes { get; set; }
            = new List<Proceso>();

        public IEnumerable<Entrevistum> ProximasEntrevistas { get; set; }
            = new List<Entrevistum>();
    }
}