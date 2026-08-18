/* ============================================================
   BASE DE DATOS: vpTalent
   MOTOR: Microsoft SQL Server
   ============================================================ */

USE master;
GO

IF DB_ID('vpTalent') IS NOT NULL
BEGIN
    ALTER DATABASE vpTalent
    SET SINGLE_USER
    WITH ROLLBACK IMMEDIATE;

    DROP DATABASE vpTalent;
END;
GO

/* ============================================================
   CREAR BASE DE DATOS
   ============================================================ */

CREATE DATABASE vpTalent;
GO

USE vpTalent;
GO


/* ============================================================
   1. TABLA: CLIENTE
   ============================================================ */

CREATE TABLE Cliente
(
    idCliente       INT IDENTITY(1,1) NOT NULL,
    codigo          NVARCHAR(20) NOT NULL,
    razonSocial     NVARCHAR(150) NOT NULL,
    ruc             VARCHAR(11) NOT NULL,
    contacto        NVARCHAR(100) NOT NULL,
    cargoContacto   NVARCHAR(80) NOT NULL,
    email           NVARCHAR(150) NOT NULL,
    telefono        VARCHAR(20) NOT NULL,
    estado          VARCHAR(20) NOT NULL,
    fechaRegistro   DATE NOT NULL
        CONSTRAINT DF_Cliente_fechaRegistro
        DEFAULT (CONVERT(DATE, GETDATE())),

    CONSTRAINT PK_Cliente
        PRIMARY KEY (idCliente),

    CONSTRAINT UQ_Cliente_codigo
        UNIQUE (codigo),

    CONSTRAINT UQ_Cliente_ruc
        UNIQUE (ruc),

    CONSTRAINT UQ_Cliente_email
        UNIQUE (email),

    CONSTRAINT CK_Cliente_ruc
        CHECK
        (
            LEN(ruc) = 11
            AND ruc NOT LIKE '%[^0-9]%'
        ),

    CONSTRAINT CK_Cliente_telefono
        CHECK
        (
            LEN(telefono) = 9
            AND telefono NOT LIKE '%[^0-9]%'
        ),

    CONSTRAINT CK_Cliente_email
        CHECK
        (
            email LIKE '%_@_%._%'
        ),

    CONSTRAINT CK_Cliente_estado
        CHECK
        (
            estado IN
            (
                'ACTIVO',
                'INACTIVO'
            )
        )
);
GO


/* ============================================================
   2. TABLA: USUARIO
   ============================================================ */

CREATE TABLE Usuario
(
    idUsuario       INT IDENTITY(1,1) NOT NULL,
    codigo          NVARCHAR(20) NOT NULL,
    nombre          NVARCHAR(100) NOT NULL,
    apellido        NVARCHAR(100) NOT NULL,
    email           NVARCHAR(150) NOT NULL,
    passwordHash    NVARCHAR(255) NOT NULL,
    rol             VARCHAR(20) NOT NULL,
    estado          VARCHAR(20) NOT NULL,
    fechaRegistro   DATE NOT NULL
        CONSTRAINT DF_Usuario_fechaRegistro
        DEFAULT (CONVERT(DATE, GETDATE())),

    CONSTRAINT PK_Usuario
        PRIMARY KEY (idUsuario),

    CONSTRAINT UQ_Usuario_codigo
        UNIQUE (codigo),

    CONSTRAINT UQ_Usuario_email
        UNIQUE (email),

    CONSTRAINT CK_Usuario_rol
        CHECK
        (
            rol IN
            (
                'GERENTE',
                'ANALISTA',
                'RECLUTADOR'
            )
        ),

    CONSTRAINT CK_Usuario_estado
        CHECK
        (
            estado IN
            (
                'ACTIVO',
                'INACTIVO'
            )
        ),

    CONSTRAINT CK_Usuario_email
        CHECK
        (
            email LIKE '%_@_%._%'
        )
);
GO


/* ============================================================
   3. TABLA: POSTULANTE
   ============================================================ */

CREATE TABLE Postulante
(
    idPostulante    INT IDENTITY(1,1) NOT NULL,
    codigo          NVARCHAR(20) NOT NULL,
    dni             VARCHAR(20) NOT NULL,
    nombre          NVARCHAR(100) NOT NULL,
    apellido        NVARCHAR(100) NOT NULL,
    email           NVARCHAR(150) NOT NULL,
    telefono        VARCHAR(20) NOT NULL,
    profesion       NVARCHAR(100) NOT NULL,
    experiencia     NVARCHAR(4000) NOT NULL,
    rutaCv          NVARCHAR(300) NOT NULL,
    estado          VARCHAR(20) NOT NULL,
    fechaRegistro   DATE NOT NULL
        CONSTRAINT DF_Postulante_fechaRegistro
        DEFAULT (CONVERT(DATE, GETDATE())),

    CONSTRAINT PK_Postulante
        PRIMARY KEY (idPostulante),

    CONSTRAINT UQ_Postulante_codigo
        UNIQUE (codigo),

    CONSTRAINT UQ_Postulante_dni
        UNIQUE (dni),

    CONSTRAINT CK_Postulante_telefono
        CHECK
        (
            LEN(telefono) = 9
            AND telefono NOT LIKE '%[^0-9]%'
        ),

    CONSTRAINT CK_Postulante_email
        CHECK
        (
            email LIKE '%_@_%._%'
        ),

    CONSTRAINT CK_Postulante_estado
        CHECK
        (
            estado IN
            (
                'ACTIVO',
                'INACTIVO'
            )
        )
);
GO


/* ============================================================
   4. TABLA: VACANTE
   ============================================================ */

CREATE TABLE Vacante
(
    idVacante          INT IDENTITY(1,1) NOT NULL,
    codigo             NVARCHAR(20) NOT NULL,
    cargo              NVARCHAR(100) NOT NULL,
    descripcion        NVARCHAR(4000) NOT NULL,
    perfil             NVARCHAR(4000) NULL,
    cantidadVacantes   INT NOT NULL,
    cantidadCubiertas  INT NOT NULL
        CONSTRAINT DF_Vacante_cantidadCubiertas
        DEFAULT (0),
    modalidad          VARCHAR(20) NOT NULL,
    ubicacion          NVARCHAR(150) NOT NULL,
    salarioMinimo      DECIMAL(12,2) NOT NULL,
    salarioMaximo      DECIMAL(12,2) NOT NULL,
    estado             VARCHAR(20) NOT NULL,
    fechaSolicitud     DATE NOT NULL
        CONSTRAINT DF_Vacante_fechaSolicitud
        DEFAULT (CONVERT(DATE, GETDATE())),
    fechaLimite        DATE NOT NULL,
    idCliente          INT NOT NULL,

    CONSTRAINT PK_Vacante
        PRIMARY KEY (idVacante),

    CONSTRAINT UQ_Vacante_codigo
        UNIQUE (codigo),

    CONSTRAINT FK_Vacante_Cliente
        FOREIGN KEY (idCliente)
        REFERENCES Cliente(idCliente),

    CONSTRAINT CK_Vacante_cantidadVacantes
        CHECK
        (
            cantidadVacantes > 0
        ),

    CONSTRAINT CK_Vacante_cantidadCubiertas
        CHECK
        (
            cantidadCubiertas >= 0
            AND cantidadCubiertas <= cantidadVacantes
        ),

    CONSTRAINT CK_Vacante_modalidad
        CHECK
        (
            modalidad IN
            (
                'PRESENCIAL',
                'HIBRIDO',
                'REMOTO'
            )
        ),

    CONSTRAINT CK_Vacante_salario
        CHECK
        (
            salarioMinimo > 0
            AND salarioMaximo >= salarioMinimo
        ),

    CONSTRAINT CK_Vacante_estado
        CHECK
        (
            estado IN
            (
                'ABIERTA',
                'EN_PROCESO',
                'CERRADA',
                'CANCELADA'
            )
        ),

    CONSTRAINT CK_Vacante_fechaLimite
        CHECK
        (
            fechaLimite >= fechaSolicitud
        )
);
GO


/* ============================================================
   5. TABLA: PROCESO SELECCION
   ============================================================ */

CREATE TABLE Proceso
(
    idProceso               INT IDENTITY(1,1) NOT NULL,
    codigo                  NVARCHAR(20) NOT NULL,
    idVacante               INT NOT NULL,
    idUsuario               INT NOT NULL,
    fechaInicio             DATE NOT NULL
        CONSTRAINT DF_Proceso_fechaInicio
        DEFAULT (CONVERT(DATE, GETDATE())),
    fechaLimite             DATE NOT NULL,
    fechaCierre             DATE NULL,
    estado                  VARCHAR(30) NOT NULL,
    motivoCierre            NVARCHAR(500) NULL,
    cantidadCandidatosTerna INT NOT NULL,

    CONSTRAINT PK_Proceso
        PRIMARY KEY (idProceso),

    CONSTRAINT UQ_Proceso_codigo
        UNIQUE (codigo),

    CONSTRAINT UQ_Proceso_idVacante
        UNIQUE (idVacante),

    CONSTRAINT FK_Proceso_Vacante
        FOREIGN KEY (idVacante)
        REFERENCES Vacante(idVacante),

    CONSTRAINT FK_Proceso_Usuario
        FOREIGN KEY (idUsuario)
        REFERENCES Usuario(idUsuario),

    CONSTRAINT CK_Proceso_estado
        CHECK
        (
            estado IN
            (
                'ABIERTO',
                'EN_SELECCION',
                'EN_ENTREVISTA',
                'TERNA',
                'EN_EVALUACION_CLIENTE',
                'CERRADO',
                'CANCELADO'
            )
        ),

    CONSTRAINT CK_Proceso_cantidadTerna
        CHECK
        (
            cantidadCandidatosTerna > 0
        ),

    CONSTRAINT CK_Proceso_fechaLimite
        CHECK
        (
            fechaLimite >= fechaInicio
        ),

    CONSTRAINT CK_Proceso_fechaCierre
        CHECK
        (
            fechaCierre IS NULL
            OR fechaCierre >= fechaInicio
        ),

    CONSTRAINT CK_Proceso_motivoCierre
        CHECK
        (
            estado NOT IN
            (
                'CERRADO',
                'CANCELADO'
            )
            OR motivoCierre IS NOT NULL
        )
);
GO

/* ============================================================
   6. TABLA: PARTICIPACION PROCESO
   ============================================================ */

CREATE TABLE ParticipacionProceso
(
        idParticipacion    INT IDENTITY(1,1) NOT NULL,
    idProceso          INT NOT NULL,
    idPostulante       INT NOT NULL,
    estado             VARCHAR(30) NOT NULL,
    observacion        NVARCHAR(1000) NULL,

    fechaRegistro      DATE NOT NULL
        CONSTRAINT DF_ParticipacionProceso_fechaRegistro
        DEFAULT (CONVERT(DATE, GETDATE())),

    fechaActualizacion DATETIME2(0) NOT NULL
        CONSTRAINT DF_ParticipacionProceso_fechaActualizacion
        DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_ParticipacionProceso
        PRIMARY KEY (idParticipacion),

    CONSTRAINT FK_ParticipacionProceso_Proceso
        FOREIGN KEY (idProceso)
        REFERENCES Proceso(idProceso),

    CONSTRAINT FK_ParticipacionProceso_Postulante
        FOREIGN KEY (idPostulante)
        REFERENCES Postulante(idPostulante),

    CONSTRAINT UQ_ParticipacionProceso_Proceso_Postulante
        UNIQUE (idProceso, idPostulante),

    CONSTRAINT CK_ParticipacionProceso_estado
        CHECK
        (
            estado IN
            (
                'POSTULADO',
                'ENTREVISTA_PROGRAMADA',
                'ENTREVISTADO',
                'EN_TERNA',
                'NO_INTERESADO',
                'DESCARTADO',
                'NO_APTO',
                'NO_SELECCIONADO',
                'CONTRATADO'
            )
        )
);
GO
/* ============================================================
   7. TABLA: ENTREVISTA
   ============================================================ */

CREATE TABLE Entrevista
(
    idEntrevista        INT IDENTITY(1,1) NOT NULL,
    idParticipacion     INT NOT NULL,
    idUsuarioRealiza    INT NULL,
    fechaEntrevista     DATE NOT NULL,
    horaEntrevista      TIME NOT NULL,
    modalidad           VARCHAR(20) NOT NULL,
    estado              VARCHAR(20) NOT NULL,
    resultado           VARCHAR(20) NOT NULL,

    -- Observación registrada al PROGRAMAR la entrevista
    observacion         NVARCHAR(1000) NULL,

    -- Comentarios registrados al REALIZAR la entrevista
    comentarioResultado NVARCHAR(2000) NULL,

    CONSTRAINT PK_Entrevista
        PRIMARY KEY (idEntrevista),

    CONSTRAINT FK_Entrevista_Participacion
        FOREIGN KEY (idParticipacion)
        REFERENCES ParticipacionProceso(idParticipacion),

    CONSTRAINT FK_Entrevista_UsuarioRealiza
        FOREIGN KEY (idUsuarioRealiza)
        REFERENCES Usuario(idUsuario),

    CONSTRAINT CK_Entrevista_modalidad
        CHECK
        (
            modalidad IN
            (
                'VIRTUAL',
                'PRESENCIAL'
            )
        ),

    CONSTRAINT CK_Entrevista_estado
        CHECK
        (
            estado IN
            (
                'PROGRAMADA',
                'REALIZADA',
                'CANCELADA'
            )
        ),

    CONSTRAINT CK_Entrevista_resultado
        CHECK
        (
            resultado = 'PENDIENTE'
        ),

    CONSTRAINT CK_Entrevista_resultadoEstado
        CHECK
        (
            (
                estado = 'REALIZADA'
                AND resultado = 'PENDIENTE'
                AND comentarioResultado IS NOT NULL
                AND LTRIM(RTRIM(comentarioResultado)) <> ''
            )
            OR
            (
                estado = 'PROGRAMADA'
                AND resultado = 'PENDIENTE'
            )
            OR
            (
                estado = 'CANCELADA'
                AND resultado = 'PENDIENTE'
            )
        )
);
GO
/* ============================================================
   ÍNDICES
   ============================================================ */

CREATE INDEX IX_Vacante_idCliente
    ON Vacante(idCliente);
GO

CREATE INDEX IX_Proceso_idUsuario
    ON Proceso(idUsuario);
GO

CREATE INDEX IX_ParticipacionProceso_idProceso
    ON ParticipacionProceso(idProceso);
GO

CREATE INDEX IX_ParticipacionProceso_idPostulante
    ON ParticipacionProceso(idPostulante);
GO

CREATE INDEX IX_Entrevista_idParticipacion
    ON Entrevista(idParticipacion);
GO


