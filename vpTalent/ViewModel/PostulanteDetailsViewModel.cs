using vpTalent.Models;

namespace vpTalent.ViewModel
{
    public class PostulanteDetailsViewModel
    {
        public Postulante Postulante { get; set; } = null!;

        public List<ParticipacionProceso> Participaciones { get; set; }
            = new List<ParticipacionProceso>();
    }
}