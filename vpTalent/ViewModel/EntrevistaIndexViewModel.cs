using vpTalent.Models;

namespace vpTalent.ViewModel
{
    public class ReporteEntrevistaViewModel
    {
        // =========================
        // RESULTADOS
        // =========================

        public IEnumerable<Entrevistum> Entrevistas { get; set; }
            = new List<Entrevistum>();


        // =========================
        // FILTROS
        // =========================

        public string? Buscar { get; set; }
        public int? IdUsuario { get; set; }

        public string? Estado { get; set; }

        public int? IdProceso { get; set; }

        public DateOnly? FechaDesde { get; set; }

        public DateOnly? FechaHasta { get; set; }


        // =========================
        // OPCIONES DE FILTRO
        // =========================

        public IEnumerable<Usuario> Responsables { get; set; }
            = new List<Usuario>();

        public IEnumerable<Proceso> Procesos { get; set; }
            = new List<Proceso>();


        // =========================
        // PAGINACIÓN
        // =========================

        public int PaginaActual { get; set; } = 1;

        public int TamanoPagina { get; set; } = 10;

        public int TotalRegistros { get; set; }

        public int TotalPaginas { get; set; }

        public bool TienePaginaAnterior =>
            PaginaActual > 1;

        public bool TienePaginaSiguiente =>
            PaginaActual < TotalPaginas;
    }
}