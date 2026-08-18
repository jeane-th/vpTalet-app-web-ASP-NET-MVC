using vpTalent.Models;

namespace vpTalent.ViewModel
{
    public class ReporteVacanteViewModel
    {
        // =========================
        // RESULTADOS
        // =========================

        public IEnumerable<Vacante> Vacantes { get; set; }
            = new List<Vacante>();


        // =========================
        // DATOS PARA FILTROS
        // =========================

        public IEnumerable<Cliente> Clientes { get; set; }
            = new List<Cliente>();


        // =========================
        // FILTROS
        // =========================

        public string? Texto { get; set; }

        public int? IdCliente { get; set; }

        public string? Estado { get; set; }

        public string? Modalidad { get; set; }

        public DateOnly? FechaDesde { get; set; }

        public DateOnly? FechaHasta { get; set; }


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