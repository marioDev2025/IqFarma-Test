--http://servnm09/EnlaceNM_Integral/
--http://localhost:33670/ReporteLogistica/vReporteCreacionConfirmacionTareas?Usuario=%40%40%40%21%21U5U5H%21U
--USE OFISEGU
--GO
--SELECT DBO.ufn_seg_DecriptarClave_OFISIS(CO_USUA) AS Contraseña,* FROM TMUSUA WHERE CO_USUA IN ('VMALCA')

USE MASTER
GO
CREATE DATABASE IQFARMA
GO 

CREATE TABLE AREA
(
    cod_area INT IDENTITY(1,1) PRIMARY KEY,
    nom_area VARCHAR(250) NOT NULL
);

GO
CREATE TABLE USUARIO
(
    cod_usu INT IDENTITY(1,1) PRIMARY KEY,
    nom_usu VARCHAR(250) NOT NULL,
    contra VARCHAR(250) NOT NULL,
    fecha DATETIME NOT NULL DEFAULT GETDATE(),
    cod_area INT NOT NULL,
    CONSTRAINT FK_USUARIO_AREA
        FOREIGN KEY (cod_area) REFERENCES AREA(cod_area)
);
GO

INSERT INTO AREA (nom_area)
VALUES
('RRHH'),
('SISTEMAS'),
('CONTABILIDAD');

INSERT INTO USUARIO (nom_usu, contra, cod_area)
VALUES
('jperez',   '123', 1),
('mlopez',   '234', 1),
('cramos',   '345', 2),
('atorres',  '456', 2),
('lgarcia',  '567', 2),
('sdiaz',    '678', 3),
('pcastro',  '789', 3),
('lmendoza', '890', 1),
('dflores',  '901', 2),
('eruiz',    '012', 3);
GO

CREATE PROCEDURE sp_ListarArea
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        cod_area,
        nom_area
    FROM AREA
    ORDER BY nom_area;
END;
GO

CREATE PROCEDURE sp_ListarUsuario
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        u.cod_usu,
        u.nom_usu,
        u.contra,
        u.fecha,
        u.cod_area,
        a.nom_area
    FROM USUARIO u
    INNER JOIN AREA a
        ON u.cod_area = a.cod_area
    ORDER BY u.cod_usu;
END;
GO

CREATE PROCEDURE sp_InsertarUsuario
(
    @nom_usu VARCHAR(250),
    @contra VARCHAR(250),
    @cod_area INT
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO USUARIO
    (
        nom_usu,
        contra,
        cod_area
    )
    VALUES
    (
        @nom_usu,
        @contra,
        @cod_area
    );
END;
GO

CREATE PROCEDURE sp_ModificarUsuario
(
    @cod_usu INT,
    @nom_usu VARCHAR(250),
    @contra VARCHAR(250),
    @cod_area INT
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE USUARIO
    SET
        nom_usu = @nom_usu,
        contra = @contra,
        cod_area = @cod_area
    WHERE cod_usu = @cod_usu;
END;
GO

CREATE PROCEDURE sp_EliminarUsuario
(
    @cod_usu INT
)
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM USUARIO
    WHERE cod_usu = @cod_usu;
END;
GO

