using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using vpTalent.Models;

namespace vpTalent.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Entrevistum> Entrevista { get; set; }

    public virtual DbSet<ParticipacionProceso> ParticipacionProcesos { get; set; }

    public virtual DbSet<Postulante> Postulantes { get; set; }

    public virtual DbSet<Proceso> Procesos { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Vacante> Vacantes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-2C9AHIU;Database=vpTalent;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.IdCliente);

            entity.ToTable("Cliente");

            entity.HasIndex(e => e.Codigo, "UQ_Cliente_codigo").IsUnique();

            entity.HasIndex(e => e.Email, "UQ_Cliente_email").IsUnique();

            entity.HasIndex(e => e.Ruc, "UQ_Cliente_ruc").IsUnique();

            entity.Property(e => e.IdCliente).HasColumnName("idCliente");
            entity.Property(e => e.CargoContacto)
                .HasMaxLength(80)
                .HasColumnName("cargoContacto");
            entity.Property(e => e.Codigo)
                .HasMaxLength(20)
                .HasColumnName("codigo");
            entity.Property(e => e.Contacto)
                .HasMaxLength(100)
                .HasColumnName("contacto");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("estado");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(CONVERT([date],getdate()))", "DF_Cliente_fechaRegistro")
                .HasColumnName("fechaRegistro");
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(150)
                .HasColumnName("razonSocial");
            entity.Property(e => e.Ruc)
                .HasMaxLength(11)
                .IsUnicode(false)
                .HasColumnName("ruc");
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("telefono");
        });

        modelBuilder.Entity<Entrevistum>(entity =>
        {
            entity.HasKey(e => e.IdEntrevista);

            entity.HasIndex(e => e.IdParticipacion, "IX_Entrevista_idParticipacion");

            entity.Property(e => e.IdEntrevista).HasColumnName("idEntrevista");
            entity.Property(e => e.ComentarioResultado)
                .HasMaxLength(2000)
                .HasColumnName("comentarioResultado");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("estado");
            entity.Property(e => e.FechaEntrevista).HasColumnName("fechaEntrevista");
            entity.Property(e => e.HoraEntrevista).HasColumnName("horaEntrevista");
            entity.Property(e => e.IdParticipacion).HasColumnName("idParticipacion");
            entity.Property(e => e.IdUsuarioRealiza).HasColumnName("idUsuarioRealiza");
            entity.Property(e => e.Modalidad)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("modalidad");
            entity.Property(e => e.Observacion)
                .HasMaxLength(1000)
                .HasColumnName("observacion");
            entity.Property(e => e.Resultado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("resultado");

            entity.HasOne(d => d.IdParticipacionNavigation).WithMany(p => p.Entrevista)
                .HasForeignKey(d => d.IdParticipacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Entrevista_Participacion");

            entity.HasOne(d => d.IdUsuarioRealizaNavigation).WithMany(p => p.Entrevista)
                .HasForeignKey(d => d.IdUsuarioRealiza)
                .HasConstraintName("FK_Entrevista_UsuarioRealiza");
        });

        modelBuilder.Entity<ParticipacionProceso>(entity =>
        {
            entity.HasKey(e => e.IdParticipacion);

            entity.ToTable("ParticipacionProceso");

            entity.HasIndex(e => e.IdPostulante, "IX_ParticipacionProceso_idPostulante");

            entity.HasIndex(e => e.IdProceso, "IX_ParticipacionProceso_idProceso");

            entity.HasIndex(e => new { e.IdProceso, e.IdPostulante }, "UQ_ParticipacionProceso_Proceso_Postulante").IsUnique();

            entity.Property(e => e.IdParticipacion).HasColumnName("idParticipacion");
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("estado");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(CONVERT([date],getdate()))", "DF_ParticipacionProceso_fechaRegistro")
                .HasColumnName("fechaRegistro");
            entity.Property(e => e.FechaActualizacion)
                .HasColumnName("fechaActualizacion");
            entity.Property(e => e.IdPostulante).HasColumnName("idPostulante");
            entity.Property(e => e.IdProceso).HasColumnName("idProceso");
            entity.Property(e => e.Observacion)
                .HasMaxLength(1000)
                .HasColumnName("observacion");

            entity.HasOne(d => d.IdPostulanteNavigation).WithMany(p => p.ParticipacionProcesos)
                .HasForeignKey(d => d.IdPostulante)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ParticipacionProceso_Postulante");

            entity.HasOne(d => d.IdProcesoNavigation).WithMany(p => p.ParticipacionProcesos)
                .HasForeignKey(d => d.IdProceso)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ParticipacionProceso_Proceso");
        });

        modelBuilder.Entity<Postulante>(entity =>
        {
            entity.HasKey(e => e.IdPostulante);

            entity.ToTable("Postulante");

            entity.HasIndex(e => e.Codigo, "UQ_Postulante_codigo").IsUnique();

            entity.HasIndex(e => e.Dni, "UQ_Postulante_dni").IsUnique();

            entity.Property(e => e.IdPostulante).HasColumnName("idPostulante");
            entity.Property(e => e.Apellido)
                .HasMaxLength(100)
                .HasColumnName("apellido");
            entity.Property(e => e.Codigo)
                .HasMaxLength(20)
                .HasColumnName("codigo");
            entity.Property(e => e.Dni)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("dni");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("estado");
            entity.Property(e => e.Experiencia)
                .HasMaxLength(4000)
                .HasColumnName("experiencia");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(CONVERT([date],getdate()))", "DF_Postulante_fechaRegistro")
                .HasColumnName("fechaRegistro");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.Profesion)
                .HasMaxLength(100)
                .HasColumnName("profesion");
            entity.Property(e => e.RutaCv)
                .HasMaxLength(300)
                .HasColumnName("rutaCv");
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("telefono");
        });

        modelBuilder.Entity<Proceso>(entity =>
        {
            entity.HasKey(e => e.IdProceso);

            entity.ToTable("Proceso");

            entity.HasIndex(e => e.IdUsuario, "IX_Proceso_idUsuario");

            entity.HasIndex(e => e.Codigo, "UQ_Proceso_codigo").IsUnique();

            entity.HasIndex(e => e.IdVacante, "UQ_Proceso_idVacante").IsUnique();

            entity.Property(e => e.IdProceso).HasColumnName("idProceso");
            entity.Property(e => e.CantidadCandidatosTerna).HasColumnName("cantidadCandidatosTerna");
            entity.Property(e => e.Codigo)
                .HasMaxLength(20)
                .HasColumnName("codigo");
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("estado");
            entity.Property(e => e.FechaCierre).HasColumnName("fechaCierre");
            entity.Property(e => e.FechaInicio)
                .HasDefaultValueSql("(CONVERT([date],getdate()))", "DF_Proceso_fechaInicio")
                .HasColumnName("fechaInicio");
            entity.Property(e => e.FechaLimite).HasColumnName("fechaLimite");
            entity.Property(e => e.IdUsuario).HasColumnName("idUsuario");
            entity.Property(e => e.IdVacante).HasColumnName("idVacante");
            entity.Property(e => e.MotivoCierre)
                .HasMaxLength(500)
                .HasColumnName("motivoCierre");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Procesos)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Proceso_Usuario");

            entity.HasOne(d => d.IdVacanteNavigation).WithOne(p => p.Proceso)
                .HasForeignKey<Proceso>(d => d.IdVacante)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Proceso_Vacante");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario);

            entity.ToTable("Usuario");

            entity.HasIndex(e => e.Codigo, "UQ_Usuario_codigo").IsUnique();

            entity.HasIndex(e => e.Email, "UQ_Usuario_email").IsUnique();

            entity.Property(e => e.IdUsuario).HasColumnName("idUsuario");
            entity.Property(e => e.Apellido)
                .HasMaxLength(100)
                .HasColumnName("apellido");
            entity.Property(e => e.Codigo)
                .HasMaxLength(20)
                .HasColumnName("codigo");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("estado");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(CONVERT([date],getdate()))", "DF_Usuario_fechaRegistro")
                .HasColumnName("fechaRegistro");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("passwordHash");
            entity.Property(e => e.Rol)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("rol");
        });

        modelBuilder.Entity<Vacante>(entity =>
        {
            entity.HasKey(e => e.IdVacante);

            entity.ToTable("Vacante");

            entity.HasIndex(e => e.IdCliente, "IX_Vacante_idCliente");

            entity.HasIndex(e => e.Codigo, "UQ_Vacante_codigo").IsUnique();

            entity.Property(e => e.IdVacante).HasColumnName("idVacante");
            entity.Property(e => e.CantidadCubiertas).HasColumnName("cantidadCubiertas");
            entity.Property(e => e.CantidadVacantes).HasColumnName("cantidadVacantes");
            entity.Property(e => e.Cargo)
                .HasMaxLength(100)
                .HasColumnName("cargo");
            entity.Property(e => e.Codigo)
                .HasMaxLength(20)
                .HasColumnName("codigo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(4000)
                .HasColumnName("descripcion");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("estado");
            entity.Property(e => e.FechaLimite).HasColumnName("fechaLimite");
            entity.Property(e => e.FechaSolicitud)
                .HasDefaultValueSql("(CONVERT([date],getdate()))", "DF_Vacante_fechaSolicitud")
                .HasColumnName("fechaSolicitud");
            entity.Property(e => e.IdCliente).HasColumnName("idCliente");
            entity.Property(e => e.Modalidad)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("modalidad");
            entity.Property(e => e.Perfil)
                .HasMaxLength(4000)
                .HasColumnName("perfil");
            entity.Property(e => e.SalarioMaximo)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("salarioMaximo");
            entity.Property(e => e.SalarioMinimo)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("salarioMinimo");
            entity.Property(e => e.Ubicacion)
                .HasMaxLength(150)
                .HasColumnName("ubicacion");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Vacantes)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Vacante_Cliente");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