/* ============================================================
   PROCEDIMIENTOS - CLIENTE
   ============================================================ */


/* ------------------------------------------------------------
   Registrar Cliente
   ------------------------------------------------------------ */

CREATE PROCEDURE RegistrarCliente
    @codigo        NVARCHAR(20),
    @razonSocial   NVARCHAR(150),
    @ruc           VARCHAR(11),
    @contacto      NVARCHAR(100),
    @cargoContacto NVARCHAR(80),
    @email         NVARCHAR(150),
    @telefono      VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Cliente
    (
        codigo,
        razonSocial,
        ruc,
        contacto,
        cargoContacto,
        email,
        telefono,
        estado
    )
    VALUES
    (
        @codigo,
        @razonSocial,
        @ruc,
        @contacto,
        @cargoContacto,
        @email,
        @telefono,
        'ACTIVO'
    );
END;
GO


/* ------------------------------------------------------------
   Actualizar Cliente
   ------------------------------------------------------------ */

CREATE PROCEDURE ActualizarCliente
    @idCliente      INT,
    @razonSocial    NVARCHAR(150),
    @ruc            VARCHAR(11),
    @contacto       NVARCHAR(100),
    @cargoContacto  NVARCHAR(80),
    @email          NVARCHAR(150),
    @telefono       VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Cliente
    SET
        razonSocial = @razonSocial,
        ruc = @ruc,
        contacto = @contacto,
        cargoContacto = @cargoContacto,
        email = @email,
        telefono = @telefono
    WHERE idCliente = @idCliente;
END;
GO


/* ------------------------------------------------------------
   Buscar Cliente
   ------------------------------------------------------------ */

CREATE PROCEDURE BuscarCliente
    @codigo      NVARCHAR(20) = NULL,
    @razonSocial NVARCHAR(150) = NULL,
    @ruc         VARCHAR(11) = NULL,
    @estado      VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        idCliente,
        codigo,
        razonSocial,
        ruc,
        contacto,
        cargoContacto,
        email,
        telefono,
        estado,
        fechaRegistro
    FROM Cliente
    WHERE
        (@codigo IS NULL
            OR codigo LIKE '%' + @codigo + '%')
        AND
        (@razonSocial IS NULL
            OR razonSocial LIKE '%' + @razonSocial + '%')
        AND
        (@ruc IS NULL
            OR ruc LIKE '%' + @ruc + '%')
        AND
        (@estado IS NULL
            OR estado = @estado)
    ORDER BY
        razonSocial;
END;
GO


/* ------------------------------------------------------------
   Activar Cliente
   ------------------------------------------------------------ */

CREATE PROCEDURE ActivarCliente
    @idCliente INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Cliente
    SET
        estado = 'ACTIVO'
    WHERE idCliente = @idCliente;
END;
GO


/* ------------------------------------------------------------
   Desactivar Cliente
   ------------------------------------------------------------ */

CREATE PROCEDURE DesactivarCliente
    @idCliente INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Cliente
    SET
        estado = 'INACTIVO'
    WHERE idCliente = @idCliente;
END;
GO


/* ============================================================
   PROCEDIMIENTOS - USUARIO
   ============================================================ */


/* ------------------------------------------------------------
   Registrar Usuario
   ------------------------------------------------------------ */

CREATE PROCEDURE RegistrarUsuario
    @codigo       NVARCHAR(20),
    @nombre       NVARCHAR(100),
    @apellido     NVARCHAR(100),
    @email        NVARCHAR(150),
    @passwordHash NVARCHAR(255),
    @rol          VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Usuario
    (
        codigo,
        nombre,
        apellido,
        email,
        passwordHash,
        rol,
        estado
    )
    VALUES
    (
        @codigo,
        @nombre,
        @apellido,
        @email,
        @passwordHash,
        @rol,
        'ACTIVO'
    );
END;
GO


/* ------------------------------------------------------------
   Actualizar Usuario
   ------------------------------------------------------------ */

CREATE PROCEDURE ActualizarUsuario
    @idUsuario    INT,
    @nombre       NVARCHAR(100),
    @apellido     NVARCHAR(100),
    @email        NVARCHAR(150),
    @passwordHash NVARCHAR(255),
    @rol          VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Usuario
    SET
        nombre = @nombre,
        apellido = @apellido,
        email = @email,
        passwordHash = @passwordHash,
        rol = @rol
    WHERE idUsuario = @idUsuario;
END;
GO


/* ------------------------------------------------------------
   Buscar Usuario
   ------------------------------------------------------------ */

CREATE PROCEDURE BuscarUsuario
    @codigo   NVARCHAR(20) = NULL,
    @nombre   NVARCHAR(100) = NULL,
    @apellido NVARCHAR(100) = NULL,
    @rol      VARCHAR(20) = NULL,
    @estado   VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        idUsuario,
        codigo,
        nombre,
        apellido,
        email,
        passwordHash,
        rol,
        estado,
        fechaRegistro
    FROM Usuario
    WHERE
        (@codigo IS NULL
            OR codigo LIKE '%' + @codigo + '%')
        AND
        (@nombre IS NULL
            OR nombre LIKE '%' + @nombre + '%')
        AND
        (@apellido IS NULL
            OR apellido LIKE '%' + @apellido + '%')
        AND
        (@rol IS NULL
            OR rol = @rol)
        AND
        (@estado IS NULL
            OR estado = @estado)
    ORDER BY
        apellido,
        nombre;
END;
GO


/* ------------------------------------------------------------
   Activar Usuario
   ------------------------------------------------------------ */

CREATE PROCEDURE ActivarUsuario
    @idUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Usuario
    SET
        estado = 'ACTIVO'
    WHERE idUsuario = @idUsuario;
END;
GO


/* ------------------------------------------------------------
   Desactivar Usuario
   ------------------------------------------------------------ */

CREATE PROCEDURE DesactivarUsuario
    @idUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Usuario
    SET
        estado = 'INACTIVO'
    WHERE idUsuario = @idUsuario;
END;
GO


/* ============================================================
   PROCEDIMIENTOS - POSTULANTE
   ============================================================ */


/* ------------------------------------------------------------
   Registrar Postulante
   ------------------------------------------------------------ */

CREATE PROCEDURE RegistrarPostulante
    @codigo       NVARCHAR(20),
    @dni          VARCHAR(20),
    @nombre       NVARCHAR(100),
    @apellido     NVARCHAR(100),
    @email        NVARCHAR(150),
    @telefono     VARCHAR(20),
    @profesion    NVARCHAR(100),
    @experiencia  NVARCHAR(4000),
    @rutaCv       NVARCHAR(300)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Postulante
    (
        codigo,
        dni,
        nombre,
        apellido,
        email,
        telefono,
        profesion,
        experiencia,
        rutaCv,
        estado
    )
    VALUES
    (
        @codigo,
        @dni,
        @nombre,
        @apellido,
        @email,
        @telefono,
        @profesion,
        @experiencia,
        @rutaCv,
        'ACTIVO'
    );
END;
GO


/* ------------------------------------------------------------
   Actualizar Postulante
   ------------------------------------------------------------ */

CREATE PROCEDURE ActualizarPostulante
    @idPostulante INT,
    @dni          VARCHAR(20),
    @nombre       NVARCHAR(100),
    @apellido     NVARCHAR(100),
    @email        NVARCHAR(150),
    @telefono     VARCHAR(20),
    @profesion    NVARCHAR(100),
    @experiencia  NVARCHAR(4000),
    @rutaCv       NVARCHAR(300)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Postulante
    SET
        dni = @dni,
        nombre = @nombre,
        apellido = @apellido,
        email = @email,
        telefono = @telefono,
        profesion = @profesion,
        experiencia = @experiencia,
        rutaCv = @rutaCv
    WHERE idPostulante = @idPostulante;
END;
GO


/* ------------------------------------------------------------
   Buscar Postulante
   ------------------------------------------------------------ */

CREATE PROCEDURE BuscarPostulante
    @codigo      NVARCHAR(20) = NULL,
    @dni         VARCHAR(20) = NULL,
    @nombre      NVARCHAR(100) = NULL,
    @apellido    NVARCHAR(100) = NULL,
    @profesion   NVARCHAR(100) = NULL,
    @estado      VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        idPostulante,
        codigo,
        dni,
        nombre,
        apellido,
        email,
        telefono,
        profesion,
        experiencia,
        rutaCv,
        estado,
        fechaRegistro
    FROM Postulante
    WHERE
        (@codigo IS NULL
            OR codigo LIKE '%' + @codigo + '%')
        AND
        (@dni IS NULL
            OR dni LIKE '%' + @dni + '%')
        AND
        (@nombre IS NULL
            OR nombre LIKE '%' + @nombre + '%')
        AND
        (@apellido IS NULL
            OR apellido LIKE '%' + @apellido + '%')
        AND
        (@profesion IS NULL
            OR profesion LIKE '%' + @profesion + '%')
        AND
        (@estado IS NULL
            OR estado = @estado)
    ORDER BY
        apellido,
        nombre;
END;
GO


/* ------------------------------------------------------------
   Activar Postulante
   ------------------------------------------------------------ */

CREATE PROCEDURE ActivarPostulante
    @idPostulante INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Postulante
    SET
        estado = 'ACTIVO'
    WHERE idPostulante = @idPostulante;
END;
GO


/* ------------------------------------------------------------
   Desactivar Postulante
   ------------------------------------------------------------ */

CREATE PROCEDURE DesactivarPostulante
    @idPostulante INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Postulante
    SET
        estado = 'INACTIVO'
    WHERE idPostulante = @idPostulante;
END;
GO


/* ============================================================
   PROCEDIMIENTOS - VACANTE
   ============================================================ */


/* ------------------------------------------------------------
   Registrar Vacante
   ------------------------------------------------------------ */

CREATE PROCEDURE RegistrarVacante
    @codigo             NVARCHAR(20),
    @cargo              NVARCHAR(100),
    @descripcion        NVARCHAR(4000),
    @perfil             NVARCHAR(4000) = NULL,
    @cantidadVacantes   INT,
    @modalidad          VARCHAR(20),
    @ubicacion          NVARCHAR(150),
    @salarioMinimo      DECIMAL(12,2),
    @salarioMaximo      DECIMAL(12,2),
    @fechaLimite        DATE,
    @idCliente          INT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Vacante
    (
        codigo,
        cargo,
        descripcion,
        perfil,
        cantidadVacantes,
        cantidadCubiertas,
        modalidad,
        ubicacion,
        salarioMinimo,
        salarioMaximo,
        estado,
        fechaLimite,
        idCliente
    )
    VALUES
    (
        @codigo,
        @cargo,
        @descripcion,
        @perfil,
        @cantidadVacantes,
        0,
        @modalidad,
        @ubicacion,
        @salarioMinimo,
        @salarioMaximo,
        'ABIERTA',
        @fechaLimite,
        @idCliente
    );
END;
GO


/* ------------------------------------------------------------
   Actualizar Vacante
   ------------------------------------------------------------ */

CREATE PROCEDURE ActualizarVacante
    @idVacante          INT,
    @cargo              NVARCHAR(100),
    @descripcion        NVARCHAR(4000),
    @perfil             NVARCHAR(4000) = NULL,
    @cantidadVacantes   INT,
    @modalidad          VARCHAR(20),
    @ubicacion          NVARCHAR(150),
    @salarioMinimo      DECIMAL(12,2),
    @salarioMaximo      DECIMAL(12,2),
    @fechaLimite        DATE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Vacante
    SET
        cargo = @cargo,
        descripcion = @descripcion,
        perfil = @perfil,
        cantidadVacantes = @cantidadVacantes,
        modalidad = @modalidad,
        ubicacion = @ubicacion,
        salarioMinimo = @salarioMinimo,
        salarioMaximo = @salarioMaximo,
        fechaLimite = @fechaLimite
    WHERE idVacante = @idVacante;
END;
GO


/* ------------------------------------------------------------
   Buscar Vacante
   ------------------------------------------------------------ */

CREATE PROCEDURE BuscarVacante
    @codigo         NVARCHAR(20) = NULL,
    @idCliente      INT = NULL,
    @cargo          NVARCHAR(100) = NULL,
    @estado         VARCHAR(20) = NULL,
    @modalidad      VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        v.idVacante,
        v.codigo,
        v.cargo,
        v.descripcion,
        v.perfil,
        v.cantidadVacantes,
        v.cantidadCubiertas,
        v.modalidad,
        v.ubicacion,
        v.salarioMinimo,
        v.salarioMaximo,
        v.estado,
        v.fechaSolicitud,
        v.fechaLimite,
        v.idCliente,
        c.razonSocial
    FROM Vacante AS v
    INNER JOIN Cliente AS c
        ON c.idCliente = v.idCliente
    WHERE
        (@codigo IS NULL
            OR v.codigo LIKE '%' + @codigo + '%')
        AND
        (@idCliente IS NULL
            OR v.idCliente = @idCliente)
        AND
        (@cargo IS NULL
            OR v.cargo LIKE '%' + @cargo + '%')
        AND
        (@estado IS NULL
            OR v.estado = @estado)
        AND
        (@modalidad IS NULL
            OR v.modalidad = @modalidad)
    ORDER BY
        v.fechaSolicitud DESC;
END;
GO


/* ------------------------------------------------------------
   Cancelar Vacante
   ------------------------------------------------------------ */

CREATE PROCEDURE CancelarVacante
    @idVacante INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Vacante
    SET
        estado = 'CANCELADA'
    WHERE idVacante = @idVacante;
END;
GO


/* ============================================================
   PROCEDIMIENTOS - PROCESO SELECCION
   ============================================================ */

CREATE PROCEDURE RegistrarProceso
    @codigo                  NVARCHAR(20),
    @idVacante               INT,
    @idUsuario               INT,
    @fechaLimite             DATE,
    @cantidadCandidatosTerna INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS
    (
        SELECT 1
        FROM Vacante
        WHERE idVacante = @idVacante
    )
    BEGIN
        THROW 50001, 'La vacante no existe.', 1;
    END;

    IF EXISTS
    (
        SELECT 1
        FROM Proceso
        WHERE idVacante = @idVacante
    )
    BEGIN
        THROW 50002, 'La vacante ya tiene un proceso de seleccion.', 1;
    END;

    IF EXISTS
    (
        SELECT 1
        FROM Vacante
        WHERE idVacante = @idVacante
          AND estado = 'CANCELADA'
    )
    BEGIN
        THROW 50003, 'No se puede iniciar un proceso para una vacante cancelada.', 1;
    END;

    IF NOT EXISTS
    (
        SELECT 1
        FROM Usuario
        WHERE idUsuario = @idUsuario
          AND estado = 'ACTIVO'
    )
    BEGIN
        THROW 50004, 'El usuario responsable no existe o esta inactivo.', 1;
    END;

    IF @fechaLimite <
    (
        SELECT fechaSolicitud
        FROM Vacante
        WHERE idVacante = @idVacante
    )
    BEGIN
        THROW 50005, 'La fecha limite del proceso no puede ser anterior a la fecha de solicitud de la vacante.', 1;
    END;

    IF @cantidadCandidatosTerna <= 0
    BEGIN
        THROW 50006, 'La cantidad de candidatos para la terna debe ser mayor que cero.', 1;
    END;

    INSERT INTO Proceso
    (
        codigo,
        idVacante,
        idUsuario,
        fechaInicio,
        fechaLimite,
        estado,
        cantidadCandidatosTerna
    )
    VALUES
    (
        @codigo,
        @idVacante,
        @idUsuario,
        CONVERT(DATE, GETDATE()),
        @fechaLimite,
        'ABIERTO',
        @cantidadCandidatosTerna
    );

    UPDATE Vacante
    SET
        estado = 'EN_PROCESO'
    WHERE idVacante = @idVacante;
