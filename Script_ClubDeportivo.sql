-- ============================================================
--  Script Base: Club Deportivo
--  Ejecutar en MySQL Workbench o desde la terminal
--  Orden: 1) Crear BD  2) Crear tablas  3) Stored Procedure
--         4) Datos de prueba
-- ============================================================

CREATE DATABASE IF NOT EXISTS ClubDeportivo
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_spanish_ci;

USE ClubDeportivo;

-- ------------------------------------------------------------
-- Tabla: Usuarios (para el Login)
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Usuarios (
    id          INT           AUTO_INCREMENT PRIMARY KEY,
    usuario     VARCHAR(50)   NOT NULL UNIQUE,
    contrasena  VARCHAR(100)  NOT NULL,
    activo      TINYINT(1)    NOT NULL DEFAULT 1
);

-- ------------------------------------------------------------
-- Tabla: Socios
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Socios (
    id                    INT           AUTO_INCREMENT PRIMARY KEY,
    nombre                VARCHAR(100)  NOT NULL,
    apellido              VARCHAR(100)  NOT NULL,
    dni                   VARCHAR(20)   NOT NULL UNIQUE,
    tipo                  ENUM('socio', 'no_socio') NOT NULL DEFAULT 'socio',
    fechaInscripcion      DATE          NOT NULL,
    fechaVencimientoCuota DATE,
    estadoActivo          TINYINT(1)    NOT NULL DEFAULT 1
);

-- ------------------------------------------------------------
-- Tabla: Cuotas
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Cuotas (
    id               INT              AUTO_INCREMENT PRIMARY KEY,
    idSocio          INT              NOT NULL,
    monto            DECIMAL(10, 2)   NOT NULL,
    tipo             ENUM('mensual', 'diaria') NOT NULL DEFAULT 'mensual',
    fechaPago        DATE             NOT NULL,
    fechaVencimiento DATE             NOT NULL,
    CONSTRAINT fk_cuotas_socio FOREIGN KEY (idSocio) REFERENCES Socios(id)
);

-- ------------------------------------------------------------
-- Tabla: Carnet
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Carnet (
    id           INT  AUTO_INCREMENT PRIMARY KEY,
    idSocio      INT  NOT NULL,
    fechaEmision DATE NOT NULL,
    CONSTRAINT fk_carnet_socio FOREIGN KEY (idSocio) REFERENCES Socios(id)
);

-- ------------------------------------------------------------
-- Stored Procedure: Validar Login
-- ------------------------------------------------------------
DROP PROCEDURE IF EXISTS sp_ValidarLogin;

DELIMITER //
CREATE PROCEDURE sp_ValidarLogin(
    IN  p_usuario    VARCHAR(50),
    IN  p_contrasena VARCHAR(100)
)
BEGIN
    SELECT id, usuario
    FROM   Usuarios
    WHERE  usuario    = p_usuario
      AND  contrasena = p_contrasena
      AND  activo     = 1;
END //
DELIMITER ;

-- ------------------------------------------------------------
-- Datos de prueba
-- ------------------------------------------------------------
-- Usuario admin (contraseña: admin123)
INSERT INTO Usuarios (usuario, contrasena)
VALUES ('admin', 'admin123')
ON DUPLICATE KEY UPDATE contrasena = 'admin123';

-- Socios de muestra
INSERT INTO Socios (nombre, apellido, dni, tipo, fechaInscripcion, fechaVencimientoCuota, estadoActivo)
VALUES
    ('Juan',   'García',   '30123456', 'socio',    CURDATE() - INTERVAL 6 MONTH, CURDATE() + INTERVAL 20 DAY, 1),
    ('María',  'López',    '28456789', 'socio',    CURDATE() - INTERVAL 3 MONTH, CURDATE(),                   1),
    ('Carlos', 'Rodríguez','35789012', 'socio',    CURDATE() - INTERVAL 1 YEAR,  CURDATE() - INTERVAL 5 DAY,  1),
    ('Ana',    'Martínez', '40111222', 'no_socio', CURDATE(),                    NULL,                        1)
ON DUPLICATE KEY UPDATE nombre = VALUES(nombre);
