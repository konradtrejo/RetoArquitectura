CREATE DATABASE CargasDB
use CargasDB

CREATE TABLE CargaArchivo (
    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    NombreArchivo NVARCHAR(255) NOT NULL,
    RutaArchivo NVARCHAR(500) NOT NULL,
    Periodo NVARCHAR(20) NOT NULL,
    Estado NVARCHAR(20) NOT NULL,
    Usuario NVARCHAR(150) NOT NULL,
    FechaCarga DATETIME2 NOT NULL,
    FechaFin DATETIME2 NULL,
    TotalRegistros INT NOT NULL DEFAULT 0,
    RegistrosFallidos INT NOT NULL DEFAULT 0,
    RowVersion ROWVERSION
);

CREATE INDEX IX_CargaArchivo_Periodo
ON CargaArchivo (Periodo);

CREATE TABLE DetalleCarga (
    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    CargaArchivoId UNIQUEIDENTIFIER NOT NULL,
    FilaExcel INT NOT NULL,
    Motivo NVARCHAR(500) NOT NULL,
    Fecha DATETIME2 NOT NULL,
    CONSTRAINT FK_DetalleCarga_CargaArchivo
        FOREIGN KEY (CargaArchivoId) REFERENCES CargaArchivo(Id)
);

CREATE TABLE DataProcesada (
    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    CargaArchivoId UNIQUEIDENTIFIER NOT NULL,
    CodigoProducto NVARCHAR(50) NOT NULL,
    NombreProducto NVARCHAR(255) NOT NULL,
    Periodo NVARCHAR(20) NOT NULL,
    FechaRegistro DATETIME2 NOT NULL,
    CONSTRAINT FK_DataProcesada_CargaArchivo
        FOREIGN KEY (CargaArchivoId) REFERENCES CargaArchivo(Id)
);

CREATE UNIQUE INDEX UX_DataProcesada_CodigoProducto
ON DataProcesada (CodigoProducto);