END;
GO


/* ------------------------------------------------------------
   Actualizar Proceso
   ------------------------------------------------------------ */

CREATE PROCEDURE ActualizarProceso
    @idProceso               INT,
    @idUsuario               INT,
    @fechaLimite             DATE,
    @cantidadCandidatosTerna INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS
    (
        SELECT 1
        FROM Proceso
        WHERE idProceso = @idProceso
    )
    BEGIN
        THROW 50007, 'El proceso de seleccion no existe.', 1;
    END;

    IF NOT EXISTS
    (
        SELECT 1
        FROM Usuario
        WHERE idUsuario = @idUsuario
          AND estado = 'ACTIVO'
    )
    BEGIN
        THROW 50008, 'El usuario responsable no existe o esta inactivo.', 1;
    END;

    IF @fechaLimite <
    (
        SELECT fechaInicio
        FROM Proceso
        WHERE idProceso = @idProceso
    )
    BEGIN
        THROW 50009, 'La fecha limite no puede ser anterior a la fecha de inicio.', 1;
    END;

    IF @cantidadCandidatosTerna <= 0
    BEGIN
        THROW 50010, 'La cantidad de candidatos para la terna debe ser mayor que cero.', 1;
    END;

    UPDATE Proceso
    SET
        idUsuario = @idUsuario,
        fechaLimite = @fechaLimite,
        cantidadCandidatosTerna = @cantidadCandidatosTerna
    WHERE idProceso = @idProceso;
END;
GO

/* ============================================================
   ACTUALIZAR ESTADO DEL PROCESO
   ============================================================ */

CREATE OR ALTER PROCEDURE ActualizarEstadoProceso
    @idProceso INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE
        @idVacante INT,
        @cantidadVacantes INT,
        @cantidadTerna INT,
        @cantidadEntrevistasRealizadas INT,
        @cantidadCandidatos INT,
        @cantidadContratados INT,
        @cantidadCandidatosTerna INT,
        @estadoActual VARCHAR(30);

    /* ========================================================
       OBTENER DATOS DEL PROCESO
       ======================================================== */

    SELECT
        @idVacante = p.idVacante,
        @cantidadCandidatosTerna = p.cantidadCandidatosTerna,
        @estadoActual = p.estado
    FROM Proceso AS p
    WHERE p.idProceso = @idProceso;

    IF @idVacante IS NULL
    BEGIN
        THROW 50050,
            'El proceso de seleccion no existe.',
            1;
    END;

    /* ========================================================
       SI EL PROCESO FUE CANCELADO, NO SE RECALCULA
       ======================================================== */

    IF @estadoActual = 'CANCELADO'
    BEGIN
        RETURN;
    END;

    /* ========================================================
       DATOS DE LA VACANTE
       ======================================================== */

    SELECT
        @cantidadVacantes = v.cantidadVacantes
    FROM Vacante AS v
    WHERE v.idVacante = @idVacante;

    /* ========================================================
       CANTIDAD DE CANDIDATOS
       ======================================================== */

    SELECT
        @cantidadCandidatos =
            COUNT(*)
    FROM ParticipacionProceso
    WHERE idProceso = @idProceso;

    /* ========================================================
       CANTIDAD DE CANDIDATOS EN TERNA
       ======================================================== */

    SELECT
        @cantidadTerna =
            COUNT(*)
    FROM ParticipacionProceso
    WHERE idProceso = @idProceso
      AND estado = 'EN_TERNA';

    /* ========================================================
       CANTIDAD DE ENTREVISTAS REALIZADAS
       ======================================================== */

    SELECT
        @cantidadEntrevistasRealizadas =
            COUNT(*)
    FROM Entrevista AS e
    INNER JOIN ParticipacionProceso AS pp
        ON pp.idParticipacion = e.idParticipacion
    WHERE pp.idProceso = @idProceso
      AND e.estado = 'REALIZADA';

    /* ========================================================
       CANTIDAD DE CONTRATADOS
       ======================================================== */

    SELECT
        @cantidadContratados =
            COUNT(*)
    FROM ParticipacionProceso
    WHERE idProceso = @idProceso
      AND estado = 'CONTRATADO';

    /* ========================================================
       SINCRONIZAR CANTIDAD CUBIERTAS
       ======================================================== */

    UPDATE Vacante
    SET
        cantidadCubiertas = @cantidadContratados
    WHERE idVacante = @idVacante;

    /* ========================================================
       DETERMINAR ESTADO DEL PROCESO
       ======================================================== */

    /* --------------------------------------------------------
       1. TODAS LAS VACANTES CUBIERTAS
       -------------------------------------------------------- */

    IF @cantidadContratados >= @cantidadVacantes
    BEGIN

        UPDATE Proceso
        SET
            estado = 'CERRADO',
            fechaCierre =
                ISNULL(
                    fechaCierre,
                    CONVERT(DATE, GETDATE())
                ),
            motivoCierre =
                ISNULL(
                    motivoCierre,
                    'Proceso cerrado automáticamente al cubrir todas las vacantes.'
                )
        WHERE idProceso = @idProceso;

        UPDATE Vacante
        SET
            estado = 'CERRADA'
        WHERE idVacante = @idVacante;

        RETURN;
    END;

    /* --------------------------------------------------------
       2. TERNA COMPLETA
       -------------------------------------------------------- */

    IF @cantidadTerna >= @cantidadCandidatosTerna
    BEGIN

        UPDATE Proceso
        SET
            estado = 'EN_EVALUACION_CLIENTE',
            fechaCierre = NULL,
            motivoCierre = NULL
        WHERE idProceso = @idProceso;

        RETURN;
    END;

    /* --------------------------------------------------------
       3. HAY AL MENOS UN CANDIDATO EN TERNA
       -------------------------------------------------------- */

    IF @cantidadTerna > 0
    BEGIN

        UPDATE Proceso
        SET
            estado = 'TERNA',
            fechaCierre = NULL,
            motivoCierre = NULL
        WHERE idProceso = @idProceso;

        RETURN;
    END;

    /* --------------------------------------------------------
       4. HAY AL MENOS UNA ENTREVISTA REALIZADA
       -------------------------------------------------------- */

    IF @cantidadEntrevistasRealizadas > 0
    BEGIN

        UPDATE Proceso
        SET
            estado = 'EN_ENTREVISTA',
            fechaCierre = NULL,
            motivoCierre = NULL
        WHERE idProceso = @idProceso;

        RETURN;
    END;

    /* --------------------------------------------------------
       5. HAY AL MENOS UN CANDIDATO
       -------------------------------------------------------- */

    IF @cantidadCandidatos > 0
    BEGIN

        UPDATE Proceso
        SET
            estado = 'EN_SELECCION',
            fechaCierre = NULL,
            motivoCierre = NULL
        WHERE idProceso = @idProceso;

        RETURN;
    END;

    /* --------------------------------------------------------
       6. PROCESO RECIÉN CREADO
       -------------------------------------------------------- */

    UPDATE Proceso
    SET
        estado = 'ABIERTO',
        fechaCierre = NULL,
        motivoCierre = NULL
    WHERE idProceso = @idProceso;

END;
GO

/* ------------------------------------------------------------
   Buscar Proceso
   ------------------------------------------------------------ */

CREATE PROCEDURE BuscarProceso
    @codigo             NVARCHAR(20) = NULL,
    @idVacante          INT = NULL,
    @idUsuario          INT = NULL,
    @estado             VARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.idProceso,
        p.codigo,
        p.idVacante,
        v.codigo AS codigoVacante,
        v.cargo,
        p.idUsuario,
        u.nombre + ' ' + u.apellido AS responsable,
        c.idCliente,
        c.razonSocial,
        p.fechaInicio,
        p.fechaLimite,
        p.fechaCierre,
        p.estado,
        p.motivoCierre,
        p.cantidadCandidatosTerna
    FROM Proceso AS p
    INNER JOIN Vacante AS v
        ON v.idVacante = p.idVacante
    INNER JOIN Cliente AS c
        ON c.idCliente = v.idCliente
    INNER JOIN Usuario AS u
        ON u.idUsuario = p.idUsuario
    WHERE
        (@codigo IS NULL
            OR p.codigo LIKE '%' + @codigo + '%')
        AND
        (@idVacante IS NULL
            OR p.idVacante = @idVacante)
        AND
        (@idUsuario IS NULL
            OR p.idUsuario = @idUsuario)
        AND
        (@estado IS NULL
            OR p.estado = @estado)
    ORDER BY
        p.fechaInicio DESC;
END;
GO


/* ------------------------------------------------------------
   Cerrar Proceso
   ------------------------------------------------------------ */

CREATE PROCEDURE CerrarProceso
    @idProceso     INT,
    @motivoCierre NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS
    (
        SELECT 1
        FROM Proceso
        WHERE idProceso = @idProceso
    )
    BEGIN
        THROW 50011, 'El proceso de seleccion no existe.', 1;
    END;

    IF EXISTS
    (
        SELECT 1
        FROM Proceso
        WHERE idProceso = @idProceso
          AND estado IN
          (
              'CERRADO',
              'CANCELADO'
          )
    )
    BEGIN
        THROW 50012, 'El proceso ya se encuentra finalizado.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@motivoCierre)), '') IS NULL
    BEGIN
        THROW 50013, 'Debe indicar el motivo de cierre.', 1;
    END;

    UPDATE Proceso
    SET
        estado = 'CERRADO',
        fechaCierre = CONVERT(DATE, GETDATE()),
        motivoCierre = @motivoCierre
    WHERE idProceso = @idProceso;

    UPDATE Vacante
    SET
        estado = 'CERRADA'
    WHERE idVacante =
    (
        SELECT idVacante
        FROM Proceso
        WHERE idProceso = @idProceso
    );
END;
GO


/* ------------------------------------------------------------
   Cancelar Proceso
   ------------------------------------------------------------ */

CREATE PROCEDURE CancelarProceso
    @idProceso     INT,
    @motivoCierre NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS
    (
        SELECT 1
        FROM Proceso
        WHERE idProceso = @idProceso
    )
    BEGIN
        THROW 50014, 'El proceso de seleccion no existe.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@motivoCierre)), '') IS NULL
    BEGIN
        THROW 50015, 'Debe indicar el motivo de cancelacion.', 1;
    END;

    UPDATE Proceso
    SET
        estado = 'CANCELADO',
        fechaCierre = CONVERT(DATE, GETDATE()),
        motivoCierre = @motivoCierre
    WHERE idProceso = @idProceso;

    UPDATE Vacante
    SET
        estado = 'CANCELADA'
    WHERE idVacante =
    (
        SELECT idVacante
        FROM Proceso
        WHERE idProceso = @idProceso
    );
END;
GO


/* ============================================================
   PROCEDIMIENTOS - PARTICIPACION PROCESO
   ============================================================ */


/* ------------------------------------------------------------
   Registrar ParticipacionProceso
   ------------------------------------------------------------ */

CREATE PROCEDURE RegistrarParticipacionProceso
    @idProceso      INT,
    @idPostulante   INT,
    @observacion    NVARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS
    (
        SELECT 1
        FROM Proceso
        WHERE idProceso = @idProceso
          AND estado NOT IN
          (
              'CERRADO',
              'CANCELADO'
          )
    )
    BEGIN
        THROW 50016, 'El proceso no existe o ya se encuentra finalizado.', 1;
    END;

    IF NOT EXISTS
    (
        SELECT 1
        FROM Postulante
        WHERE idPostulante = @idPostulante
          AND estado = 'ACTIVO'
    )
    BEGIN
        THROW 50017, 'El postulante no existe o esta inactivo.', 1;
    END;

    IF EXISTS
    (
        SELECT 1
        FROM ParticipacionProceso
        WHERE idProceso = @idProceso
          AND idPostulante = @idPostulante
    )
    BEGIN
        THROW 50018, 'El postulante ya participa en este proceso.', 1;
    END;

    INSERT INTO ParticipacionProceso
    (
        idProceso,
        idPostulante,
        estado,
        observacion
    )
    VALUES
    (
        @idProceso,
        @idPostulante,
        'POSTULADO',
        @observacion
    );

    EXEC ActualizarEstadoProceso
        @idProceso;
END;
GO


/* ------------------------------------------------------------
   Actualizar ParticipacionProceso
   ------------------------------------------------------------ */

CREATE PROCEDURE ActualizarParticipacionProceso
    @idParticipacion INT,
    @estado          VARCHAR(30),
    @observacion     NVARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS
    (
        SELECT 1
        FROM ParticipacionProceso
        WHERE idParticipacion = @idParticipacion
    )
    BEGIN
        THROW 50019, 'La participacion no existe.', 1;
    END;

    UPDATE ParticipacionProceso
    SET
        estado = @estado,
        observacion = @observacion,
        fechaActualizacion =
            CASE
                WHEN estado <> @estado
                    THEN SYSDATETIME()
                ELSE fechaActualizacion
            END
    WHERE idParticipacion = @idParticipacion;
END;
GO


/* ------------------------------------------------------------
   Buscar ParticipacionProceso
   ------------------------------------------------------------ */

CREATE PROCEDURE BuscarParticipacionProceso
    @idProceso       INT = NULL,
    @idPostulante    INT = NULL,
    @estado          VARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        pp.idParticipacion,
        pp.idProceso,
        p.codigo AS codigoProceso,
        v.codigo AS codigoVacante,
        v.cargo,
        pp.idPostulante,
        po.codigo AS codigoPostulante,
        po.nombre + ' ' + po.apellido AS postulante,
        po.profesion,
        pp.estado,
        pp.observacion,
        pp.fechaRegistro,
        pp.fechaActualizacion
    FROM ParticipacionProceso AS pp
    INNER JOIN Proceso AS p
        ON p.idProceso = pp.idProceso
    INNER JOIN Vacante AS v
        ON v.idVacante = p.idVacante
    INNER JOIN Postulante AS po
        ON po.idPostulante = pp.idPostulante
    WHERE
        (@idProceso IS NULL
            OR pp.idProceso = @idProceso)
        AND
        (@idPostulante IS NULL
            OR pp.idPostulante = @idPostulante)
        AND
        (@estado IS NULL
            OR pp.estado = @estado)
    ORDER BY
        pp.fechaActualizacion DESC,
        pp.idParticipacion DESC;
