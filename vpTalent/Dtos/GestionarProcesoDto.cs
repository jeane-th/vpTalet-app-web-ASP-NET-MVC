using System;
using System.Collections.Generic;

namespace vpTalent.Dtos
{
    public class GestionarProcesoDto
    {
        // =========================================
        // DATOS DEL PROCESO
        // =========================================

        public int idProceso { get; set; }

        public string codigo { get; set; } = string.Empty;

        public string estado { get; set; } = string.Empty;

        public DateOnly fechaInicio { get; set; }

        public DateOnly fechaLimite { get; set; }

        public DateOnly? fechaCierre { get; set; }

        public string? motivoCierre { get; set; }

        public int cantidadCandidatosTerna { get; set; }


        // =========================================
        // VACANTE
        // =========================================

        public int idVacante { get; set; }

        public string codigoVacante { get; set; } = string.Empty;

        public string cargo { get; set; } = string.Empty;

        public string descripcion { get; set; } = string.Empty;

        public string? perfil { get; set; }

        public int cantidadVacantes { get; set; }

        public int cantidadCubiertas { get; set; }

        public string modalidad { get; set; } = string.Empty;

        public string ubicacion { get; set; } = string.Empty;

        public decimal salarioMinimo { get; set; }

        public decimal salarioMaximo { get; set; }

        public string estadoVacante { get; set; } = string.Empty;

        public DateOnly fechaSolicitud { get; set; }

        public DateOnly fechaLimiteVacante { get; set; }


        // =========================================
        // CLIENTE
        // =========================================

        public int idCliente { get; set; }

        public string cliente { get; set; } = string.Empty;


        // =========================================
        // RESPONSABLE
        // =========================================

        public int idUsuario { get; set; }

        public string responsable { get; set; } = string.Empty;


        // =========================================
        // CANDIDATOS
        // =========================================

        public List<GestionarCandidatoDto> candidatos { get; set; }
            = new();


        // =========================================
        // ENTREVISTAS
        // =========================================

        public List<GestionarEntrevistaDto> entrevistas { get; set; }
            = new();


        // =========================================
        // TERNA
        // =========================================

        public List<GestionarCandidatoDto> terna { get; set; }
            = new();
    }


    // =========================================================
    // CANDIDATO DENTRO DEL PROCESO
    // =========================================================

    public class GestionarCandidatoDto
    {
        public int idParticipacion { get; set; }

        public int idPostulante { get; set; }

        public string codigo { get; set; } = string.Empty;

        public string dni { get; set; } = string.Empty;

        public string nombre { get; set; } = string.Empty;

        public string apellido { get; set; } = string.Empty;

        public string email { get; set; } = string.Empty;

        public string telefono { get; set; } = string.Empty;

        public string profesion { get; set; } = string.Empty;

        public string experiencia { get; set; } = string.Empty;

        // Estado de la participación dentro del proceso
        public string estado { get; set; } = string.Empty;

        public string? observacion { get; set; }

        // Fecha en que el postulante ingresó al proceso
        public DateOnly fechaRegistro { get; set; }

        public int? idEntrevista { get; set; }

        public DateOnly? fechaEntrevista { get; set; }

        public TimeOnly? horaEntrevista { get; set; }

        public string? modalidadEntrevista { get; set; }

        public string? estadoEntrevista { get; set; }

    }


    // =========================================================
    // ENTREVISTA
    // =========================================================

    public class GestionarEntrevistaDto
    {
        public int idEntrevista { get; set; }

        public int idParticipacion { get; set; }

        public int idPostulante { get; set; }

        public string nombrePostulante { get; set; } = string.Empty;


        // =========================================
        // PROGRAMACIÓN
        // =========================================

        public DateOnly fechaEntrevista { get; set; }

        public TimeOnly horaEntrevista { get; set; }

        public string modalidad { get; set; } = string.Empty;

        public string? observacion { get; set; }

        // =========================================
        // ESTADO Y COMENTARIOS
        // =========================================

        public string estado { get; set; } = string.Empty;

        public string? comentarioResultado { get; set; }


        // =========================================
        // USUARIO QUE REALIZÓ
        // =========================================

        public int? idUsuarioRealiza { get; set; }

        public string? usuarioRealiza { get; set; }
    }
}