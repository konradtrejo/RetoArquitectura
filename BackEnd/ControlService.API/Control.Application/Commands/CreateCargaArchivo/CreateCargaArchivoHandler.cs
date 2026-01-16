using Control.Application.Interfaces;
using Control.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Control.Application.Commands.CreateCargaArchivo
{
    public class CreateCargaArchivoHandler : IRequestHandler<CreateCargaArchivoCommand, Guid>
    {
        private readonly ICargaArchivoRepository _repository;
        private readonly IMessagePublisher _publisher;
        private readonly IFileStorage _fileStorage;
        public CreateCargaArchivoHandler( ICargaArchivoRepository cargaArchivoRepository, IMessagePublisher messagePublisher, IFileStorage fileStorage)
        {
            _publisher = messagePublisher;
            _repository = cargaArchivoRepository;
            _fileStorage = fileStorage;
        }


        public async Task<Guid> Handle(CreateCargaArchivoCommand request, CancellationToken cancellationToken)
        {
            var carga = new CargaArchivo
            {
                Id = Guid.NewGuid(),
                NombreArchivo = request.FileName,
                // File = request.FileContent,
                Usuario = request.UserEmail,
                Estado= "Pendiente",
                FechaCarga = DateTime.UtcNow,
                Periodo = $"{DateTime.UtcNow.Year}{DateTime.UtcNow.Month}",
                RutaArchivo =""
            };

            await _repository.CreateAsync(carga);
            var fileId = await _fileStorage.SaveAsync(
                               request.FileContent,
                               request.FileName,
                               request.ContentType
                            );

            await _publisher.PublishAsync(
                "carga.archivo.creado",
                new
                {
                    carga.Id,
                    FileId = fileId
                });

            return carga.Id;

        }
    }
}