END;
GO


/* ------------------------------------------------------------
   Marcar postulante como NO_INTERESADO
   ------------------------------------------------------------ */

CREATE PROCEDURE MarcarNoInteresado
    @idParticipacion INT,
    @observacion     NVARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS
    (
        SELECT 1
        FROM ParticipacionProceso
        WHERE idParticipacion = @idParticipacion
    )
    BEGIN
        THROW 50020, 'La participacion no existe.', 1;
    END;

    IF NOT EXISTS
    (
        SELECT 1
        FROM ParticipacionProceso
        WHERE idParticipacion = @idParticipacion
          AND estado = 'POSTULADO'
    )
    BEGIN
        THROW 50021,
            'El postulante solo puede rechazar el proceso antes de programar una entrevista.',
            1;
    END;

    UPDATE ParticipacionProceso
    SET
        estado = 'NO_INTERESADO',
        observacion = @observacion,
        fechaActualizacion = SYSDATETIME()
    WHERE idParticipacion = @idParticipacion;
END;
GO


/* ------------------------------------------------------------
   Agregar postulante a TERNA
   ------------------------------------------------------------ */

CREATE PROCEDURE AgregarATerna
    @idParticipacion INT,
    @observacion     NVARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS
    (
        SELECT 1
        FROM ParticipacionProceso
        WHERE idParticipacion = @idParticipacion
    )
    BEGIN
        THROW 50022, 'La participacion no existe.', 1;
    END;

    IF NOT EXISTS
    (
        SELECT 1
        FROM ParticipacionProceso
        WHERE idParticipacion = @idParticipacion
          AND estado = 'ENTREVISTADO'
    )
    BEGIN
        THROW 50023,
            'El postulante debe haber sido entrevistado antes de ingresar a la terna.',
            1;
    END;

    UPDATE ParticipacionProceso
    SET
        estado = 'EN_TERNA',
        observacion =
            CASE
                WHEN @observacion IS NULL
                    THEN observacion
                ELSE @observacion
            END,
        fechaActualizacion = SYSDATETIME()
    WHERE idParticipacion = @idParticipacion;

    DECLARE @idProceso INT;

    SELECT
        @idProceso = idProceso
    FROM ParticipacionProceso
    WHERE idParticipacion = @idParticipacion;

    EXEC ActualizarEstadoProceso
        @idProceso;
END;
GO


/* ------------------------------------------------------------
   Descartar candidato después de la entrevista
   ------------------------------------------------------------ */

CREATE PROCEDURE DescartarCandidato
    @idParticipacion INT,
    @observacion     NVARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    /* --------------------------------------------------------
       VERIFICAR PARTICIPACIÓN
       -------------------------------------------------------- */

    IF NOT EXISTS
    (
        SELECT 1
        FROM ParticipacionProceso
        WHERE idParticipacion = @idParticipacion
    )
    BEGIN
        THROW 50030,
            'La participación no existe.',
            1;
    END;


    /* --------------------------------------------------------
       VERIFICAR ESTADO
       -------------------------------------------------------- */

    IF NOT EXISTS
    (
        SELECT 1
        FROM ParticipacionProceso
        WHERE idParticipacion = @idParticipacion
          AND estado = 'ENTREVISTADO'
    )
    BEGIN
        THROW 50031,
            'Solo un candidato entrevistado puede ser descartado.',
            1;
    END;


    /* --------------------------------------------------------
       DESCARTAR CANDIDATO
       -------------------------------------------------------- */

    UPDATE ParticipacionProceso
    SET
        estado = 'DESCARTADO',
        observacion =
            CASE
                WHEN @observacion IS NULL
                    THEN observacion
                ELSE @observacion
            END,
        fechaActualizacion = SYSDATETIME()
    WHERE idParticipacion = @idParticipacion;

END;
GO


/* ------------------------------------------------------------
   Marcar postulante como NO_SELECCIONADO
   ------------------------------------------------------------ */

CREATE PROCEDURE MarcarNoSeleccionado
    @idParticipacion INT,
    @observacion     NVARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS
    (
        SELECT 1
        FROM ParticipacionProceso
        WHERE idParticipacion = @idParticipacion
    )
    BEGIN
        THROW 50024, 'La participacion no existe.', 1;
    END;

    IF NOT EXISTS
    (
        SELECT 1
        FROM ParticipacionProceso
        WHERE idParticipacion = @idParticipacion
          AND estado = 'EN_TERNA'
    )
    BEGIN
        THROW 50025,
            'Solo un candidato que se encuentre en la terna puede ser marcado como no seleccionado.',
            1;
    END;

    UPDATE ParticipacionProceso
    SET
        estado = 'NO_SELECCIONADO',
        observacion = @observacion,
        fechaActualizacion = SYSDATETIME()
    WHERE idParticipacion = @idParticipacion;

    DECLARE @idProceso INT;

    SELECT
        @idProceso = idProceso
    FROM ParticipacionProceso
    WHERE idParticipacion = @idParticipacion;

    EXEC ActualizarEstadoProceso
        @idProceso;
END;
GO


/* ------------------------------------------------------------
   Marcar postulante como CONTRATADO
   ------------------------------------------------------------ */

CREATE OR ALTER PROCEDURE MarcarContratado
    @idParticipacion INT,
    @observacion     NVARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE
        @idProceso INT,
        @idVacante INT,
        @cantidadVacantes INT,
        @cantidadContratados INT;

    /* --------------------------------------------------------
       OBTENER PROCESO Y VACANTE
       -------------------------------------------------------- */

    SELECT
        @idProceso = pp.idProceso
    FROM ParticipacionProceso AS pp
    WHERE pp.idParticipacion = @idParticipacion;

    IF @idProceso IS NULL
    BEGIN
        ROLLBACK TRANSACTION;

        THROW 50026,
            'La participacion no existe.',
            1;
    END;


    SELECT
        @idVacante = p.idVacante,
        @cantidadVacantes = v.cantidadVacantes
    FROM Proceso AS p
    INNER JOIN Vacante AS v
        ON v.idVacante = p.idVacante
    WHERE p.idProceso = @idProceso;


    /* --------------------------------------------------------
       VERIFICAR QUE EL CANDIDATO ESTÉ EN TERNA
       -------------------------------------------------------- */

    IF NOT EXISTS
    (
        SELECT 1
        FROM ParticipacionProceso
        WHERE idParticipacion = @idParticipacion
          AND estado = 'EN_TERNA'
    )
    BEGIN
        ROLLBACK TRANSACTION;

        THROW 50027,
            'Solo un candidato que se encuentre en la terna puede ser marcado como contratado.',
            1;
    END;


    /* --------------------------------------------------------
       CONTAR CONTRATADOS ACTUALES
       -------------------------------------------------------- */

    SELECT
        @cantidadContratados = COUNT(*)
    FROM ParticipacionProceso
    WHERE idProceso = @idProceso
      AND estado = 'CONTRATADO';


    /* --------------------------------------------------------
       NO PERMITIR SUPERAR LA CANTIDAD DE VACANTES
       -------------------------------------------------------- */

    IF @cantidadContratados >= @cantidadVacantes
    BEGIN
        ROLLBACK TRANSACTION;

        THROW 50028,
            'No se puede contratar a este candidato porque ya se cubrio la cantidad total de vacantes.',
            1;
    END;


    /* --------------------------------------------------------
       MARCAR COMO CONTRATADO
       -------------------------------------------------------- */

    UPDATE ParticipacionProceso
    SET
        estado = 'CONTRATADO',
        observacion = @observacion,
        fechaActualizacion = SYSDATETIME()
    WHERE idParticipacion = @idParticipacion;


    /* --------------------------------------------------------
       ACTUALIZAR CANTIDAD DE VACANTES CUBIERTAS
       -------------------------------------------------------- */

    SELECT
        @cantidadContratados = COUNT(*)
    FROM ParticipacionProceso
    WHERE idProceso = @idProceso
      AND estado = 'CONTRATADO';


    UPDATE Vacante
    SET
        cantidadCubiertas = @cantidadContratados
    WHERE idVacante = @idVacante;


    /* --------------------------------------------------------
       ACTUALIZAR ESTADO DEL PROCESO
       -------------------------------------------------------- */

    EXEC ActualizarEstadoProceso
        @idProceso;


    COMMIT TRANSACTION;

END;
GO

/* ============================================================
   PROCEDIMIENTOS - ENTREVISTA
   ============================================================ */


/* ------------------------------------------------------------
   Registrar Entrevista
   ------------------------------------------------------------ */

CREATE PROCEDURE RegistrarEntrevista
    @idParticipacion INT,
    @fechaEntrevista DATE,
    @horaEntrevista TIME,
    @modalidad       VARCHAR(20),
    @observacion     NVARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS
    (
        SELECT 1
        FROM ParticipacionProceso AS pp
        INNER JOIN Proceso AS p
            ON p.idProceso = pp.idProceso
        WHERE pp.idParticipacion = @idParticipacion
          AND p.estado NOT IN
          (
              'CERRADO',
              'CANCELADO'
          )
    )
    BEGIN
        THROW 50020,
            'La participacion no existe o el proceso ya finalizo.',
            1;
    END;

    IF @fechaEntrevista < CONVERT(DATE, GETDATE())
    BEGIN
        THROW 50021,
            'La fecha de entrevista no puede ser anterior a la fecha actual.',
            1;
    END;

    INSERT INTO Entrevista
    (
        idParticipacion,
        idUsuarioRealiza,
        fechaEntrevista,
        horaEntrevista,
        modalidad,
        estado,
        resultado,
        observacion,
        comentarioResultado
    )
    VALUES
    (
        @idParticipacion,
        NULL,
        @fechaEntrevista,
        @horaEntrevista,
        @modalidad,
        'PROGRAMADA',
        'PENDIENTE',
        @observacion,
        NULL
    );

    UPDATE ParticipacionProceso
    SET
        estado = 'ENTREVISTA_PROGRAMADA'
    WHERE idParticipacion = @idParticipacion;
END;
GO

/* ------------------------------------------------------------
   Registrar entrevista realizada
   ------------------------------------------------------------ */

CREATE OR ALTER PROCEDURE RegistrarResultadoEntrevista
    @idEntrevista        INT,
    @idUsuarioRealiza    INT,
    @comentarioResultado NVARCHAR(2000)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @idProceso INT;

    /* --------------------------------------------------------
       VERIFICAR ENTREVISTA
       -------------------------------------------------------- */

    IF NOT EXISTS
    (
        SELECT 1
        FROM Entrevista
        WHERE idEntrevista = @idEntrevista
          AND estado = 'PROGRAMADA'
    )
    BEGIN
        THROW 50024,
            'La entrevista no existe o ya fue procesada.',
            1;
    END;


    /* --------------------------------------------------------
       OBTENER PROCESO DE LA ENTREVISTA
       -------------------------------------------------------- */

    SELECT
        @idProceso = pp.idProceso
    FROM Entrevista AS e
    INNER JOIN ParticipacionProceso AS pp
        ON pp.idParticipacion = e.idParticipacion
    WHERE e.idEntrevista = @idEntrevista;


    /* --------------------------------------------------------
       VERIFICAR USUARIO
       -------------------------------------------------------- */

    IF NOT EXISTS
    (
        SELECT 1
        FROM Usuario
        WHERE idUsuario = @idUsuarioRealiza
          AND estado = 'ACTIVO'
    )
    BEGIN
        THROW 50026,
            'El usuario que registra la entrevista no existe o está inactivo.',
            1;
    END;


    /* --------------------------------------------------------
       VALIDAR COMENTARIO
       -------------------------------------------------------- */

    IF @comentarioResultado IS NULL
       OR LTRIM(RTRIM(@comentarioResultado)) = ''
    BEGIN
        THROW 50027,
            'Debe registrar los comentarios de la entrevista.',
            1;
    END;


    /* --------------------------------------------------------
       REGISTRAR ENTREVISTA COMO REALIZADA
       -------------------------------------------------------- */

    UPDATE Entrevista
    SET
        estado = 'REALIZADA',
        resultado = 'PENDIENTE',
        idUsuarioRealiza = @idUsuarioRealiza,
        comentarioResultado = @comentarioResultado
    WHERE idEntrevista = @idEntrevista;


    /* --------------------------------------------------------
       ACTUALIZAR PARTICIPACIÓN
       -------------------------------------------------------- */

    UPDATE ParticipacionProceso
    SET
        estado = 'ENTREVISTADO'
    WHERE idParticipacion =
    (
        SELECT idParticipacion
        FROM Entrevista
        WHERE idEntrevista = @idEntrevista
    );


    /* --------------------------------------------------------
       ACTUALIZAR ESTADO DEL PROCESO
       -------------------------------------------------------- */

    EXEC ActualizarEstadoProceso
        @idProceso;

END;
GO

/* ------------------------------------------------------------
   Actualizar Entrevista
   ------------------------------------------------------------ */

CREATE PROCEDURE ActualizarEntrevista
    @idEntrevista    INT,
    @fechaEntrevista DATE,
    @horaEntrevista  TIME,
    @modalidad       VARCHAR(20),
    @observacion     NVARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS
    (
        SELECT 1
        FROM Entrevista
        WHERE idEntrevista = @idEntrevista
          AND estado = 'PROGRAMADA'
    )
    BEGIN
        THROW 50022,
            'La entrevista no existe o ya no puede ser modificada.',
            1;
    END;

    UPDATE Entrevista
    SET
        fechaEntrevista = @fechaEntrevista,
        horaEntrevista = @horaEntrevista,
        modalidad = @modalidad,
        observacion = @observacion
    WHERE idEntrevista = @idEntrevista;
END;
GO


/* ------------------------------------------------------------
   Buscar Entrevista
   ------------------------------------------------------------ */

