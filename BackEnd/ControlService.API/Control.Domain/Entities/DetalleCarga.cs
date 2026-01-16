using System;
using System.Collections.Generic;
using System.Text;

namespace Control.Domain.Entities
{
    public class DetalleCarga
    {
        public Guid Id { get; set; }

        public Guid CargaArchivoId { get; set; }
        public CargaArchivo CargaArchivo { get; set; } = default!;

        public int FilaExcel { get; set; }
        public string Motivo { get; set; } = default!;

        public DateTime Fecha { get; set; }
    }

}
