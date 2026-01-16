using Control.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Control.Infrastructure.Persistence
{
    public class ControlDbContext : DbContext
    {
        public DbSet<CargaArchivo> CargaArchivo => Set<CargaArchivo>();
        public DbSet<DetalleCarga> DetallesCarga => Set<DetalleCarga>();
        public DbSet<DataProcesada> DataProcesada => Set<DataProcesada>();
        public ControlDbContext(DbContextOptions options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CargaArchivo>()
                .Property(x => x.RowVersion)
                .IsRowVersion();

            modelBuilder.Entity<DataProcesada>()
                .HasIndex(x => x.CodigoProducto)
                .IsUnique();
        }
    }
}