CREATE PROCEDURE BuscarEntrevista
    @idProceso       INT = NULL,
    @idParticipacion INT = NULL,
    @estado          VARCHAR(20) = NULL,
    @resultado       VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        e.idEntrevista,
        e.idParticipacion,

        pp.idProceso,
        p.codigo AS codigoProceso,

        v.codigo AS codigoVacante,
        v.cargo,

        pp.idPostulante,
        po.codigo AS codigoPostulante,
        po.nombre + ' ' + po.apellido AS postulante,

        e.idUsuarioRealiza,
        ur.nombre + ' ' + ur.apellido AS usuarioRealiza,

        e.fechaEntrevista,
        e.horaEntrevista,
        e.modalidad,

        e.estado,
        e.resultado,

        e.observacion,
        e.comentarioResultado

    FROM Entrevista AS e

    INNER JOIN ParticipacionProceso AS pp
        ON pp.idParticipacion = e.idParticipacion

    INNER JOIN Proceso AS p
        ON p.idProceso = pp.idProceso

    INNER JOIN Vacante AS v
        ON v.idVacante = p.idVacante

    INNER JOIN Postulante AS po
        ON po.idPostulante = pp.idPostulante

    LEFT JOIN Usuario AS ur
        ON ur.idUsuario = e.idUsuarioRealiza

    WHERE
        (@idProceso IS NULL
            OR p.idProceso = @idProceso)

        AND

        (@idParticipacion IS NULL
            OR e.idParticipacion = @idParticipacion)

        AND

        (@estado IS NULL
            OR e.estado = @estado)

        AND

        (@resultado IS NULL
            OR e.resultado = @resultado)

    ORDER BY
        e.fechaEntrevista DESC,
        e.horaEntrevista DESC;
END;
GO


/* ------------------------------------------------------------
   Cancelar Entrevista
   ------------------------------------------------------------ */

CREATE PROCEDURE CancelarEntrevista
    @idEntrevista INT,
    @observacion  NVARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS
    (
        SELECT 1
        FROM Entrevista
        WHERE idEntrevista = @idEntrevista
          AND estado = 'PROGRAMADA'
    )
    BEGIN
        THROW 50023,
            'La entrevista no existe o ya fue procesada.',
            1;
    END;

    UPDATE Entrevista
    SET
        estado = 'CANCELADA',
        resultado = 'PENDIENTE',
        observacion = @observacion
    WHERE idEntrevista = @idEntrevista;
END;
GO


/* ------------------------------------------------------------
   Actualizar comentarios de entrevista realizada
   ------------------------------------------------------------ */

CREATE OR ALTER PROCEDURE ActualizarComentarioEntrevista
    @idEntrevista        INT,
    @comentarioResultado NVARCHAR(2000)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS
    (
        SELECT 1
        FROM Entrevista
        WHERE idEntrevista = @idEntrevista
          AND estado = 'REALIZADA'
    )
    BEGIN
        THROW 50028,
            'La entrevista no existe o no está realizada.',
            1;
    END;


    IF @comentarioResultado IS NULL
       OR LTRIM(RTRIM(@comentarioResultado)) = ''
    BEGIN
        THROW 50029,
            'Debe registrar los comentarios de la entrevista.',
            1;
    END;


    UPDATE Entrevista
    SET
        comentarioResultado = @comentarioResultado
    WHERE idEntrevista = @idEntrevista
      AND estado = 'REALIZADA';

END;
GO



/* ============================================================
   VERIFICAR QUE EL USUARIO FUE CREADO
   ============================================================ */

SELECT
    idUsuario,
    codigo,
    nombre,
    apellido,
    email,
    passwordHash,
    rol,
    estado
FROM dbo.Usuario
WHERE email = 'admin@vptalent.com';
GO







/* ============================================================
   DATOS DE PRUEBA - vpTalent
   Base esperada: vpTalent ya creada y VACIA.
   Motor: Microsoft SQL Server

   ============================================================ */

