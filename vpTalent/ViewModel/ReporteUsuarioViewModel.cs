using vpTalent.Models;

namespace vpTalent.ViewModel
{
    public class ReporteUsuarioViewModel
    {
        // =========================
        // RESULTADOS
        // =========================

        public IEnumerable<Usuario> Usuarios { get; set; }
            = new List<Usuario>();


        // =========================
        // FILTROS
        // =========================

        public string? Texto { get; set; }

        public string? Estado { get; set; }

        public string? Rol { get; set; }


        // =========================
        // PAGINACIÓN
        // =========================

        public int PaginaActual { get; set; }

        public int TamanoPagina { get; set; }

        public int TotalRegistros { get; set; }


        public int TotalPaginas =>
            (int)Math.Ceiling(
                (double)TotalRegistros / TamanoPagina
            );


        public bool TienePaginaAnterior =>
            PaginaActual > 1;


        public bool TienePaginaSiguiente =>
            PaginaActual < TotalPaginas;
    }
}