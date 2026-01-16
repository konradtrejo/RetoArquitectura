using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Control.Application.Commands.CreateCargaArchivo
{
    public record CreateCargaArchivoCommand(
        byte[] FileContent,
        string FileName,
        string ContentType,
        long FileSize,
        string UserEmail
        ) : IRequest<Guid>;
}