USE vpTalent;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    
/* ============================================================
    CREAR USUARIO INICIAL PARA ACCEDER AL SISTEMA
    ============================================================

    Correo:      admin@vptalent.com
    Contraseña:  Admin123
    Rol:         GERENTE
    Estado:      ACTIVO
    ============================================================ */


    INSERT INTO dbo.Usuario
    (
        codigo, nombre, apellido, email, passwordHash,
        rol,estado, fechaRegistro
    )
    VALUES
    ('USR-001', 'Mariana', 'Torres', 'gerente@vptalent.com', 
            CONVERT(
            VARCHAR(64),
            HASHBYTES('SHA2_256', 'Gerent123'),
            2),
    'GERENTE', 'ACTIVO', '2026-06-02'),
    ('USR-002', 'Lucia', 'Fernandez', 'lucia.fernandez@vptalent.com', 
            CONVERT(
            VARCHAR(64),
            HASHBYTES('SHA2_256', 'Reclut123'),
            2),
    'RECLUTADOR', 'ACTIVO', '2026-06-03'),
    ('USR-003', 'Andrea', 'Castillo', 'andrea.castillo@vptalent.com', 
            CONVERT(
            VARCHAR(64),
            HASHBYTES('SHA2_256', 'Reclut123'),
            2),
    'RECLUTADOR', 'ACTIVO', '2026-06-05'),
    ('USR-004', 'Carlos', 'Ramirez', 'analista@vptalent.com', 
            CONVERT(
            VARCHAR(64),
            HASHBYTES('SHA2_256', 'Analist123'),
            2),
    'ANALISTA', 'ACTIVO', '2026-06-08'),
    ('USR-005', 'Sofia', 'Mendoza', 'sofia.mendoza@vptalent.com', 
            CONVERT(
            VARCHAR(64),
            HASHBYTES('SHA2_256', 'Reclut123'),
            2),
    'RECLUTADOR', 'INACTIVO', '2026-06-10'),
    ('USR-006', 'Valeria', 'Salazar', 'valeria.salazar@vptalent.com', 
            CONVERT(
            VARCHAR(64),
            HASHBYTES('SHA2_256', 'Reclut123'),
            2),
    'RECLUTADOR', 'ACTIVO', '2026-06-12'),
        ('USR-007', 'Usuario', 'Nuevo 1', 'usuario1@vptalent.com', 
            CONVERT(
            VARCHAR(64),
            HASHBYTES('SHA2_256', 'Usuario1'),
            2),
    'RECLUTADOR', 'ACTIVO', '2026-06-12');
    /* ========================================================
       2. CLIENTES
       ======================================================== */
    
    INSERT INTO Cliente
    (
        codigo, razonSocial, ruc, contacto, cargoContacto,
        email, telefono, estado, fechaRegistro
    )
    VALUES
    ('CLI-00001', 'Banco de Crédito del Perú', '20100047218', 'Mariana Salazar', 'Jefa de Atracción de Talento', 'mariana.salazar@bcp.com.pe', '984456789', 'ACTIVO', '2026-06-01'),
    ('CLI-00002', 'Alicorp S.A.A.', '20100055237', 'Patricia Torres', 'Coordinadora de Selección', 'patricia.torres@alicorp.com.pe', '982432109', 'ACTIVO', '2026-06-03'),
    ('CLI-00003', 'Intercorp Perú Ltd.', '20100053412', 'Carlos Mendoza', 'Gerente de Recursos Humanos', 'carlos.mendoza@intercorp.com.pe', '983543210', 'ACTIVO', '2026-06-05'),
    ('CLI-00004', 'Entel Perú S.A.', '20106897914', 'Luis Fernandez', 'HR Business Partner', 'luis.fernandez@entel.pe', '981321098', 'ACTIVO', '2026-06-06'),
    ('CLI-00005', 'Saga Falabella S.A.', '20100128056', 'Andrea Castillo', 'Jefa de Atracción de Talento', 'andrea.castillo@falabella.com', '980210987', 'ACTIVO', '2026-06-08'),
    ('CLI-00006', 'Ferreyros S.A.', '20100028698', 'Jorge Paredes', 'Gerente de Gestión Humana', 'jorge.paredes@ferreyros.com.pe', '979876543', 'ACTIVO', '2026-06-11'),
    ('CLI-00007', 'Credicorp Capital Perú S.A.A.', '20538810636', 'Rocio Valdivia', 'Business Partner de Personas', 'rocio.valdivia@credicorpcapital.com', '978765432', 'ACTIVO', '2026-06-14'),
    ('CLI-00008', 'Servicios Empresariales Lima SAC', '20678912345', 'Luis Mendoza', 'Director Administrativo', 'luis.mendoza@selima.com.pe', '985456789', 'INACTIVO', '2026-06-15');

    /* ========================================================
       3. POSTULANTES
       ======================================================== */
    INSERT INTO Postulante
    (
        codigo, dni, nombre, apellido, email, telefono,
        profesion, experiencia, rutaCv, estado, fechaRegistro
    )
    VALUES
    ('POS-00001', '70123456', 'Juan', 'Perez', 'juan.perez@gmail.com', '987111111', 'Ingeniero de Sistemas',
     'Ingeniero de Sistemas con cinco años de experiencia en desarrollo backend y arquitectura de servicios. Ha participado en proyectos empresariales con Java, Spring Boot, APIs REST, SQL Server y Git, trabajando con equipos ágiles y realizando integraciones con sistemas internos. Cuenta con experiencia en análisis de requerimientos, desarrollo de servicios, pruebas de integración y mantenimiento evolutivo de aplicaciones de alta concurrencia.',
     '/cv/POS-00001.pdf', 'ACTIVO', '2026-06-15'),
    ('POS-00002', '70234567', 'Ana', 'Gomez', 'ana.gomez@gmail.com', '987222222', 'Ingeniera de Software',
     'Ingeniera de Software con cuatro años de experiencia en desarrollo frontend y construcción de interfaces web empresariales. Ha trabajado con React, JavaScript, TypeScript, HTML, CSS, consumo de APIs REST y control de versiones con Git. Se ha desempeñado en equipos multidisciplinarios, participando además en levantamiento de requerimientos, pruebas funcionales y mejora de experiencia de usuario.',
     '/cv/POS-00002.pdf', 'ACTIVO', '2026-06-17'),
    ('POS-00003', '70345678', 'Pedro', 'Castillo', 'pedro.castillo@gmail.com', '987333333', 'Ingeniero Informático',
     'Ingeniero Informático con seis años de experiencia en desarrollo de aplicaciones empresariales sobre el ecosistema Microsoft. Posee experiencia sólida en C#, ASP.NET Core, Entity Framework Core, SQL Server, APIs REST y patrones de arquitectura para aplicaciones web. Ha participado en proyectos de mantenimiento y modernización de sistemas internos, incluyendo análisis técnico, implementación de nuevas funcionalidades y corrección de incidencias de producción.',
     '/cv/POS-00003.pdf', 'ACTIVO', '2026-06-18'),
    ('POS-00004', '70456789', 'Laura', 'Mendoza', 'laura.mendoza@gmail.com', '987444444', 'Analista de Datos',
     'Analista de Datos con cuatro años de experiencia en preparación, transformación y análisis de información empresarial. Maneja SQL, Power BI, Excel avanzado y herramientas de visualización para construir indicadores utilizados en decisiones comerciales y operativas. Ha trabajado con diferentes áreas usuarias, documentando necesidades, validando resultados y proponiendo automatizaciones para reducir tareas manuales y mejorar la calidad de los reportes.',
     '/cv/POS-00004.pdf', 'ACTIVO', '2026-06-20'),
    ('POS-00005', '70567890', 'Diego', 'Torres', 'diego.torres@gmail.com', '987555555', 'Ingeniero de Sistemas',
     'Ingeniero de Sistemas con tres años de experiencia en aseguramiento de calidad de software. Ha ejecutado pruebas funcionales, pruebas de regresión, pruebas de integración y validaciones de historias de usuario, además de registrar y dar seguimiento a incidencias. Tiene experiencia trabajando bajo metodologías ágiles y colaborando con desarrolladores y analistas para verificar que los entregables cumplan los criterios definidos.',
     '/cv/POS-00005.pdf', 'ACTIVO', '2026-06-22'),
    ('POS-00006', '70678901', 'Camila', 'Rojas', 'camila.rojas@gmail.com', '987666666', 'Ingeniera de Sistemas',
     'Ingeniera de Sistemas con cinco años de experiencia en desarrollo backend utilizando Java y Spring Boot. Ha implementado APIs REST, procesos de integración, consultas SQL y componentes orientados a servicios, además de participar en despliegues y soporte de aplicaciones. Su experiencia incluye análisis de rendimiento, resolución de incidencias y trabajo coordinado con equipos de frontend y QA.',
     '/cv/POS-00006.pdf', 'ACTIVO', '2026-06-23'),
    ('POS-00007', '70789012', 'Miguel', 'Herrera', 'miguel.herrera@gmail.com', '987777777', 'Ingeniero de Software',
     'Ingeniero de Software con siete años de experiencia en desarrollo de plataformas web y servicios empresariales. Cuenta con experiencia en C#, ASP.NET Core, SQL Server, Entity Framework Core, Docker y servicios REST. Ha liderado pequeños equipos técnicos y participado en decisiones de diseño, revisión de código y definición de estándares para mantener aplicaciones escalables y fáciles de mantener.',
     '/cv/POS-00007.pdf', 'ACTIVO', '2026-06-24'),
    ('POS-00008', '70890123', 'Daniela', 'Vargas', 'daniela.vargas@gmail.com', '987888888', 'Diseñadora UX/UI',
     'Diseñadora UX/UI con cuatro años de experiencia en diseño de productos digitales, investigación de usuarios y construcción de prototipos de alta fidelidad. Utiliza Figma para estructurar flujos, componentes y sistemas visuales, y trabaja de manera coordinada con desarrolladores y product managers. Ha participado en proyectos de banca, comercio electrónico y servicios digitales, priorizando accesibilidad, consistencia visual y facilidad de uso.',
     '/cv/POS-00008.pdf', 'ACTIVO', '2026-06-25'),
    ('POS-00009', '70901234', 'Fernando', 'Quispe', 'fernando.quispe@gmail.com', '987999999', 'Ingeniero de Sistemas',
     'Ingeniero de Sistemas con dos años y medio de experiencia en desarrollo frontend. Ha construido interfaces con React, JavaScript, HTML y CSS, integrando servicios REST y manejando estados de aplicación. Posee experiencia en corrección de errores visuales, adaptación responsive y colaboración con diseñadores para trasladar prototipos a componentes reutilizables.',
     '/cv/POS-00009.pdf', 'ACTIVO', '2026-06-26'),
    ('POS-00010', '71012345', 'Gabriela', 'Navarro', 'gabriela.navarro@gmail.com', '988101010', 'Administradora',
     'Administradora con seis años de experiencia en gestión de procesos de recursos humanos, coordinación de entrevistas y seguimiento de candidatos. Ha trabajado con indicadores de selección, elaboración de reportes, coordinación con áreas solicitantes y documentación de procesos. Posee experiencia utilizando herramientas digitales para centralizar información y mantener trazabilidad de las actividades realizadas durante los procesos de contratación.',
     '/cv/POS-00010.pdf', 'ACTIVO', '2026-06-27'),
    ('POS-00011', '71123456', 'Ricardo', 'Salinas', 'ricardo.salinas@gmail.com', '988121212', 'Analista de Datos',
     'Analista de Datos con cinco años de experiencia en SQL, Power BI y automatización de reportes. Ha desarrollado modelos de información para áreas financieras y comerciales, realizando validaciones de consistencia y análisis de indicadores. Su perfil combina capacidades técnicas con facilidad para explicar resultados a usuarios no técnicos y traducir necesidades de negocio en consultas y visualizaciones.',
     '/cv/POS-00011.pdf', 'ACTIVO', '2026-06-28'),
    ('POS-00012', '71234567', 'Valentina', 'Soto', 'valentina.soto@gmail.com', '988131313', 'Ingeniera de Software',
     'Ingeniera de Software con tres años de experiencia en desarrollo frontend con React y TypeScript. Ha participado en aplicaciones empresariales responsivas, integración de APIs, validación de formularios y creación de componentes reutilizables. Tiene experiencia colaborando con equipos de UX/UI y QA, además de mantener documentación técnica y atender incidencias posteriores a la puesta en producción.',
     '/cv/POS-00012.pdf', 'ACTIVO', '2026-06-29'),
    ('POS-00013', '71345678', 'Sergio', 'Flores', 'sergio.flores@gmail.com', '988141414', 'Ingeniero de Sistemas',
     'Ingeniero de Sistemas con ocho años de experiencia en desarrollo .NET y administración de bases de datos SQL Server. Ha implementado aplicaciones web con ASP.NET Core, servicios REST, procesos batch y consultas optimizadas. También ha participado en migraciones de aplicaciones antiguas, revisión de procedimientos almacenados y definición de controles para mejorar la estabilidad de los sistemas empresariales.',
     '/cv/POS-00013.pdf', 'ACTIVO', '2026-06-30'),
    ('POS-00014', '71456789', 'Paola', 'Cabrera', 'paola.cabrera@gmail.com', '988151515', 'Ingeniera Industrial',
     'Ingeniera Industrial con cinco años de experiencia en análisis de procesos, control de indicadores y mejora continua. Ha trabajado con equipos de tecnología para identificar oportunidades de automatización y documentar procesos operativos. Posee conocimientos de SQL y herramientas de inteligencia de negocios, además de experiencia presentando resultados a jefaturas y áreas usuarias.',
     '/cv/POS-00014.pdf', 'ACTIVO', '2026-07-01'),
    ('POS-00015', '71567890', 'Luis', 'Medina', 'luis.medina@gmail.com', '988161616', 'Ingeniero de Sistemas',
     'Ingeniero de Sistemas con cuatro años de experiencia en QA y automatización de pruebas. Ha trabajado con pruebas funcionales, regresión, APIs y validación de servicios, complementando las pruebas manuales con herramientas de automatización. Se caracteriza por documentar escenarios de manera detallada y mantener comunicación constante con desarrollo para priorizar defectos.',
     '/cv/POS-00015.pdf', 'ACTIVO', '2026-07-02'),
    ('POS-00016', '71678901', 'Natalia', 'Paredes', 'natalia.paredes@gmail.com', '988171717', 'Diseñadora UX/UI',
     'Diseñadora UX/UI con cinco años de experiencia en productos digitales y diseño de sistemas de componentes. Ha desarrollado flujos de usuario, wireframes, prototipos y especificaciones para equipos de desarrollo. Cuenta con experiencia trabajando con métricas de usabilidad y realizando iteraciones de diseño a partir de pruebas y retroalimentación de usuarios.',
     '/cv/POS-00016.pdf', 'ACTIVO', '2026-07-03'),
    ('POS-00017', '71789012', 'Alonso', 'Vega', 'alonso.vega@gmail.com', '988181818', 'Ingeniero de Software',
     'Ingeniero de Software con cinco años de experiencia en aplicaciones web utilizando Java, Spring Boot y bases de datos relacionales. Ha participado en servicios REST, integración con sistemas externos, revisión de código y soporte de aplicaciones. Posee experiencia en metodologías ágiles y en coordinación con QA para resolver incidencias detectadas durante las pruebas.',
     '/cv/POS-00017.pdf', 'ACTIVO', '2026-07-04'),
    ('POS-00018', '71890123', 'Carolina', 'Leon', 'carolina.leon@gmail.com', '988191919', 'Ingeniera de Sistemas',
     'Ingeniera de Sistemas con cuatro años de experiencia en desarrollo .NET y construcción de APIs para sistemas empresariales. Ha trabajado con C#, ASP.NET Core, SQL Server y Entity Framework Core, participando desde el análisis de requerimientos hasta la implementación y soporte. También tiene experiencia documentando endpoints y realizando pruebas de integración con aplicaciones frontend.',
     '/cv/POS-00018.pdf', 'ACTIVO', '2026-07-05'),
    ('POS-00019', '71901234', 'Martin', 'Acosta', 'martin.acosta@gmail.com', '988202020', 'Analista de Datos',
     'Analista de Datos con tres años de experiencia en construcción de reportes, consultas SQL y visualización de información. Ha trabajado con Power BI, Excel avanzado y bases de datos relacionales, colaborando con áreas comerciales y operativas. Tiene facilidad para documentar definiciones de indicadores y mantener consistencia entre las fuentes utilizadas por diferentes reportes.',
     '/cv/POS-00019.pdf', 'ACTIVO', '2026-07-06'),
    ('POS-00020', '72012345', 'Elena', 'Ramos', 'elena.ramos@gmail.com', '988212121', 'Administradora',
     'Administradora con cuatro años de experiencia en coordinación de procesos administrativos y soporte a equipos de recursos humanos. Ha gestionado agendas, seguimiento de documentación, comunicación con candidatos y elaboración de reportes de avance. Cuenta con experiencia utilizando herramientas de gestión y manteniendo información organizada para facilitar la toma de decisiones.',
     '/cv/POS-00020.pdf', 'INACTIVO', '2026-07-07');

    /* ========================================================
       4. VACANTES
       ======================================================== */
    INSERT INTO Vacante
    (
        codigo, cargo, descripcion, perfil, cantidadVacantes,
        cantidadCubiertas, modalidad, ubicacion, salarioMinimo,
        salarioMaximo, estado, fechaSolicitud, fechaLimite, idCliente
    )
    VALUES
    ('VAC-00001', 'Desarrollador Backend Java',
     'La empresa requiere incorporar un Desarrollador Backend Java para fortalecer el equipo encargado de construir y mantener servicios empresariales. La posición participará en el análisis técnico de requerimientos, diseño de componentes, desarrollo de APIs REST, integración con bases de datos y atención de incidencias. Se espera una persona capaz de trabajar con metodologías ágiles, documentar sus cambios y coordinar con frontend, QA y analistas funcionales para asegurar entregables estables y mantenibles.',
     'Profesional de Ingeniería de Sistemas, Software o carreras afines, con experiencia demostrable en Java, Spring Boot, APIs REST, SQL y Git. Se valorará conocimiento de pruebas de integración, patrones de diseño, arquitectura por capas y trabajo con equipos ágiles. Debe contar con capacidad para analizar problemas técnicos, proponer soluciones y mantener comunicación efectiva con las áreas involucradas en el desarrollo.',
     2, 0, 'HIBRIDO', 'San Isidro, Lima', 4500.00, 6500.00, 'EN_PROCESO', '2026-07-15', '2026-09-15', 1),

    ('VAC-00002', 'Desarrollador Frontend React',
     'Se busca un profesional para desarrollar y mantener interfaces web modernas orientadas a usuarios de servicios financieros. El puesto tendrá participación directa en la construcción de componentes reutilizables, integración con servicios REST, validación de formularios, manejo de estados y adaptación responsive. La persona seleccionada deberá trabajar coordinadamente con UX/UI, backend y QA, manteniendo estándares de calidad de código y documentando adecuadamente las funcionalidades implementadas.',
     'Experiencia en React, JavaScript o TypeScript, HTML, CSS, consumo de APIs REST y Git. Se requiere criterio para convertir diseños en interfaces consistentes y responsivas, capacidad para detectar problemas de usabilidad y disposición para trabajar con revisiones de código y metodologías ágiles. Se valorará experiencia en bibliotecas de componentes y pruebas frontend.',
     1, 0, 'REMOTO', 'Lima', 3800.00, 5500.00, 'EN_PROCESO', '2026-07-18', '2026-09-20', 2),

    ('VAC-00003', 'Analista de Datos',
     'El área de inteligencia de negocios requiere un Analista de Datos para consolidar información proveniente de diferentes fuentes y convertirla en reportes útiles para la toma de decisiones. La posición participará en la construcción y validación de consultas SQL, elaboración de indicadores, mantenimiento de tableros y análisis de información histórica. El rol tendrá contacto frecuente con usuarios de negocio, por lo que será necesario comprender requerimientos, validar resultados y explicar hallazgos de manera clara.',
     'Profesional de Ingeniería de Sistemas, Estadística, Economía, Ingeniería Industrial o carreras afines. Experiencia con SQL, Power BI, Excel avanzado y análisis de datos. Se requiere capacidad para validar consistencia de información, documentar indicadores y trabajar con usuarios no técnicos. Se valorará experiencia en automatización de reportes y manejo de grandes volúmenes de información.',
     2, 0, 'HIBRIDO', 'Lima', 4000.00, 6000.00, 'EN_PROCESO', '2026-07-20', '2026-09-25', 3),

    ('VAC-00004', 'Desarrollador .NET',
     'La organización busca un Desarrollador .NET para participar en la evolución de aplicaciones empresariales utilizadas por distintas áreas internas. El profesional será responsable de implementar funcionalidades, construir y mantener APIs, trabajar con SQL Server y participar en actividades de soporte y mejora continua. El puesto requiere capacidad para comprender sistemas existentes, proponer cambios técnicamente viables y mantener una adecuada calidad de código durante todo el ciclo de desarrollo.',
     'Experiencia con C#, ASP.NET Core, Entity Framework Core y SQL Server. Conocimiento de APIs REST, arquitectura MVC, Git y buenas prácticas de desarrollo. Se valorará experiencia con pruebas de integración, procedimientos almacenados y despliegues de aplicaciones web. Debe tener capacidad de análisis y disposición para trabajar coordinadamente con analistas, QA y otros desarrolladores.',
     1, 0, 'HIBRIDO', 'La Molina, Lima', 5000.00, 7000.00, 'EN_PROCESO', '2026-07-10', '2026-08-30', 4),

    ('VAC-00005', 'Diseñador UX/UI',
     'Se requiere un Diseñador UX/UI para participar en la definición y evolución de experiencias digitales para diferentes productos de la organización. El profesional deberá investigar necesidades de usuarios, estructurar flujos, diseñar wireframes y prototipos, documentar componentes y trabajar con desarrollo para asegurar una correcta implementación visual y funcional. La posición tendrá participación en reuniones con equipos de producto y deberá justificar decisiones de diseño con base en objetivos de negocio y experiencia de usuario.',
     'Experiencia en diseño UX/UI, Figma, prototipado, arquitectura de información y diseño responsive. Se valorará experiencia con sistemas de diseño, pruebas de usabilidad y trabajo conjunto con desarrolladores. Se requiere capacidad de comunicación, organización y criterio para priorizar soluciones según las necesidades del producto.',
     1, 0, 'REMOTO', 'Lima', 3500.00, 5200.00, 'EN_PROCESO', '2026-07-22', '2026-09-05', 5),

    ('VAC-00006', 'QA Tester',
     'El equipo de calidad necesita incorporar un QA Tester para asegurar que las nuevas funcionalidades cumplan los criterios definidos antes de llegar a producción. La posición ejecutará pruebas funcionales y de regresión, documentará evidencias, registrará incidencias y realizará seguimiento de correcciones. También participará en la definición de escenarios de prueba junto con analistas y desarrolladores, contribuyendo a reducir errores y mejorar la estabilidad de los productos digitales.',
     'Experiencia en pruebas funcionales, pruebas de regresión, documentación de casos de prueba y seguimiento de incidencias. Se valorará conocimiento de APIs, herramientas de pruebas y metodologías ágiles. Capacidad de análisis, atención al detalle y comunicación clara son requisitos importantes para el rol.',
     1, 1, 'REMOTO', 'Lima', 3200.00, 4500.00, 'CERRADA', '2026-06-20', '2026-07-31', 6),

    ('VAC-00008', 'Desarrollador Backend .NET',
     'Se requiere incorporar dos desarrolladores backend para fortalecer un equipo que mantiene aplicaciones empresariales críticas. Las funciones incluyen análisis de requerimientos, desarrollo de APIs, integración con SQL Server, mantenimiento de aplicaciones ASP.NET Core, revisión de código y soporte de incidencias. El cliente busca perfiles con autonomía técnica y capacidad para integrarse rápidamente a un equipo que trabaja con entregas iterativas y control de calidad antes de cada despliegue.',
     'Experiencia profesional con C#, ASP.NET Core, Entity Framework Core, SQL Server y APIs REST. Se valorará experiencia con procedimientos almacenados, Git, pruebas de integración y arquitectura MVC. El candidato deberá demostrar capacidad para analizar requerimientos, resolver problemas y mantener código claro, documentado y alineado con estándares del equipo.',
     2, 2, 'HIBRIDO', 'San Isidro, Lima', 4800.00, 6800.00, 'CERRADA', '2026-06-10', '2026-07-30', 1),

    ('VAC-00009', 'Analista de Recursos Humanos',
     'El cliente solicita un Analista de Recursos Humanos para apoyar procesos administrativos y de selección de personal. La posición todavía no ha sido derivada a un proceso formal de selección dentro de la consultora, por lo que permanece como una vacante abierta disponible para ser revisada por la gerencia y posteriormente asignada a un responsable. El objetivo de este registro es representar una oportunidad recién recibida y pendiente de inicio de proceso.',
     'Profesional de Recursos Humanos, Psicología, Administración o carreras afines, con experiencia en selección, seguimiento de candidatos, coordinación de entrevistas y elaboración de reportes. Se valorará conocimiento de herramientas de gestión de candidatos y capacidad para organizar información de múltiples procesos simultáneos.',
     1, 0, 'PRESENCIAL', 'Miraflores, Lima', 3000.00, 4200.00, 'ABIERTA', '2026-08-12', '2026-09-30', 3);

    /* ========================================================
       5. PROCESOS DE SELECCION
       ======================================================== */
    INSERT INTO Proceso
    (
        codigo, idVacante, idUsuario, fechaInicio, fechaLimite,
        fechaCierre, estado, motivoCierre, cantidadCandidatosTerna
    )
    VALUES
    ('PRO-00001', 1, 2, '2026-07-16', '2026-09-15', NULL, 'ABIERTO', NULL, 3),
    ('PRO-00002', 2, 3, '2026-07-19', '2026-09-20', NULL, 'EN_SELECCION', NULL, 3),
    ('PRO-00003', 3, 6, '2026-07-21', '2026-09-25', NULL, 'EN_ENTREVISTA', NULL, 3),
    ('PRO-00004', 4, 2, '2026-07-11', '2026-08-30', NULL, 'TERNA', NULL, 3),
    ('PRO-00005', 5, 3, '2026-07-23', '2026-09-05', NULL, 'EN_EVALUACION_CLIENTE', NULL, 3),
    ('PRO-00006', 6, 4, '2026-06-21', '2026-07-31', '2026-07-29', 'CERRADO',
     'La vacante fue cubierta luego de completar las entrevistas y confirmar la contratacion del candidato seleccionado por el cliente.', 1),
    ('PRO-00008', 7, 2, '2026-06-11', '2026-07-30', '2026-07-28', 'CERRADO',
     'El cliente confirmo la seleccion de dos candidatos para cubrir las dos posiciones solicitadas, por lo que el proceso se cerro al completarse la totalidad de vacantes requeridas.', 3);
     /* ========================================================
   6. PARTICIPACIONES EN PROCESOS
   ======================================================== */

