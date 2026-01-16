using Control.Application.Interfaces;
using Control.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Control.Infrastructure.Persistence
{
    public class CargaArchivoRepository : ICargaArchivoRepository
    {
        private readonly ControlDbContext _dbContext;

        public CargaArchivoRepository( ControlDbContext context)
        {
            _dbContext = context;
        }

        public Task AddDataProcesadaAsync(DataProcesada data, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task AddDetalleAsync(DetalleCarga detalle, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public async Task CreateAsync(CargaArchivo carga)
        {
            _dbContext.CargaArchivo.Add(carga); 
            await _dbContext.SaveChangesAsync();
        }

        public Task<bool> ExisteCargaActivaOPrevioPeriodoAsync(string periodo, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ExisteCodigoProductoAsync(string codigoProducto, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<CargaArchivo?> GetByIdAsync(Guid id, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(CargaArchivo carga, CancellationToken ct)
        {
            throw new NotImplementedException();
        }
    }
}
