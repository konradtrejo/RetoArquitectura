using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Control.Application.Commands.CreateCargaArchivo
{
    public class CreateCargaArchivoValidator : AbstractValidator<CreateCargaArchivoCommand>
    {
        public CreateCargaArchivoValidator()
        {
            RuleFor(x => x.FileContent)
            .NotNull()
            .Must(c => c.Length > 0)
            .WithMessage("El archivo es obligatorio");

            RuleFor(x => x.FileSize)
                .GreaterThan(0)
                .LessThanOrEqualTo(10 * 1024 * 1024)
                .WithMessage("El archivo no debe exceder 10MB");

            RuleFor(x => x.FileName)
                .NotEmpty()
                .Must(f => f.EndsWith(".xlsx"))
                .WithMessage("Solo se permiten archivos Excel (.xlsx)");
        }
    }
}