INSERT INTO ParticipacionProceso
(
    idProceso,
    idPostulante,
    estado,
    observacion,
    fechaRegistro,
    fechaActualizacion
)
VALUES

/* PRO-00002 - EN_SELECCION */
(2, 2, 'POSTULADO',
 'El perfil fue incorporado al proceso luego de revisar experiencia en desarrollo frontend, React y consumo de servicios REST. Se encuentra pendiente de evaluación inicial y de una eventual programación de entrevista si el reclutador confirma que cumple con los requisitos técnicos solicitados por el cliente.',
 '2026-07-20',
 '2026-07-20 09:15:00'),

(2, 9, 'POSTULADO',
 'El candidato presenta experiencia en React, JavaScript y construcción de interfaces responsivas. Su perfil se mantiene en evaluación comparativa con otros postulantes del proceso antes de definir quiénes avanzarán a la etapa de entrevista.',
 '2026-07-21',
 '2026-07-21 10:30:00'),

(2, 12, 'NO_INTERESADO',
 'Luego de revisar las condiciones de la oportunidad, la postulante manifestó que actualmente busca una posición con modalidad exclusivamente remota y un rango salarial superior al establecido para esta vacante. Se registra su decisión para mantener trazabilidad del contacto realizado.',
 '2026-07-22',
 '2026-07-22 14:20:00'),

(2, 14, 'DESCARTADO',
 'El perfil presenta experiencia relevante en análisis de procesos, pero no alcanza el nivel técnico de desarrollo frontend requerido para la posición. Se decidió no continuar con la candidatura después de la revisión curricular.',
 '2026-07-23',
 '2026-07-23 16:45:00'),


/* PRO-00003 - EN_ENTREVISTA */
(3, 4, 'ENTREVISTADO',
 'La candidata completó la entrevista inicial y demostró experiencia sólida en SQL, Power BI y elaboración de indicadores. Se recomienda mantenerla dentro del proceso mientras se compara su experiencia con los demás perfiles evaluados para la posición.',
 '2026-07-23',
 '2026-07-24 11:10:00'),

(3, 11, 'ENTREVISTADO',
 'El candidato fue entrevistado para validar conocimientos de SQL, modelamiento de información y comunicación con usuarios de negocio. La conversación permitió confirmar experiencia práctica en reportes y análisis de indicadores, quedando pendiente la decisión sobre su continuidad.',
 '2026-07-24',
 '2026-07-25 15:30:00'),

(3, 19, 'ENTREVISTA_PROGRAMADA',
 'El candidato fue preseleccionado por su experiencia en SQL y Power BI. Se programó una entrevista para profundizar en su experiencia con indicadores, validación de datos y relación con usuarios funcionales antes de decidir su avance.',
 '2026-07-25',
 '2026-07-25 17:00:00'),

(3, 10, 'DESCARTADO',
 'Aunque cuenta con experiencia administrativa y coordinación de procesos, el perfil no presenta la profundidad técnica en SQL y herramientas de análisis de datos requerida para la posición. Se registra el descarte luego de la revisión curricular.',
 '2026-07-25',
 '2026-07-26 09:40:00'),


/* PRO-00004 - TERNA */
(4, 3, 'EN_TERNA',
 'El candidato completó la entrevista y obtuvo una evaluación favorable por su experiencia en C#, ASP.NET Core, Entity Framework Core y SQL Server. Fue incorporado a la terna preliminar por presentar un nivel técnico alineado con los requerimientos del cliente y capacidad para integrarse a un equipo de desarrollo empresarial.',
 '2026-07-16',
 '2026-07-18 10:20:00'),

(4, 7, 'EN_TERNA',
 'El perfil fue incorporado a la terna debido a su experiencia amplia en desarrollo .NET, revisión de código y participación en decisiones de arquitectura. Durante la evaluación demostró capacidad para resolver problemas técnicos y explicar criterios utilizados para diseñar soluciones mantenibles.',
 '2026-07-17',
 '2026-07-19 13:45:00'),

(4, 18, 'ENTREVISTADO',
 'La candidata completó satisfactoriamente la entrevista técnica y presentó experiencia relevante en C#, ASP.NET Core, SQL Server y construcción de APIs. Se mantiene como candidata entrevistada mientras se realiza la comparación final para determinar si debe completar la terna.',
 '2026-07-18',
 '2026-07-18 16:30:00'),

(4, 13, 'DESCARTADO',
 'El candidato cuenta con experiencia técnica considerable en .NET, pero el proceso de evaluación mostró una diferencia respecto al nivel de disponibilidad requerido para la posición. Se decidió no continuar con su candidatura y se documenta el motivo para futuras búsquedas.',
 '2026-07-19',
 '2026-07-20 09:25:00'),


/* PRO-00005 - EN_EVALUACION_CLIENTE */
(5, 8, 'EN_TERNA',
 'La candidata fue incorporada a la terna después de completar la entrevista y demostrar experiencia consistente en UX research, Figma, diseño de sistemas y trabajo coordinado con desarrollo. Su perfil presenta buena correspondencia con la necesidad del cliente y se encuentra listo para la etapa de evaluación por parte de la empresa solicitante.',
 '2026-07-28',
 '2026-07-29 10:15:00'),

(5, 16, 'EN_TERNA',
 'El perfil fue considerado para la terna por su experiencia en productos digitales, prototipado, diseño de componentes y pruebas de usabilidad. Durante la entrevista explicó de manera estructurada cómo transforma necesidades de usuario en soluciones visuales y cómo coordina con equipos técnicos para asegurar una implementación consistente.',
 '2026-07-29',
 '2026-07-30 11:40:00'),

(5, 15, 'EN_TERNA',
 'El candidato fue evaluado favorablemente para la terna de la posición UX/UI debido a su capacidad para analizar requerimientos y traducirlos en flujos de experiencia. Aunque su experiencia principal se relaciona con QA, mostró conocimiento suficiente de validación de interfaces y trabajo colaborativo con diseño y desarrollo, por lo que el cliente podrá evaluar su adecuación final al puesto.',
 '2026-07-30',
 '2026-07-31 14:10:00'),

(5, 20, 'NO_SELECCIONADO',
 'La candidata participó inicialmente en la búsqueda, pero el cliente priorizó perfiles con experiencia más directa en diseño de productos digitales y herramientas especializadas de UX/UI. Se registra el resultado para conservar el historial del proceso y evitar nuevos contactos sobre esta misma oportunidad.',
 '2026-07-30',
 '2026-08-01 16:20:00'),


/* PRO-00006 - CERRADO */
(6, 5, 'CONTRATADO',
 'El candidato completó las etapas de evaluación y fue seleccionado por el cliente para cubrir la vacante de QA Tester. La decisión se tomó considerando su experiencia en pruebas funcionales, regresión, documentación de incidencias y coordinación con equipos de desarrollo. El proceso se cierra una vez confirmada la contratación.',
 '2026-07-27',
 '2026-07-29 15:45:00'),

(6, 15, 'NO_SELECCIONADO',
 'El candidato alcanzó la etapa de entrevista y presentó experiencia relevante en QA, pero el cliente decidió seleccionar otro perfil con mayor experiencia en el contexto específico de pruebas funcionales solicitado para el proyecto. Se registra el resultado final para completar la trazabilidad del proceso.',
 '2026-07-27',
 '2026-07-29 16:10:00'),

(6, 10, 'DESCARTADO',
 'El perfil fue revisado durante la búsqueda inicial, pero no cumplió con los requisitos técnicos mínimos de experiencia en aseguramiento de calidad. Se descartó antes de avanzar a una entrevista formal y se conserva la observación como referencia para futuras búsquedas.',
 '2026-07-22',
 '2026-07-23 10:00:00'),


/* PRO-00008 - CERRADO */
(7, 3, 'CONTRATADO',
 'El candidato fue seleccionado para una de las dos posiciones de desarrollador backend .NET. La evaluación consideró su experiencia en C#, ASP.NET Core, Entity Framework Core, SQL Server y desarrollo de APIs. El cliente confirmó su contratación y con ello se cubrió una de las posiciones disponibles.',
 '2026-07-24',
 '2026-07-26 12:30:00'),

(7, 18, 'CONTRATADO',
 'La candidata fue seleccionada para la segunda posición de desarrollador backend .NET. Durante las entrevistas demostró experiencia práctica en C#, ASP.NET Core, SQL Server y servicios REST, además de una adecuada capacidad para analizar requerimientos y resolver incidencias. El cliente confirmó su contratación y el proceso quedó completamente cubierto.',
 '2026-07-25',
 '2026-07-27 09:50:00'),

(7, 13, 'NO_SELECCIONADO',
 'El candidato llegó a una etapa avanzada del proceso y presentó una experiencia técnica sólida; sin embargo, el cliente priorizó perfiles con mayor coincidencia con el stack específico utilizado actualmente en el equipo. Se registra el resultado final para mantener la trazabilidad de la decisión.',
 '2026-07-25',
 '2026-07-27 10:15:00'),

