using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using SistemaRRHH.Entity;

namespace SistemaRRHH.DAT.DBContext;

public partial class SisRrhhPónponpuriContext : DbContext
{
    public SisRrhhPónponpuriContext()
    {
    }

    public SisRrhhPónponpuriContext(DbContextOptions<SisRrhhPónponpuriContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Asistencia> Asistencias { get; set; }

    public virtual DbSet<Ausencia> Ausencias { get; set; }

    public virtual DbSet<BeneficiosEmpleado> BeneficiosEmpleados { get; set; }

    public virtual DbSet<Capacitacione> Capacitaciones { get; set; }

    public virtual DbSet<Cargo> Cargos { get; set; }

    public virtual DbSet<CategoriasCapacitacion> CategoriasCapacitacions { get; set; }

    public virtual DbSet<CategoriasComunicacion> CategoriasComunicacions { get; set; }

    public virtual DbSet<Competencia> Competencias { get; set; }

    public virtual DbSet<Comunicado> Comunicados { get; set; }

    public virtual DbSet<ComunicadosEmpleado> ComunicadosEmpleados { get; set; }

    public virtual DbSet<ConceptosNomina> ConceptosNominas { get; set; }

    public virtual DbSet<ContactosEmergencium> ContactosEmergencia { get; set; }

    public virtual DbSet<Convocatoria> Convocatorias { get; set; }

    public virtual DbSet<Departamento> Departamentos { get; set; }

    public virtual DbSet<DetalleEvaluacionCompetencia> DetalleEvaluacionCompetencias { get; set; }

    public virtual DbSet<DetalleNomina> DetalleNominas { get; set; }

    public virtual DbSet<Empleado> Empleados { get; set; }

    public virtual DbSet<EmpleadosHorario> EmpleadosHorarios { get; set; }

    public virtual DbSet<Entrevista> Entrevistas { get; set; }

    public virtual DbSet<EvaluacionesDesempeno> EvaluacionesDesempenos { get; set; }

    public virtual DbSet<HistorialLaboral> HistorialLaborals { get; set; }

    public virtual DbSet<Horario> Horarios { get; set; }

    public virtual DbSet<Incidencia> Incidencias { get; set; }

    public virtual DbSet<InscripcionesCapacitacion> InscripcionesCapacitacions { get; set; }

    public virtual DbSet<Nomina> Nominas { get; set; }

    public virtual DbSet<Objetivo> Objetivos { get; set; }

    public virtual DbSet<PeriodosEvaluacion> PeriodosEvaluacions { get; set; }

    public virtual DbSet<PeriodosNomina> PeriodosNominas { get; set; }

    public virtual DbSet<Permiso> Permisos { get; set; }

    public virtual DbSet<PermisosLaborale> PermisosLaborales { get; set; }

    public virtual DbSet<Postulacione> Postulaciones { get; set; }

    public virtual DbSet<Postulante> Postulantes { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Sancione> Sanciones { get; set; }

    public virtual DbSet<SeguimientoObjetivo> SeguimientoObjetivos { get; set; }

    public virtual DbSet<SegurosEmpleado> SegurosEmpleados { get; set; }

    public virtual DbSet<SolicitudesVacacione> SolicitudesVacaciones { get; set; }

    public virtual DbSet<TiposAusencium> TiposAusencia { get; set; }

    public virtual DbSet<TiposBeneficio> TiposBeneficios { get; set; }

    public virtual DbSet<TiposIncidencium> TiposIncidencia { get; set; }

    public virtual DbSet<TiposSeguro> TiposSeguros { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Vacacione> Vacaciones { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Asistencia>(entity =>
        {
            entity.HasKey(e => e.IdAsistencia).HasName("PK__asistenc__D0454A9AB80038C6");

            entity.ToTable("asistencias", "Asistencia");

            entity.HasIndex(e => new { e.IdEmpleado, e.Fecha }, "UK_asistencias_empleado_fecha").IsUnique();

            entity.Property(e => e.IdAsistencia).HasColumnName("id_asistencia");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("estado");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.HoraEntrada).HasColumnName("hora_entrada");
            entity.Property(e => e.HoraSalida).HasColumnName("hora_salida");
            entity.Property(e => e.HorasTrabajadas)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(4, 2)")
                .HasColumnName("horas_trabajadas");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.MinutosTardanza)
                .HasDefaultValue(0)
                .HasColumnName("minutos_tardanza");
            entity.Property(e => e.Observaciones)
                .HasColumnType("text")
                .HasColumnName("observaciones");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.Asistencia)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_asistencias_empleados");
        });

        modelBuilder.Entity<Ausencia>(entity =>
        {
            entity.HasKey(e => e.IdAusencia).HasName("PK__ausencia__2A63388209B85946");

            entity.ToTable("ausencias", "Asistencia");

            entity.Property(e => e.IdAusencia).HasColumnName("id_ausencia");
            entity.Property(e => e.AprobadoPor).HasColumnName("aprobado_por");
            entity.Property(e => e.Comentarios)
                .HasColumnType("text")
                .HasColumnName("comentarios");
            entity.Property(e => e.DiasSolicitados).HasColumnName("dias_solicitados");
            entity.Property(e => e.DocumentoAdjunto)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("documento_adjunto");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Pendiente")
                .HasColumnName("estado");
            entity.Property(e => e.FechaAprobacion)
                .HasColumnType("datetime")
                .HasColumnName("fecha_aprobacion");
            entity.Property(e => e.FechaFin).HasColumnName("fecha_fin");
            entity.Property(e => e.FechaInicio).HasColumnName("fecha_inicio");
            entity.Property(e => e.FechaSolicitud)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_solicitud");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.IdTipoAusencia).HasColumnName("id_tipo_ausencia");
            entity.Property(e => e.Motivo)
                .HasColumnType("text")
                .HasColumnName("motivo");

            entity.HasOne(d => d.AprobadoPorNavigation).WithMany(p => p.Ausencia)
                .HasForeignKey(d => d.AprobadoPor)
                .HasConstraintName("FK_ausencias_usuarios");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.Ausencia)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ausencias_empleados");

            entity.HasOne(d => d.IdTipoAusenciaNavigation).WithMany(p => p.Ausencia)
                .HasForeignKey(d => d.IdTipoAusencia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ausencias_tipos");
        });

        modelBuilder.Entity<BeneficiosEmpleado>(entity =>
        {
            entity.HasKey(e => e.IdBeneficioEmpleado).HasName("PK__benefici__C0ADBB5B68F314F4");

            entity.ToTable("beneficios_empleado", "Beneficios");

            entity.Property(e => e.IdBeneficioEmpleado).HasColumnName("id_beneficio_empleado");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Activo")
                .HasColumnName("estado");
            entity.Property(e => e.FechaFin).HasColumnName("fecha_fin");
            entity.Property(e => e.FechaInicio).HasColumnName("fecha_inicio");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.IdTipoBeneficio).HasColumnName("id_tipo_beneficio");
            entity.Property(e => e.MontoAsignado)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("monto_asignado");
            entity.Property(e => e.Observaciones)
                .HasColumnType("text")
                .HasColumnName("observaciones");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.BeneficiosEmpleados)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_beneficios_empleado_empleados");

            entity.HasOne(d => d.IdTipoBeneficioNavigation).WithMany(p => p.BeneficiosEmpleados)
                .HasForeignKey(d => d.IdTipoBeneficio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_beneficios_empleado_tipos_beneficio");
        });

