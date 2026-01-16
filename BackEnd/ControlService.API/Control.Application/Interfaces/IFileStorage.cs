using System;
using System.Collections.Generic;
using System.Text;

namespace Control.Application.Interfaces
{
    public interface IFileStorage
    {
        Task<string> SaveAsync(byte[] content, string fileName, string contentType, CancellationToken cancellationToken = default); 
    }
}