(7, 17, 'DESCARTADO',
 'El candidato fue evaluado durante la etapa inicial y presentó experiencia relevante en Java y Spring Boot, pero la posición requería experiencia específica y reciente en tecnologías .NET. Por esta razón no continuó en el proceso de selección.',
 '2026-07-20',
 '2026-07-21 11:30:00');
    /* ========================================================
       7. ENTREVISTAS
       ======================================================== */
    INSERT INTO Entrevista
    (
        idParticipacion, idUsuarioRealiza, fechaEntrevista,
        horaEntrevista, modalidad, estado, resultado,
        observacion, comentarioResultado
    )
    VALUES
    /* PRO-00003 */
    (5, 6, '2026-07-30', '10:00', 'VIRTUAL', 'REALIZADA', 'PENDIENTE',
     'Entrevista técnica inicial para validar experiencia con SQL, Power BI, modelamiento de información y capacidad para interpretar requerimientos provenientes de áreas de negocio.',
     'Durante la entrevista, la candidata explicó con claridad experiencias anteriores relacionadas con construcción de reportes y análisis de indicadores. Mostró dominio práctico de SQL y Power BI, describiendo ejemplos de validación de datos y tratamiento de inconsistencias. También demostró capacidad para conversar con usuarios no técnicos y transformar necesidades funcionales en consultas y visualizaciones. Se recomienda mantenerla en evaluación para una posible siguiente etapa.'),

    (6, 6, '2026-07-31', '15:30', 'VIRTUAL', 'REALIZADA', 'PENDIENTE',
     'Entrevista de evaluación de conocimientos técnicos y experiencia en análisis de datos empresariales, con énfasis en SQL, Power BI y definición de indicadores.',
     'El candidato presentó experiencia consistente en SQL y herramientas de visualización. Explicó cómo valida la información antes de construir indicadores y cómo documenta las definiciones para evitar interpretaciones distintas entre áreas. Respondió adecuadamente a preguntas sobre optimización de consultas y control de calidad de datos. Su comunicación fue clara y orientada a negocio, por lo que se considera un perfil competitivo para continuar en el proceso.'),

    (7, 6, '2026-08-20', '11:00', 'VIRTUAL', 'PROGRAMADA', 'PENDIENTE',
     'Entrevista programada para profundizar en experiencia con SQL, Power BI, construcción de indicadores y relación con usuarios funcionales. Se requiere validar especialmente la autonomía del candidato para levantar requerimientos y traducirlos en reportes.',
     NULL),

    /* PRO-00004 */
    (9, 2, '2026-07-15', '09:30', 'VIRTUAL', 'REALIZADA', 'PENDIENTE',
     'Entrevista técnica para validar experiencia en C#, ASP.NET Core, Entity Framework Core, SQL Server y construcción de APIs REST.',
     'El candidato demostró dominio de C# y ASP.NET Core, explicando experiencias concretas de desarrollo de APIs y mantenimiento de aplicaciones empresariales. También describió correctamente el uso de Entity Framework Core y SQL Server, incluyendo criterios para separar responsabilidades entre capas. Mostró una capacidad adecuada para diagnosticar problemas y justificar decisiones técnicas. La evaluación fue favorable y el candidato fue considerado para la terna.'),

    (10, 2, '2026-07-16', '16:00', 'VIRTUAL', 'REALIZADA', 'PENDIENTE',
     'Entrevista técnica y de experiencia para validar conocimientos de desarrollo .NET, revisión de código, trabajo en equipo y resolución de problemas.',
     'El candidato presentó una trayectoria amplia en desarrollo .NET y pudo explicar con claridad situaciones en las que tuvo que revisar código, mejorar componentes existentes y tomar decisiones de diseño. Mostró criterio para identificar riesgos técnicos y propuso alternativas razonables para mantener la estabilidad de aplicaciones empresariales. Su perfil fue considerado altamente compatible con la posición y fue incorporado a la terna.'),

    (11, 2, '2026-07-17', '10:30', 'VIRTUAL', 'REALIZADA', 'PENDIENTE',
     'Entrevista técnica para validar experiencia en desarrollo backend .NET, integración de servicios y uso de SQL Server.',
     'La candidata explicó proyectos desarrollados con C# y ASP.NET Core, incluyendo integración con APIs y consultas sobre SQL Server. Respondió correctamente a preguntas sobre arquitectura y manejo de datos, y demostró experiencia en documentación técnica. Su desempeño fue satisfactorio y se consideró que cumple con la mayor parte de los requisitos, aunque se decidió mantenerla como candidata entrevistada mientras se comparaban los perfiles de la terna.'),

    /* PRO-00005 */
    (13, 3, '2026-07-28', '09:00', 'VIRTUAL', 'REALIZADA', 'PENDIENTE',
     'Entrevista para evaluar experiencia en UX/UI, investigación de usuarios, Figma, prototipado y coordinación con equipos de desarrollo.',
     'La candidata explicó de forma estructurada su proceso de investigación y diseño, desde la identificación del problema hasta la construcción y validación de prototipos. Mostró dominio de Figma y experiencia en sistemas de diseño, además de una buena comprensión de las restricciones técnicas que deben considerarse al trabajar con desarrollo. Su perfil fue evaluado favorablemente y se incorporó a la terna.'),

    (14, 3, '2026-07-29', '14:30', 'VIRTUAL', 'REALIZADA', 'PENDIENTE',
     'Entrevista orientada a validar experiencia en diseño de productos digitales, sistemas de componentes, prototipado y pruebas de usabilidad.',
     'La candidata presentó experiencia sólida en diseño de productos digitales y explicó casos en los que utilizó pruebas de usabilidad para iterar sobre una solución. Mostró capacidad para documentar componentes y coordinar con desarrollo, explicando cómo mantiene consistencia visual entre diferentes pantallas. La evaluación fue positiva y se consideró que su perfil es adecuado para ser presentado al cliente.'),

    (15, 3, '2026-07-30', '11:30', 'VIRTUAL', 'REALIZADA', 'PENDIENTE',
     'Entrevista para validar la capacidad del candidato de comprender requerimientos de producto, colaborar con diseño y desarrollo y aportar desde la perspectiva de calidad de experiencia.',
     'El candidato explicó su experiencia en QA y validación de interfaces, mostrando criterio para identificar problemas de usabilidad y consistencia visual. Aunque su trayectoria no es exclusivamente de UX/UI, demostró una comprensión práctica de flujos de usuario y capacidad para trabajar con diseñadores y desarrolladores. Debido a la amplitud de su perfil y a la necesidad del cliente, fue incluido en la terna para evaluación final.'),

    /* PRO-00006 */
    (17, 4, '2026-07-23', '09:30', 'PRESENCIAL', 'REALIZADA', 'PENDIENTE',
     'Entrevista para validar experiencia en pruebas funcionales, regresión, documentación de casos e identificación de incidencias.',
     'El candidato describió experiencias concretas ejecutando pruebas funcionales y de regresión, documentando evidencias y haciendo seguimiento de incidencias con equipos de desarrollo. Mostró atención al detalle y capacidad para estructurar escenarios de prueba a partir de criterios de aceptación. El cliente valoró positivamente su experiencia y confirmó posteriormente su selección para cubrir la vacante.'),

    (18, 4, '2026-07-24', '15:00', 'VIRTUAL', 'REALIZADA', 'PENDIENTE',
     'Entrevista para validar conocimientos de QA, análisis de incidencias y experiencia en pruebas sobre aplicaciones empresariales.',
     'El candidato presentó experiencia relevante en aseguramiento de calidad y mostró conocimientos de pruebas funcionales y validación de servicios. Sin embargo, durante la entrevista se observó menor experiencia en el tipo de pruebas requerido por el proyecto específico del cliente. El perfil fue considerado competitivo, pero finalmente el cliente priorizó a otro candidato con mayor ajuste a la necesidad inmediata.'),


    /* PRO-00008 */
    (20, 2, '2026-07-18', '09:00', 'VIRTUAL', 'REALIZADA', 'PENDIENTE',
     'Entrevista técnica para validar experiencia en C#, ASP.NET Core, SQL Server, Entity Framework Core y desarrollo de APIs.',
     'El candidato demostró experiencia sólida en desarrollo backend .NET y pudo explicar proyectos relacionados con APIs, persistencia de datos y mantenimiento de aplicaciones. Mostró capacidad para analizar requerimientos y resolver incidencias con un enfoque estructurado. El cliente consideró que su experiencia estaba alineada con el equipo y posteriormente confirmó su contratación.'),
    (21, 2, '2026-07-19', '11:00', 'VIRTUAL', 'REALIZADA', 'PENDIENTE',
     'Entrevista técnica para validar experiencia en C#, ASP.NET Core, SQL Server y trabajo con aplicaciones empresariales.',
     'La candidata explicó proyectos desarrollados con tecnologías .NET y describió su experiencia en construcción de APIs y mantenimiento de aplicaciones. Mostró buena capacidad de análisis, comunicación clara y disposición para trabajar con equipos multidisciplinarios. La evaluación fue favorable y el cliente confirmó su contratación para la segunda posición disponible.'),
    (22, 2, '2026-07-20', '16:30', 'VIRTUAL', 'REALIZADA', 'PENDIENTE',
     'Entrevista avanzada para validar experiencia técnica en .NET y compatibilidad con el stack utilizado por el cliente.',
     'El candidato mostró una experiencia general sólida en desarrollo backend, pero la mayor parte de su trayectoria reciente se encuentra orientada a Java y Spring Boot. Aunque respondió correctamente a conceptos generales de desarrollo web y bases de datos, presentó menor profundidad en ASP.NET Core y Entity Framework Core respecto a los perfiles finalmente seleccionados. El cliente decidió no continuar con su candidatura.'),
    (23, 2, '2026-07-21', '14:00', 'VIRTUAL', 'REALIZADA', 'PENDIENTE',
     'Entrevista para validar experiencia en desarrollo backend y capacidad de adaptación al stack .NET solicitado por el cliente.',
     'Durante la entrevista se revisó la experiencia del candidato en Java, Spring Boot y servicios REST. El perfil mostró buenas capacidades de desarrollo y resolución de problemas, pero no alcanzó el nivel de experiencia reciente requerido específicamente en tecnologías .NET. Por esta razón no continuó en la selección final, aunque se considera un perfil potencialmente útil para futuras vacantes Java.' );

    /* ========================================================
       8. VALIDACIONES DEL DATASET
       ======================================================== */

    UPDATE v
    SET v.cantidadCubiertas = x.cantidadContratados
    FROM Vacante v
    INNER JOIN
    (
        SELECT
            p.idVacante,
            COUNT(*) AS cantidadContratados
        FROM Proceso p
        INNER JOIN ParticipacionProceso pp
            ON pp.idProceso = p.idProceso
        WHERE pp.estado = 'CONTRATADO'
        GROUP BY p.idVacante
    ) x
        ON x.idVacante = v.idVacante;

    /* Garantizar que las vacantes sin contratados mantengan 0. */
    UPDATE Vacante
    SET cantidadCubiertas = 0
    WHERE idVacante IN
    (
        SELECT v2.idVacante
        FROM Vacante v2
        LEFT JOIN
        (
            SELECT p.idVacante, COUNT(*) AS cantidadContratados
            FROM Proceso p
            INNER JOIN ParticipacionProceso pp
                ON pp.idProceso = p.idProceso
            WHERE pp.estado = 'CONTRATADO'
            GROUP BY p.idVacante
        ) x
            ON x.idVacante = v2.idVacante
        WHERE ISNULL(x.cantidadContratados, 0) = 0
    );

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
GO

/* ============================================================
   CONSULTAS DE COMPROBACION
   ============================================================ */

SELECT
    idCliente, codigo, razonSocial, estado, fechaRegistro
FROM Cliente
ORDER BY idCliente;
GO

SELECT
    idUsuario, codigo, nombre + ' ' + apellido AS responsable,
    rol, estado
FROM Usuario
ORDER BY idUsuario;
GO

SELECT
    idVacante, codigo, cargo, estado,
    cantidadVacantes, cantidadCubiertas,
    idCliente
FROM Vacante
ORDER BY idVacante;
GO

SELECT
    p.idProceso,
    p.codigo AS codigoProceso,
    v.codigo AS codigoVacante,
    v.cargo,
    c.razonSocial AS cliente,
    u.nombre + ' ' + u.apellido AS responsable,
    p.estado,
    p.cantidadCandidatosTerna,
    p.fechaInicio,
    p.fechaLimite,
    p.fechaCierre
FROM Proceso p
INNER JOIN Vacante v ON v.idVacante = p.idVacante
INNER JOIN Cliente c ON c.idCliente = v.idCliente
INNER JOIN Usuario u ON u.idUsuario = p.idUsuario
ORDER BY p.idProceso;
GO

SELECT
    pp.idParticipacion,
    p.codigo AS codigoProceso,
    v.cargo,
    po.codigo AS codigoPostulante,
    po.nombre + ' ' + po.apellido AS postulante,
    pp.estado,
    pp.fechaRegistro
FROM ParticipacionProceso pp
INNER JOIN Proceso p ON p.idProceso = pp.idProceso
INNER JOIN Vacante v ON v.idVacante = p.idVacante
INNER JOIN Postulante po ON po.idPostulante = pp.idPostulante
ORDER BY pp.idParticipacion;
GO

SELECT
    e.idEntrevista,
    p.codigo AS codigoProceso,
    v.cargo,
    po.nombre + ' ' + po.apellido AS postulante,
    e.fechaEntrevista,
    e.horaEntrevista,
    e.modalidad,
    e.estado,
    e.resultado,
    ur.nombre + ' ' + ur.apellido AS usuarioRealiza
FROM Entrevista e
INNER JOIN ParticipacionProceso pp ON pp.idParticipacion = e.idParticipacion
INNER JOIN Proceso p ON p.idProceso = pp.idProceso
INNER JOIN Vacante v ON v.idVacante = p.idVacante
INNER JOIN Postulante po ON po.idPostulante = pp.idPostulante
LEFT JOIN Usuario ur ON ur.idUsuario = e.idUsuarioRealiza
ORDER BY e.fechaEntrevista DESC, e.horaEntrevista DESC;
GO

SELECT
    (SELECT COUNT(*) FROM Cliente) AS TotalClientes,
    (SELECT COUNT(*) FROM Usuario WHERE estado = 'ACTIVO') AS UsuariosActivos,
    (SELECT COUNT(*) FROM Postulante WHERE estado = 'ACTIVO') AS PostulantesActivos,
    (SELECT COUNT(*) FROM Vacante WHERE estado = 'ABIERTA') AS VacantesAbiertas,
    (SELECT COUNT(*) FROM Vacante WHERE estado = 'EN_PROCESO') AS VacantesEnProceso,
    (SELECT COUNT(*) FROM Vacante WHERE estado = 'CERRADA') AS VacantesCerradas,
    (SELECT COUNT(*) FROM Proceso WHERE estado <> 'CERRADO') AS ProcesosActivos,
    (SELECT COUNT(*) FROM Entrevista WHERE estado = 'PROGRAMADA') AS EntrevistasProgramadas,
    (SELECT COUNT(*) FROM Entrevista WHERE estado = 'REALIZADA') AS EntrevistasRealizadas,
    (SELECT COUNT(*) FROM Entrevista WHERE estado = 'CANCELADA') AS EntrevistasCanceladas;
GO


/* ============================================================
   CONSULTAS DE PRUEBA
   ============================================================ */


/* ------------------------------------------------------------
   CLIENTES
   ------------------------------------------------------------ */

SELECT *
FROM Cliente;
GO


/* ------------------------------------------------------------
   USUARIOS
   ------------------------------------------------------------ */

SELECT *
FROM Usuario;
GO


/* ------------------------------------------------------------
   POSTULANTES
   ------------------------------------------------------------ */

SELECT *
FROM Postulante;
GO


/* ------------------------------------------------------------
   VACANTES
   ------------------------------------------------------------ */

SELECT *
FROM Vacante;
GO


/* ------------------------------------------------------------
   PROCESOS
   ------------------------------------------------------------ */

SELECT *
FROM Proceso;
GO


/* ------------------------------------------------------------
   PARTICIPACIONES
   ------------------------------------------------------------ */

SELECT *
FROM ParticipacionProceso;
GO


/* ------------------------------------------------------------
   ENTREVISTAS
   ------------------------------------------------------------ */

SELECT *
FROM Entrevista;
GO


/* ============================================================
   CONSULTA GENERAL DE PROCESOS
   ============================================================ */

SELECT
    p.idProceso,
    p.codigo AS codigoProceso,
    v.codigo AS codigoVacante,
    v.cargo,
    c.razonSocial AS cliente,
    u.nombre + ' ' + u.apellido AS responsable,
    p.estado AS estadoProceso,
    p.fechaInicio,
    p.fechaLimite,
    p.fechaCierre,
    p.cantidadCandidatosTerna
FROM Proceso AS p
INNER JOIN Vacante AS v
    ON v.idVacante = p.idVacante
INNER JOIN Cliente AS c
    ON c.idCliente = v.idCliente
INNER JOIN Usuario AS u
    ON u.idUsuario = p.idUsuario
ORDER BY
    p.fechaInicio DESC;
GO


/* ============================================================
   CONSULTA GENERAL DE POSTULANTES POR PROCESO
   ============================================================ */

SELECT
    p.codigo AS codigoProceso,
    v.codigo AS codigoVacante,
    v.cargo,
    po.codigo AS codigoPostulante,
    po.nombre + ' ' + po.apellido AS postulante,
    pp.estado AS estadoParticipacion,
    pp.observacion
FROM ParticipacionProceso AS pp
INNER JOIN Proceso AS p
    ON p.idProceso = pp.idProceso
INNER JOIN Vacante AS v
    ON v.idVacante = p.idVacante
INNER JOIN Postulante AS po
    ON po.idPostulante = pp.idPostulante
ORDER BY
    p.idProceso,
    po.apellido,
    po.nombre;
GO


/* ============================================================
   CONSULTA GENERAL DE ENTREVISTAS
   ============================================================ */

SELECT
    e.idEntrevista,

    p.codigo AS codigoProceso,

    v.codigo AS codigoVacante,
    v.cargo,

    po.codigo AS codigoPostulante,
    po.nombre + ' ' + po.apellido AS postulante,

    e.fechaEntrevista,
    e.horaEntrevista,
    e.modalidad,

    e.estado,
    e.resultado,

    e.observacion AS observacionProgramacion,

    e.comentarioResultado,

    e.idUsuarioRealiza,

    ur.nombre + ' ' + ur.apellido AS usuarioRealiza

FROM Entrevista AS e

INNER JOIN ParticipacionProceso AS pp
    ON pp.idParticipacion = e.idParticipacion

INNER JOIN Proceso AS p
    ON p.idProceso = pp.idProceso

INNER JOIN Vacante AS v
    ON v.idVacante = p.idVacante

INNER JOIN Postulante AS po
    ON po.idPostulante = pp.idPostulante

LEFT JOIN Usuario AS ur
    ON ur.idUsuario = e.idUsuarioRealiza

ORDER BY
    e.fechaEntrevista DESC,
    e.horaEntrevista DESC;
GO
