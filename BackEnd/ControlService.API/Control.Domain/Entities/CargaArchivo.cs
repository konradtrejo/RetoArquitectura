using System;
using System.Collections.Generic;
using System.Text;

namespace Control.Domain.Entities
{
    public class CargaArchivo
    {
        public Guid Id { get; set; }
        public string NombreArchivo { get; set; } = default!;
        public string RutaArchivo { get; set; } = default!;
        public string Periodo { get; set; } = default!;
        public string Estado { get; set; } = default!;
        public string Usuario { get; set; } = default!;
        public DateTime FechaCarga { get; set; }
        public DateTime? FechaFin { get; set; }
        public int TotalRegistros { get; set; }
        public int RegistrosFallidos { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