        modelBuilder.Entity<Capacitacione>(entity =>
        {
            entity.HasKey(e => e.IdCapacitacion).HasName("PK__capacita__FA471D9B4F283F07");

            entity.ToTable("capacitaciones", "Capacitacion");

            entity.Property(e => e.IdCapacitacion).HasColumnName("id_capacitacion");
            entity.Property(e => e.Certificado)
                .HasDefaultValue(true)
                .HasColumnName("certificado");
            entity.Property(e => e.Costo)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("costo");
            entity.Property(e => e.CuposMaximos).HasColumnName("cupos_maximos");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.DuracionHoras).HasColumnName("duracion_horas");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Planificada")
                .HasColumnName("estado");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.FechaFin).HasColumnName("fecha_fin");
            entity.Property(e => e.FechaInicio).HasColumnName("fecha_inicio");
            entity.Property(e => e.Horario)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("horario");
            entity.Property(e => e.IdCategoria).HasColumnName("id_categoria");
            entity.Property(e => e.Instructor)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("instructor");
            entity.Property(e => e.LinkVirtual)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("link_virtual");
            entity.Property(e => e.Lugar)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("lugar");
            entity.Property(e => e.Modalidad)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("modalidad");
            entity.Property(e => e.Objetivos)
                .HasColumnType("text")
                .HasColumnName("objetivos");
            entity.Property(e => e.Proveedor)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("proveedor");
            entity.Property(e => e.Titulo)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("titulo");

