using vpTalent.Models;

namespace vpTalent.ViewModel
{
    public class ReportePostulanteItemViewModel
    {
        public Postulante Postulante { get; set; } = null!;

        public string Situacion { get; set; } = "SIN_PROCESO";
    }


    public class ReportePostulanteViewModel
    {
        // =========================
        // RESULTADOS
        // =========================

        public IEnumerable<ReportePostulanteItemViewModel> Postulantes { get; set; }
            = new List<ReportePostulanteItemViewModel>();


        // =========================
        // FILTROS
        // =========================

        public string? Texto { get; set; }

        public string? Estado { get; set; }

        public string? Situacion { get; set; }


        // =========================
        // PAGINACIÓN
        // =========================

        public int PaginaActual { get; set; } = 1;

        public int TamanoPagina { get; set; } = 10;

        public int TotalRegistros { get; set; }


        public int TotalPaginas =>
            TamanoPagina <= 0
                ? 0
                : (int)Math.Ceiling(
                    (double)TotalRegistros / TamanoPagina
                );


        public bool TienePaginaAnterior =>
            PaginaActual > 1;


        public bool TienePaginaSiguiente =>
            PaginaActual < TotalPaginas;
    }
}