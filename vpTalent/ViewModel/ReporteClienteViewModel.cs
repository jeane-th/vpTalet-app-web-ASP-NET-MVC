using vpTalent.Models;

namespace vpTalent.ViewModel
{
    public class ReporteClienteViewModel
    {
        public IEnumerable<Cliente> Clientes { get; set; }
            = new List<Cliente>();

        public string? Texto { get; set; }

        public string? Estado { get; set; }

        public int PaginaActual { get; set; }

        public int TotalPaginas { get; set; }

        public int TotalRegistros { get; set; }

        public int TamanoPagina { get; set; } = 10;
    }
}