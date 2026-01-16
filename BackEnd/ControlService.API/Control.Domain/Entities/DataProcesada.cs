using System;
using System.Collections.Generic;
using System.Text;

namespace Control.Domain.Entities
{
    public class DataProcesada
    {
        public Guid Id { get; set; }

        public Guid CargaArchivoId { get; set; }
        public CargaArchivo CargaArchivo { get; set; } = default!;

        public string CodigoProducto { get; set; } = default!;
        public string NombreProducto { get; set; } = default!;
        public string Periodo { get; set; } = default!;

        public DateTime FechaRegistro { get; set; }
    }
}