            entity.HasOne(d => d.IdCategoriaNavigation).WithMany(p => p.Capacitaciones)
                .HasForeignKey(d => d.IdCategoria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_capacitaciones_categorias");
        });

        modelBuilder.Entity<Cargo>(entity =>
        {
            entity.HasKey(e => e.IdCargo).HasName("PK__cargos__D3C09EC5D03D4361");

            entity.ToTable("cargos", "Personal");

            entity.Property(e => e.IdCargo).HasColumnName("id_cargo");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.Estado)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("activo")
                .HasColumnName("estado");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.NivelJerarquico).HasColumnName("nivel_jerarquico");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.SalarioBase)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("salario_base");
        });

        modelBuilder.Entity<CategoriasCapacitacion>(entity =>
        {
            entity.HasKey(e => e.IdCategoria).HasName("PK__categori__CD54BC5A674C5425");

            entity.ToTable("categorias_capacitacion", "Capacitacion");

            entity.Property(e => e.IdCategoria).HasColumnName("id_categoria");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.Estado)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("activo")
                .HasColumnName("estado");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<CategoriasComunicacion>(entity =>
        {
            entity.HasKey(e => e.IdCategoriaComunicacion).HasName("PK__categori__2A73562005D5612E");

            entity.ToTable("categorias_comunicacion", "Comunicacion");

            entity.Property(e => e.IdCategoriaComunicacion).HasColumnName("id_categoria_comunicacion");
            entity.Property(e => e.Color)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("color");
            entity.Property(e => e.Estado)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("activo")
                .HasColumnName("estado");
            entity.Property(e => e.Icono)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("icono");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Competencia>(entity =>
        {
            entity.HasKey(e => e.IdCompetencia).HasName("PK__competen__6803894C7CB68D1B");

            entity.ToTable("competencias", "Desempeno");

            entity.Property(e => e.IdCompetencia).HasColumnName("id_competencia");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.Estado)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("activo")
                .HasColumnName("estado");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.PesoPorcentual)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("peso_porcentual");
            entity.Property(e => e.Tipo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("tipo");
        });

        modelBuilder.Entity<Comunicado>(entity =>
        {
            entity.HasKey(e => e.IdComunicado).HasName("PK__comunica__8C6F3794D2C00076");

            entity.ToTable("comunicados", "Comunicacion");

            entity.Property(e => e.IdComunicado).HasColumnName("id_comunicado");
            entity.Property(e => e.AdjuntoUrl)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("adjunto_url");
            entity.Property(e => e.Contenido)
                .HasColumnType("text")
                .HasColumnName("contenido");
            entity.Property(e => e.Destinatarios)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Todos")
                .HasColumnName("destinatarios");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.FechaPublicacion).HasColumnName("fecha_publicacion");
            entity.Property(e => e.FechaVigenciaFin).HasColumnName("fecha_vigencia_fin");
            entity.Property(e => e.FechaVigenciaInicio).HasColumnName("fecha_vigencia_inicio");
            entity.Property(e => e.IdCategoriaComunicacion).HasColumnName("id_categoria_comunicacion");
            entity.Property(e => e.IdDepartamento).HasColumnName("id_departamento");
            entity.Property(e => e.Prioridad)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Media")
                .HasColumnName("prioridad");
            entity.Property(e => e.PublicadoPor).HasColumnName("publicado_por");
            entity.Property(e => e.Tipo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("tipo");
            entity.Property(e => e.Titulo)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("titulo");
            entity.Property(e => e.Visible)
                .HasDefaultValue(true)
                .HasColumnName("visible");

            entity.HasOne(d => d.IdCategoriaComunicacionNavigation).WithMany(p => p.Comunicados)
                .HasForeignKey(d => d.IdCategoriaComunicacion)
                .HasConstraintName("FK_comunicados_categorias");

            entity.HasOne(d => d.IdDepartamentoNavigation).WithMany(p => p.Comunicados)
                .HasForeignKey(d => d.IdDepartamento)
                .HasConstraintName("FK_comunicados_departamentos");

            entity.HasOne(d => d.PublicadoPorNavigation).WithMany(p => p.Comunicados)
                .HasForeignKey(d => d.PublicadoPor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_comunicados_usuarios");
        });

        modelBuilder.Entity<ComunicadosEmpleado>(entity =>
        {
            entity.HasKey(e => new { e.IdComunicado, e.IdEmpleado }).HasName("PK__comunica__D4E466ADE2D6D737");

            entity.ToTable("comunicados_empleados", "Comunicacion");

            entity.Property(e => e.IdComunicado).HasColumnName("id_comunicado");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.FechaLectura)
                .HasColumnType("datetime")
                .HasColumnName("fecha_lectura");
            entity.Property(e => e.Leido)
                .HasDefaultValue(false)
                .HasColumnName("leido");

            entity.HasOne(d => d.IdComunicadoNavigation).WithMany(p => p.ComunicadosEmpleados)
                .HasForeignKey(d => d.IdComunicado)
                .HasConstraintName("FK_comunicados_empleados_comunicados");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.ComunicadosEmpleados)
                .HasForeignKey(d => d.IdEmpleado)
                .HasConstraintName("FK_comunicados_empleados_empleados");
        });

        modelBuilder.Entity<ConceptosNomina>(entity =>
        {
            entity.HasKey(e => e.IdConcepto).HasName("PK__concepto__4B70853E664075BB");

            entity.ToTable("conceptos_nomina", "Nomina");

            entity.HasIndex(e => e.Codigo, "UQ__concepto__40F9A2061F392E9D").IsUnique();

            entity.Property(e => e.IdConcepto).HasColumnName("id_concepto");
            entity.Property(e => e.AfectoEssalud)
                .HasDefaultValue(false)
                .HasColumnName("afecto_essalud");
            entity.Property(e => e.AfectoQuintaCategoria)
                .HasDefaultValue(false)
                .HasColumnName("afecto_quinta_categoria");
            entity.Property(e => e.BaseCalculo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("base_calculo");
            entity.Property(e => e.Codigo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("codigo");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.EsFijo)
                .HasDefaultValue(false)
                .HasColumnName("es_fijo");
            entity.Property(e => e.Estado)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("activo")
                .HasColumnName("estado");
            entity.Property(e => e.Formula)
                .HasColumnType("text")
                .HasColumnName("formula");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.Tipo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("tipo");
            entity.Property(e => e.Valor)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("valor");
        });

        modelBuilder.Entity<ContactosEmergencium>(entity =>
        {
            entity.HasKey(e => e.IdContacto).HasName("PK__contacto__099A52B85ABD3670");

            entity.ToTable("contactos_emergencia", "Personal");

            entity.Property(e => e.IdContacto).HasColumnName("id_contacto");
            entity.Property(e => e.Direccion)
                .HasColumnType("text")
                .HasColumnName("direccion");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.NombreCompleto)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("nombre_completo");
            entity.Property(e => e.Parentesco)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("parentesco");
            entity.Property(e => e.Telefono)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("telefono");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.ContactosEmergencia)
                .HasForeignKey(d => d.IdEmpleado)
                .HasConstraintName("FK_contactos_emergencia_empleados");
        });

        modelBuilder.Entity<Convocatoria>(entity =>
        {
            entity.HasKey(e => e.IdConvocatoria).HasName("PK__convocat__2EAE64DB73FE8BFE");

            entity.ToTable("convocatorias", "Reclutamiento");

            entity.Property(e => e.IdConvocatoria).HasColumnName("id_convocatoria");
            entity.Property(e => e.DescripcionPuesto)
                .HasColumnType("text")
                .HasColumnName("descripcion_puesto");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Borrador")
                .HasColumnName("estado");
            entity.Property(e => e.FechaCierre).HasColumnName("fecha_cierre");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.FechaInicio).HasColumnName("fecha_inicio");
            entity.Property(e => e.IdCargo).HasColumnName("id_cargo");
            entity.Property(e => e.IdDepartamento).HasColumnName("id_departamento");
            entity.Property(e => e.Requisitos)
                .HasColumnType("text")
                .HasColumnName("requisitos");
            entity.Property(e => e.Responsable).HasColumnName("responsable");
            entity.Property(e => e.SalarioMaximo)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("salario_maximo");
            entity.Property(e => e.SalarioMinimo)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("salario_minimo");
            entity.Property(e => e.TipoContrato)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("tipo_contrato");
            entity.Property(e => e.Titulo)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("titulo");
            entity.Property(e => e.Vacantes)
                .HasDefaultValue(1)
                .HasColumnName("vacantes");

            entity.HasOne(d => d.IdCargoNavigation).WithMany(p => p.Convocatoria)
                .HasForeignKey(d => d.IdCargo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_convocatorias_cargos");

            entity.HasOne(d => d.IdDepartamentoNavigation).WithMany(p => p.Convocatoria)
                .HasForeignKey(d => d.IdDepartamento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_convocatorias_departamentos");

            entity.HasOne(d => d.ResponsableNavigation).WithMany(p => p.Convocatoria)
                .HasForeignKey(d => d.Responsable)
                .HasConstraintName("FK_convocatorias_usuarios");
        });

        modelBuilder.Entity<Departamento>(entity =>
        {
            entity.HasKey(e => e.IdDepartamento).HasName("PK__departam__64F37A1695C61CA5");

            entity.ToTable("departamentos", "Personal");

            entity.Property(e => e.IdDepartamento).HasColumnName("id_departamento");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.Estado)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("activo")
                .HasColumnName("estado");
            entity.Property(e => e.IdJefe).HasColumnName("id_jefe");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre");

            entity.HasOne(d => d.IdJefeNavigation).WithMany(p => p.Departamentos)
                .HasForeignKey(d => d.IdJefe)
                .HasConstraintName("FK_departamentos_empleados");
        });

        modelBuilder.Entity<DetalleEvaluacionCompetencia>(entity =>
        {
            entity.HasKey(e => e.IdDetalle).HasName("PK__detalle___4F1332DEE1C79721");

            entity.ToTable("detalle_evaluacion_competencias", "Desempeno");

            entity.Property(e => e.IdDetalle).HasColumnName("id_detalle");
            entity.Property(e => e.Comentario)
                .HasColumnType("text")
                .HasColumnName("comentario");
            entity.Property(e => e.IdCompetencia).HasColumnName("id_competencia");
            entity.Property(e => e.IdEvaluacion).HasColumnName("id_evaluacion");
            entity.Property(e => e.Puntaje)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("puntaje");

            entity.HasOne(d => d.IdCompetenciaNavigation).WithMany(p => p.DetalleEvaluacionCompetencia)
                .HasForeignKey(d => d.IdCompetencia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_detalle_evaluacion_competencias_competencias");

            entity.HasOne(d => d.IdEvaluacionNavigation).WithMany(p => p.DetalleEvaluacionCompetencia)
                .HasForeignKey(d => d.IdEvaluacion)
                .HasConstraintName("FK_detalle_evaluacion_competencias_evaluaciones");
        });

        modelBuilder.Entity<DetalleNomina>(entity =>
        {
            entity.HasKey(e => e.IdDetalle).HasName("PK__detalle___4F1332DE691979D9");

            entity.ToTable("detalle_nomina", "Nomina");

            entity.Property(e => e.IdDetalle).HasColumnName("id_detalle");
            entity.Property(e => e.Cantidad)
                .HasDefaultValue(1m)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("cantidad");
            entity.Property(e => e.IdConcepto).HasColumnName("id_concepto");
            entity.Property(e => e.IdNomina).HasColumnName("id_nomina");
            entity.Property(e => e.Monto)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("monto");
            entity.Property(e => e.Observaciones)
                .HasColumnType("text")
                .HasColumnName("observaciones");

            entity.HasOne(d => d.IdConceptoNavigation).WithMany(p => p.DetalleNominas)
                .HasForeignKey(d => d.IdConcepto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_detalle_nomina_conceptos");

            entity.HasOne(d => d.IdNominaNavigation).WithMany(p => p.DetalleNominas)
                .HasForeignKey(d => d.IdNomina)
                .HasConstraintName("FK_detalle_nomina_nominas");
        });

        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.IdEmpleado).HasName("PK__empleado__88B51394E4A84778");

            entity.ToTable("empleados", "Personal");

            entity.HasIndex(e => e.IdUsuario, "UQ__empleado__4E3E04AC058BE387").IsUnique();

            entity.HasIndex(e => e.CodigoEmpleado, "UQ__empleado__CDEF1DDF5FC09A85").IsUnique();

            entity.HasIndex(e => e.Dni, "UQ__empleado__D87608A75DD30C7B").IsUnique();

            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.ApellidoMaterno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("apellido_materno");
            entity.Property(e => e.ApellidoPaterno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("apellido_paterno");
            entity.Property(e => e.Banco)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("banco");
            entity.Property(e => e.Cci)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("cci");
            entity.Property(e => e.Celular)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("celular");
            entity.Property(e => e.CodigoEmpleado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("codigo_empleado");
            entity.Property(e => e.DepartamentoUbicacion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("departamento_ubicacion");
            entity.Property(e => e.Direccion)
                .HasColumnType("text")
                .HasColumnName("direccion");
            entity.Property(e => e.Distrito)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("distrito");
            entity.Property(e => e.Dni)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("dni");
            entity.Property(e => e.EmailCorporativo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email_corporativo");
            entity.Property(e => e.EmailPersonal)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email_personal");
            entity.Property(e => e.EstadoCivil)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("estado_civil");
            entity.Property(e => e.EstadoLaboral)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Activo")
                .HasColumnName("estado_laboral");
            entity.Property(e => e.FechaIngreso).HasColumnName("fecha_ingreso");
            entity.Property(e => e.FechaNacimiento).HasColumnName("fecha_nacimiento");
            entity.Property(e => e.Genero)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("genero");
            entity.Property(e => e.IdCargo).HasColumnName("id_cargo");
            entity.Property(e => e.IdDepartamento).HasColumnName("id_departamento");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.Nombres)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombres");
            entity.Property(e => e.NumeroCuenta)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("numero_cuenta");
            entity.Property(e => e.Provincia)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("provincia");
            entity.Property(e => e.RegimenLaboral)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("regimen_laboral");
            entity.Property(e => e.Telefono)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("telefono");
            entity.Property(e => e.TipoContrato)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("tipo_contrato");
            entity.Property(e => e.TipoCuenta)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("tipo_cuenta");

            entity.HasOne(d => d.IdCargoNavigation).WithMany(p => p.Empleados)
                .HasForeignKey(d => d.IdCargo)
                .HasConstraintName("FK_empleados_cargos");

            entity.HasOne(d => d.IdDepartamentoNavigation).WithMany(p => p.Empleados)
                .HasForeignKey(d => d.IdDepartamento)
                .HasConstraintName("FK_empleados_departamentos");

            entity.HasOne(d => d.IdUsuarioNavigation).WithOne(p => p.Empleado)
                .HasForeignKey<Empleado>(d => d.IdUsuario)
                .HasConstraintName("FK_empleados_usuarios");
        });

        modelBuilder.Entity<EmpleadosHorario>(entity =>
        {
            entity.HasKey(e => new { e.IdEmpleado, e.IdHorario, e.FechaAsignacion }).HasName("PK__empleado__9C105C79A4DCEAFE");

            entity.ToTable("empleados_horarios", "Asistencia");

            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.IdHorario).HasColumnName("id_horario");
            entity.Property(e => e.FechaAsignacion).HasColumnName("fecha_asignacion");
            entity.Property(e => e.FechaFin).HasColumnName("fecha_fin");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.EmpleadosHorarios)
                .HasForeignKey(d => d.IdEmpleado)
                .HasConstraintName("FK_empleados_horarios_empleados");

            entity.HasOne(d => d.IdHorarioNavigation).WithMany(p => p.EmpleadosHorarios)
                .HasForeignKey(d => d.IdHorario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_empleados_horarios_horarios");
        });

        modelBuilder.Entity<Entrevista>(entity =>
        {
            entity.HasKey(e => e.IdEntrevista).HasName("PK__entrevis__CAF89ECC4BE4E01C");

            entity.ToTable("entrevistas", "Reclutamiento");

            entity.Property(e => e.IdEntrevista).HasColumnName("id_entrevista");
            entity.Property(e => e.Comentarios)
                .HasColumnType("text")
                .HasColumnName("comentarios");
            entity.Property(e => e.DuracionMinutos).HasColumnName("duracion_minutos");
            entity.Property(e => e.FechaEntrevista)
                .HasColumnType("datetime")
                .HasColumnName("fecha_entrevista");
            entity.Property(e => e.IdEntrevistador).HasColumnName("id_entrevistador");
            entity.Property(e => e.IdPostulacion).HasColumnName("id_postulacion");
            entity.Property(e => e.LinkVirtual)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("link_virtual");
            entity.Property(e => e.Lugar)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("lugar");
            entity.Property(e => e.Puntaje)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("puntaje");
            entity.Property(e => e.Resultado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Pendiente")
                .HasColumnName("resultado");
            entity.Property(e => e.TipoEntrevista)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("tipo_entrevista");

            entity.HasOne(d => d.IdEntrevistadorNavigation).WithMany(p => p.Entrevista)
                .HasForeignKey(d => d.IdEntrevistador)
                .HasConstraintName("FK_entrevistas_usuarios");

            entity.HasOne(d => d.IdPostulacionNavigation).WithMany(p => p.Entrevista)
                .HasForeignKey(d => d.IdPostulacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_entrevistas_postulaciones");
        });

        modelBuilder.Entity<EvaluacionesDesempeno>(entity =>
        {
            entity.HasKey(e => e.IdEvaluacion).HasName("PK__evaluaci__65DE60C58D49CF7E");

            entity.ToTable("evaluaciones_desempeno", "Desempeno");

            entity.HasIndex(e => new { e.IdEmpleado, e.IdPeriodoEvaluacion, e.IdEvaluador }, "UK_evaluaciones_desempeno").IsUnique();

            entity.Property(e => e.IdEvaluacion).HasColumnName("id_evaluacion");
            entity.Property(e => e.AreasMejora)
                .HasColumnType("text")
                .HasColumnName("areas_mejora");
            entity.Property(e => e.Calificacion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("calificacion");
            entity.Property(e => e.Comentarios)
                .HasColumnType("text")
                .HasColumnName("comentarios");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Pendiente")
                .HasColumnName("estado");
            entity.Property(e => e.FechaAprobacion).HasColumnName("fecha_aprobacion");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.FechaEvaluacion).HasColumnName("fecha_evaluacion");
            entity.Property(e => e.Fortalezas)
                .HasColumnType("text")
                .HasColumnName("fortalezas");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.IdEvaluador).HasColumnName("id_evaluador");
            entity.Property(e => e.IdPeriodoEvaluacion).HasColumnName("id_periodo_evaluacion");
            entity.Property(e => e.PlanDesarrollo)
                .HasColumnType("text")
                .HasColumnName("plan_desarrollo");
            entity.Property(e => e.PuntajeTotal)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("puntaje_total");
            entity.Property(e => e.TipoEvaluacion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("tipo_evaluacion");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.EvaluacionesDesempenoIdEmpleadoNavigations)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_evaluaciones_desempeno_empleados");

            entity.HasOne(d => d.IdEvaluadorNavigation).WithMany(p => p.EvaluacionesDesempenoIdEvaluadorNavigations)
                .HasForeignKey(d => d.IdEvaluador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_evaluaciones_desempeno_evaluador");

            entity.HasOne(d => d.IdPeriodoEvaluacionNavigation).WithMany(p => p.EvaluacionesDesempenos)
                .HasForeignKey(d => d.IdPeriodoEvaluacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_evaluaciones_desempeno_periodos");
        });

        modelBuilder.Entity<HistorialLaboral>(entity =>
        {
            entity.HasKey(e => e.IdHistorial).HasName("PK__historia__76E6C50230BD2D96");

            entity.ToTable("historial_laboral", "Personal");

            entity.Property(e => e.IdHistorial).HasColumnName("id_historial");
            entity.Property(e => e.FechaFin).HasColumnName("fecha_fin");
            entity.Property(e => e.FechaInicio).HasColumnName("fecha_inicio");
            entity.Property(e => e.IdCargo).HasColumnName("id_cargo");
            entity.Property(e => e.IdDepartamento).HasColumnName("id_departamento");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.MotivoCambio)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("motivo_cambio");
            entity.Property(e => e.Observaciones)
                .HasColumnType("text")
                .HasColumnName("observaciones");

            entity.HasOne(d => d.IdCargoNavigation).WithMany(p => p.HistorialLaborals)
                .HasForeignKey(d => d.IdCargo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_historial_laboral_cargos");

            entity.HasOne(d => d.IdDepartamentoNavigation).WithMany(p => p.HistorialLaborals)
                .HasForeignKey(d => d.IdDepartamento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_historial_laboral_departamentos");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.HistorialLaborals)
                .HasForeignKey(d => d.IdEmpleado)
                .HasConstraintName("FK_historial_laboral_empleados");
        });

        modelBuilder.Entity<Horario>(entity =>
        {
            entity.HasKey(e => e.IdHorario).HasName("PK__horarios__C5836D6910423CCA");

            entity.ToTable("horarios", "Asistencia");

            entity.Property(e => e.IdHorario).HasColumnName("id_horario");
            entity.Property(e => e.DiasLaborales)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("dias_laborales");
            entity.Property(e => e.Estado)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("activo")
                .HasColumnName("estado");
            entity.Property(e => e.HoraEntrada).HasColumnName("hora_entrada");
            entity.Property(e => e.HoraSalida).HasColumnName("hora_salida");
            entity.Property(e => e.HorasTrabajo)
                .HasColumnType("decimal(4, 2)")
                .HasColumnName("horas_trabajo");
            entity.Property(e => e.MinutosTolerancia)
                .HasDefaultValue(10)
                .HasColumnName("minutos_tolerancia");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Incidencia>(entity =>
        {
            entity.HasKey(e => e.IdIncidencia).HasName("PK__incidenc__D7757E76507863EE");

            entity.ToTable("incidencias", "Incidencias");

            entity.Property(e => e.IdIncidencia).HasColumnName("id_incidencia");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Registrada")
                .HasColumnName("estado");
            entity.Property(e => e.Evidencias)
                .HasColumnType("text")
                .HasColumnName("evidencias");
            entity.Property(e => e.FechaIncidencia).HasColumnName("fecha_incidencia");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.IdTipoIncidencia).HasColumnName("id_tipo_incidencia");
            entity.Property(e => e.ReportadoPor).HasColumnName("reportado_por");
            entity.Property(e => e.Testigos)
                .HasColumnType("text")
                .HasColumnName("testigos");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.Incidencia)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_incidencias_empleados");

            entity.HasOne(d => d.IdTipoIncidenciaNavigation).WithMany(p => p.Incidencia)
                .HasForeignKey(d => d.IdTipoIncidencia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_incidencias_tipos_incidencia");

            entity.HasOne(d => d.ReportadoPorNavigation).WithMany(p => p.Incidencia)
                .HasForeignKey(d => d.ReportadoPor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_incidencias_usuarios");
        });

        modelBuilder.Entity<InscripcionesCapacitacion>(entity =>
        {
            entity.HasKey(e => e.IdInscripcion).HasName("PK__inscripc__CB0117BA953214A7");

            entity.ToTable("inscripciones_capacitacion", "Capacitacion");

            entity.HasIndex(e => new { e.IdCapacitacion, e.IdEmpleado }, "UK_inscripciones_capacitacion").IsUnique();

            entity.Property(e => e.IdInscripcion).HasColumnName("id_inscripcion");
            entity.Property(e => e.Aprobado).HasColumnName("aprobado");
            entity.Property(e => e.CertificadoEmitido)
                .HasDefaultValue(false)
                .HasColumnName("certificado_emitido");
            entity.Property(e => e.Comentarios)
                .HasColumnType("text")
                .HasColumnName("comentarios");
            entity.Property(e => e.EstadoInscripcion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Inscrito")
                .HasColumnName("estado_inscripcion");
            entity.Property(e => e.FechaCertificado).HasColumnName("fecha_certificado");
            entity.Property(e => e.FechaInscripcion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_inscripcion");
            entity.Property(e => e.HorasAsistidas).HasColumnName("horas_asistidas");
            entity.Property(e => e.IdCapacitacion).HasColumnName("id_capacitacion");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.Nota)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("nota");

            entity.HasOne(d => d.IdCapacitacionNavigation).WithMany(p => p.InscripcionesCapacitacions)
                .HasForeignKey(d => d.IdCapacitacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_inscripciones_capacitacion_capacitaciones");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.InscripcionesCapacitacions)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_inscripciones_capacitacion_empleados");
        });

        modelBuilder.Entity<Nomina>(entity =>
        {
            entity.HasKey(e => e.IdNomina).HasName("PK__nominas__1E7025F632489EE0");

            entity.ToTable("nominas", "Nomina");

            entity.HasIndex(e => new { e.IdEmpleado, e.IdPeriodo }, "UK_nominas_empleado_periodo").IsUnique();

            entity.Property(e => e.IdNomina).HasColumnName("id_nomina");
            entity.Property(e => e.Afp)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("afp");
            entity.Property(e => e.ComisionAfp)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("comision_afp");
            entity.Property(e => e.Essalud)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("essalud");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Borrador")
                .HasColumnName("estado");
            entity.Property(e => e.FechaAprobacion)
                .HasColumnType("datetime")
                .HasColumnName("fecha_aprobacion");
            entity.Property(e => e.FechaCalculo)
                .HasColumnType("datetime")
                .HasColumnName("fecha_calculo");
            entity.Property(e => e.FechaPago)
                .HasColumnType("datetime")
                .HasColumnName("fecha_pago");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.IdPeriodo).HasColumnName("id_periodo");
            entity.Property(e => e.Observaciones)
                .HasColumnType("text")
                .HasColumnName("observaciones");
            entity.Property(e => e.Onp)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("onp");
            entity.Property(e => e.RetencionQuinta)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("retencion_quinta");
            entity.Property(e => e.SeguroAfp)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("seguro_afp");
            entity.Property(e => e.SueldoBase)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("sueldo_base");
            entity.Property(e => e.SueldoNeto)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("sueldo_neto");
            entity.Property(e => e.TotalAportaciones)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("total_aportaciones");
            entity.Property(e => e.TotalDescuentos)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("total_descuentos");
            entity.Property(e => e.TotalIngresos)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("total_ingresos");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.Nominas)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_nominas_empleados");

            entity.HasOne(d => d.IdPeriodoNavigation).WithMany(p => p.Nominas)
                .HasForeignKey(d => d.IdPeriodo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_nominas_periodos");
        });

        modelBuilder.Entity<Objetivo>(entity =>
        {
            entity.HasKey(e => e.IdObjetivo).HasName("PK__objetivo__380EF46077B11579");

            entity.ToTable("objetivos", "Desempeno");

            entity.Property(e => e.IdObjetivo).HasColumnName("id_objetivo");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Pendiente")
                .HasColumnName("estado");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.IdPeriodoEvaluacion).HasColumnName("id_periodo_evaluacion");
            entity.Property(e => e.Indicador)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("indicador");
            entity.Property(e => e.Meta)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("meta");
            entity.Property(e => e.PesoPorcentual)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("peso_porcentual");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.Objetivos)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_objetivos_empleados");

            entity.HasOne(d => d.IdPeriodoEvaluacionNavigation).WithMany(p => p.Objetivos)
                .HasForeignKey(d => d.IdPeriodoEvaluacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_objetivos_periodos_evaluacion");
        });

        modelBuilder.Entity<PeriodosEvaluacion>(entity =>
        {
            entity.HasKey(e => e.IdPeriodoEvaluacion).HasName("PK__periodos__CC8A9C448A30C9E4");

            entity.ToTable("periodos_evaluacion", "Desempeno");

            entity.Property(e => e.IdPeriodoEvaluacion).HasColumnName("id_periodo_evaluacion");
            entity.Property(e => e.Anio).HasColumnName("anio");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Planificado")
                .HasColumnName("estado");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.FechaFin).HasColumnName("fecha_fin");
            entity.Property(e => e.FechaInicio).HasColumnName("fecha_inicio");
            entity.Property(e => e.FechaLimiteEvaluacion).HasColumnName("fecha_limite_evaluacion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.Periodo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("periodo");
        });

        modelBuilder.Entity<PeriodosNomina>(entity =>
        {
            entity.HasKey(e => e.IdPeriodo).HasName("PK__periodos__801188B7EF1754D3");

            entity.ToTable("periodos_nomina", "Nomina");

            entity.HasIndex(e => new { e.Anio, e.Mes }, "UK_periodos_nomina").IsUnique();

            entity.Property(e => e.IdPeriodo).HasColumnName("id_periodo");
            entity.Property(e => e.Anio).HasColumnName("anio");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Abierto")
                .HasColumnName("estado");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.FechaFin).HasColumnName("fecha_fin");
            entity.Property(e => e.FechaInicio).HasColumnName("fecha_inicio");
            entity.Property(e => e.FechaPago).HasColumnName("fecha_pago");
            entity.Property(e => e.Mes).HasColumnName("mes");
        });

        modelBuilder.Entity<Permiso>(entity =>
        {
            entity.HasKey(e => e.IdPermiso).HasName("PK__permisos__228F224F549B100D");

            entity.ToTable("permisos", "Seguridad");

            entity.HasIndex(e => e.Nombre, "UQ__permisos__72AFBCC629CEF612").IsUnique();

            entity.Property(e => e.IdPermiso).HasColumnName("id_permiso");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.Modulo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("modulo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<PermisosLaborale>(entity =>
        {
            entity.HasKey(e => e.IdPermisoLaboral).HasName("PK__permisos__CD22D941C095E9C5");

            entity.ToTable("permisos_laborales", "Vacaciones");

            entity.Property(e => e.IdPermisoLaboral).HasColumnName("id_permiso_laboral");
            entity.Property(e => e.AprobadoPor).HasColumnName("aprobado_por");
            entity.Property(e => e.Comentarios)
                .HasColumnType("text")
                .HasColumnName("comentarios");
            entity.Property(e => e.ConGoceHaber)
                .HasDefaultValue(true)
                .HasColumnName("con_goce_haber");
            entity.Property(e => e.DocumentoAdjunto)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("documento_adjunto");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Pendiente")
                .HasColumnName("estado");
            entity.Property(e => e.FechaAprobacion)
                .HasColumnType("datetime")
                .HasColumnName("fecha_aprobacion");
            entity.Property(e => e.FechaPermiso).HasColumnName("fecha_permiso");
            entity.Property(e => e.FechaSolicitud)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_solicitud");
            entity.Property(e => e.HoraFin).HasColumnName("hora_fin");
            entity.Property(e => e.HoraInicio).HasColumnName("hora_inicio");
            entity.Property(e => e.HorasSolicitadas)
                .HasColumnType("decimal(4, 2)")
                .HasColumnName("horas_solicitadas");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.Motivo)
                .HasColumnType("text")
                .HasColumnName("motivo");
            entity.Property(e => e.TipoPermiso)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("tipo_permiso");

            entity.HasOne(d => d.AprobadoPorNavigation).WithMany(p => p.PermisosLaborales)
                .HasForeignKey(d => d.AprobadoPor)
                .HasConstraintName("FK_permisos_laborales_usuarios");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.PermisosLaborales)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_permisos_laborales_empleados");
        });

        modelBuilder.Entity<Postulacione>(entity =>
        {
            entity.HasKey(e => e.IdPostulacion).HasName("PK__postulac__533D250E518F78F3");

            entity.ToTable("postulaciones", "Reclutamiento");

            entity.HasIndex(e => new { e.IdConvocatoria, e.IdPostulante }, "UK_postulaciones").IsUnique();

            entity.Property(e => e.IdPostulacion).HasColumnName("id_postulacion");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Recibida")
                .HasColumnName("estado");
            entity.Property(e => e.FechaPostulacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_postulacion");
            entity.Property(e => e.IdConvocatoria).HasColumnName("id_convocatoria");
            entity.Property(e => e.IdPostulante).HasColumnName("id_postulante");
            entity.Property(e => e.Observaciones)
                .HasColumnType("text")
                .HasColumnName("observaciones");
            entity.Property(e => e.Puntaje)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("puntaje");

            entity.HasOne(d => d.IdConvocatoriaNavigation).WithMany(p => p.Postulaciones)
                .HasForeignKey(d => d.IdConvocatoria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_postulaciones_convocatorias");

            entity.HasOne(d => d.IdPostulanteNavigation).WithMany(p => p.Postulaciones)
                .HasForeignKey(d => d.IdPostulante)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_postulaciones_postulantes");
        });

        modelBuilder.Entity<Postulante>(entity =>
        {
            entity.HasKey(e => e.IdPostulante).HasName("PK__postulan__9EA5C4D1371B3E6C");

            entity.ToTable("postulantes", "Reclutamiento");

            entity.HasIndex(e => e.Dni, "UQ__postulan__D87608A78E4C8CE4").IsUnique();

            entity.Property(e => e.IdPostulante).HasColumnName("id_postulante");
            entity.Property(e => e.ApellidoMaterno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("apellido_materno");
            entity.Property(e => e.ApellidoPaterno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("apellido_paterno");
            entity.Property(e => e.Celular)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("celular");
            entity.Property(e => e.CvUrl)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("cv_url");
            entity.Property(e => e.Direccion)
                .HasColumnType("text")
                .HasColumnName("direccion");
            entity.Property(e => e.Dni)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("dni");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.FechaNacimiento).HasColumnName("fecha_nacimiento");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.Genero)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("genero");
            entity.Property(e => e.LinkedinUrl)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("linkedin_url");
            entity.Property(e => e.Nombres)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombres");
            entity.Property(e => e.Telefono)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("telefono");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("PK__roles__6ABCB5E084411524");

            entity.ToTable("roles", "Seguridad");

            entity.HasIndex(e => e.Nombre, "UQ__roles__72AFBCC6D600B923").IsUnique();

            entity.Property(e => e.IdRol).HasColumnName("id_rol");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.Estado)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("activo")
                .HasColumnName("estado");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre");

            entity.HasMany(d => d.IdPermisos).WithMany(p => p.IdRols)
                .UsingEntity<Dictionary<string, object>>(
                    "RolesPermiso",
                    r => r.HasOne<Permiso>().WithMany()
                        .HasForeignKey("IdPermiso")
                        .HasConstraintName("FK_roles_permisos_permisos"),
                    l => l.HasOne<Role>().WithMany()
                        .HasForeignKey("IdRol")
                        .HasConstraintName("FK_roles_permisos_roles"),
                    j =>
                    {
                        j.HasKey("IdRol", "IdPermiso").HasName("PK__roles_pe__889447C49515CA1D");
                        j.ToTable("roles_permisos", "Seguridad");
                        j.IndexerProperty<int>("IdRol").HasColumnName("id_rol");
                        j.IndexerProperty<int>("IdPermiso").HasColumnName("id_permiso");
                    });
        });

        modelBuilder.Entity<Sancione>(entity =>
        {
            entity.HasKey(e => e.IdSancion).HasName("PK__sancione__40D35AF39FE617EB");

            entity.ToTable("sanciones", "Incidencias");

            entity.Property(e => e.IdSancion).HasColumnName("id_sancion");
            entity.Property(e => e.AprobadoPor).HasColumnName("aprobado_por");
            entity.Property(e => e.ArchivoDocumento)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("archivo_documento");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.DiasSuspension).HasColumnName("dias_suspension");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Propuesta")
                .HasColumnName("estado");
            entity.Property(e => e.FechaAprobacion).HasColumnName("fecha_aprobacion");
            entity.Property(e => e.FechaFin).HasColumnName("fecha_fin");
            entity.Property(e => e.FechaInicio).HasColumnName("fecha_inicio");
            entity.Property(e => e.FechaNotificacion).HasColumnName("fecha_notificacion");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.IdIncidencia).HasColumnName("id_incidencia");
            entity.Property(e => e.MontoMulta)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("monto_multa");
            entity.Property(e => e.Notificado)
                .HasDefaultValue(false)
                .HasColumnName("notificado");
            entity.Property(e => e.TipoSancion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("tipo_sancion");

            entity.HasOne(d => d.AprobadoPorNavigation).WithMany(p => p.Sanciones)
                .HasForeignKey(d => d.AprobadoPor)
                .HasConstraintName("FK_sanciones_usuarios");

            entity.HasOne(d => d.IdIncidenciaNavigation).WithMany(p => p.Sanciones)
                .HasForeignKey(d => d.IdIncidencia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_sanciones_incidencias");
        });

        modelBuilder.Entity<SeguimientoObjetivo>(entity =>
        {
            entity.HasKey(e => e.IdSeguimiento).HasName("PK__seguimie__127E9A1A57485408");

            entity.ToTable("seguimiento_objetivos", "Desempeno");

            entity.Property(e => e.IdSeguimiento).HasColumnName("id_seguimiento");
            entity.Property(e => e.AvancePorcentual)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("avance_porcentual");
            entity.Property(e => e.Dificultades)
                .HasColumnType("text")
                .HasColumnName("dificultades");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.FechaSeguimiento).HasColumnName("fecha_seguimiento");
            entity.Property(e => e.IdObjetivo).HasColumnName("id_objetivo");
            entity.Property(e => e.Logros)
                .HasColumnType("text")
                .HasColumnName("logros");
            entity.Property(e => e.Observaciones)
                .HasColumnType("text")
                .HasColumnName("observaciones");

            entity.HasOne(d => d.IdObjetivoNavigation).WithMany(p => p.SeguimientoObjetivos)
                .HasForeignKey(d => d.IdObjetivo)
                .HasConstraintName("FK_seguimiento_objetivos_objetivos");
        });

        modelBuilder.Entity<SegurosEmpleado>(entity =>
        {
            entity.HasKey(e => e.IdSeguroEmpleado).HasName("PK__seguros___4F246A7AEDC640B3");

            entity.ToTable("seguros_empleado", "Beneficios");

            entity.Property(e => e.IdSeguroEmpleado).HasColumnName("id_seguro_empleado");
            entity.Property(e => e.Beneficiarios)
                .HasColumnType("text")
                .HasColumnName("beneficiarios");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Activo")
                .HasColumnName("estado");
            entity.Property(e => e.FechaFin).HasColumnName("fecha_fin");
            entity.Property(e => e.FechaInicio).HasColumnName("fecha_inicio");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.IdTipoSeguro).HasColumnName("id_tipo_seguro");
            entity.Property(e => e.NumeroPoliza)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("numero_poliza");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.SegurosEmpleados)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_seguros_empleado_empleados");

            entity.HasOne(d => d.IdTipoSeguroNavigation).WithMany(p => p.SegurosEmpleados)
                .HasForeignKey(d => d.IdTipoSeguro)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_seguros_empleado_tipos_seguro");
        });

        modelBuilder.Entity<SolicitudesVacacione>(entity =>
        {
            entity.HasKey(e => e.IdSolicitud).HasName("PK__solicitu__5C0C31F3057FE8C9");

            entity.ToTable("solicitudes_vacaciones", "Vacaciones");

            entity.Property(e => e.IdSolicitud).HasColumnName("id_solicitud");
            entity.Property(e => e.AprobadoPor).HasColumnName("aprobado_por");
            entity.Property(e => e.Comentarios)
                .HasColumnType("text")
                .HasColumnName("comentarios");
            entity.Property(e => e.DiasSolicitados).HasColumnName("dias_solicitados");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Pendiente")
                .HasColumnName("estado");
            entity.Property(e => e.FechaAprobacion)
                .HasColumnType("datetime")
                .HasColumnName("fecha_aprobacion");
            entity.Property(e => e.FechaFin).HasColumnName("fecha_fin");
            entity.Property(e => e.FechaInicio).HasColumnName("fecha_inicio");
            entity.Property(e => e.FechaSolicitud)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_solicitud");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.Motivo)
                .HasColumnType("text")
                .HasColumnName("motivo");

            entity.HasOne(d => d.AprobadoPorNavigation).WithMany(p => p.SolicitudesVacaciones)
                .HasForeignKey(d => d.AprobadoPor)
                .HasConstraintName("FK_solicitudes_vacaciones_usuarios");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.SolicitudesVacaciones)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_solicitudes_vacaciones_empleados");
        });

        modelBuilder.Entity<TiposAusencium>(entity =>
        {
            entity.HasKey(e => e.IdTipoAusencia).HasName("PK__tipos_au__52AD8CA72AA52DC5");

            entity.ToTable("tipos_ausencia", "Asistencia");

            entity.Property(e => e.IdTipoAusencia).HasColumnName("id_tipo_ausencia");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.DiasMaximo).HasColumnName("dias_maximo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.Remunerado)
                .HasDefaultValue(true)
                .HasColumnName("remunerado");
            entity.Property(e => e.RequiereJustificacion)
                .HasDefaultValue(true)
                .HasColumnName("requiere_justificacion");
        });

        modelBuilder.Entity<TiposBeneficio>(entity =>
        {
            entity.HasKey(e => e.IdTipoBeneficio).HasName("PK__tipos_be__CFE5FB248F7E83F6");

            entity.ToTable("tipos_beneficio", "Beneficios");

            entity.Property(e => e.IdTipoBeneficio).HasColumnName("id_tipo_beneficio");
            entity.Property(e => e.AfectoImpuesto)
                .HasDefaultValue(false)
                .HasColumnName("afecto_impuesto");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.Estado)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("activo")
                .HasColumnName("estado");
            entity.Property(e => e.Frecuencia)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("frecuencia");
            entity.Property(e => e.Monto)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("monto");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<TiposIncidencium>(entity =>
        {
            entity.HasKey(e => e.IdTipoIncidencia).HasName("PK__tipos_in__4471446B37DA5A55");

            entity.ToTable("tipos_incidencia", "Incidencias");

            entity.Property(e => e.IdTipoIncidencia).HasColumnName("id_tipo_incidencia");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.Estado)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("activo")
                .HasColumnName("estado");
            entity.Property(e => e.Gravedad)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("gravedad");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.SancionSugerida)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("sancion_sugerida");
        });

        modelBuilder.Entity<TiposSeguro>(entity =>
        {
            entity.HasKey(e => e.IdTipoSeguro).HasName("PK__tipos_se__28C36FDEADAD52D9");

            entity.ToTable("tipos_seguro", "Beneficios");

            entity.Property(e => e.IdTipoSeguro).HasColumnName("id_tipo_seguro");
            entity.Property(e => e.CostoMensual)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("costo_mensual");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.Estado)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("activo")
                .HasColumnName("estado");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.Obligatorio)
                .HasDefaultValue(false)
                .HasColumnName("obligatorio");
            entity.Property(e => e.PorcentajeEmpleado)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("porcentaje_empleado");
            entity.Property(e => e.PorcentajeEmpleador)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("porcentaje_empleador");
            entity.Property(e => e.Proveedor)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("proveedor");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__usuarios__4E3E04AD8CCFF13A");

            entity.ToTable("usuarios", "Seguridad");

            entity.HasIndex(e => e.Username, "UQ__usuarios__F3DBC5724FF42C9A").IsUnique();

            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.Contraseña)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("contraseña");
            entity.Property(e => e.FechaActualizacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_actualizacion");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.IdRol).HasColumnName("id_rol");
            entity.Property(e => e.UltimoAcceso)
                .HasColumnType("datetime")
                .HasColumnName("ultimo_acceso");
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("username");

            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.IdRol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_usuarios_roles");
        });

        modelBuilder.Entity<Vacacione>(entity =>
        {
            entity.HasKey(e => e.IdVacacion).HasName("PK__vacacion__726C3EFED0791798");

            entity.ToTable("vacaciones", "Vacaciones");

            entity.HasIndex(e => new { e.IdEmpleado, e.AnioPeriodo }, "UK_vacaciones_empleado_anio").IsUnique();

            entity.Property(e => e.IdVacacion).HasColumnName("id_vacacion");
            entity.Property(e => e.AnioPeriodo).HasColumnName("anio_periodo");
            entity.Property(e => e.DiasDisponibles)
                .HasDefaultValue(30)
                .HasColumnName("dias_disponibles");
            entity.Property(e => e.DiasGenerados)
                .HasDefaultValue(30)
                .HasColumnName("dias_generados");
            entity.Property(e => e.DiasTomados)
                .HasDefaultValue(0)
                .HasColumnName("dias_tomados");
            entity.Property(e => e.DiasVendidos)
                .HasDefaultValue(0)
                .HasColumnName("dias_vendidos");
            entity.Property(e => e.FechaVencimiento).HasColumnName("fecha_vencimiento");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.Vacaciones)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_vacaciones_empleados");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
