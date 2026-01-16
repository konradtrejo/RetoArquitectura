using Control.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Control.Application.Interfaces
{
    public interface ICargaArchivoRepository
    {
        Task CreateAsync(CargaArchivo carga);
        Task<CargaArchivo?> GetByIdAsync(Guid id, CancellationToken ct);
        Task UpdateAsync(CargaArchivo carga, CancellationToken ct);

        Task<bool> ExisteCargaActivaOPrevioPeriodoAsync(string periodo,CancellationToken ct);

        Task AddDetalleAsync(DetalleCarga detalle, CancellationToken ct);

        Task<bool> ExisteCodigoProductoAsync(string codigoProducto,CancellationToken ct);

        Task AddDataProcesadaAsync(DataProcesada data,CancellationToken ct);
    }
}
