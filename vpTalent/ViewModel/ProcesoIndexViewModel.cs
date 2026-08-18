using vpTalent.Models;

namespace vpTalent.ViewModel
{
    public class ProcesoIndexViewModel
    {
        // =========================
        // RESULTADOS
        // =========================

        public IEnumerable<Proceso> Procesos { get; set; }
            = new List<Proceso>();


        // =========================
        // DATOS PARA FILTROS
        // =========================

        public IEnumerable<Cliente> Clientes { get; set; }
            = new List<Cliente>();

        public IEnumerable<Vacante> Vacantes { get; set; }
            = new List<Vacante>();

        public IEnumerable<Usuario> Usuarios { get; set; }
            = new List<Usuario>();


        // =========================
        // FILTROS
        // =========================

        public string? Texto { get; set; }

        public int? IdCliente { get; set; }

        public int? IdVacante { get; set; }

        public int? IdUsuario { get; set; }

        public string? Estado { get; set; }

        public DateOnly? FechaDesde { get; set; }

        public DateOnly? FechaHasta { get; set; }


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