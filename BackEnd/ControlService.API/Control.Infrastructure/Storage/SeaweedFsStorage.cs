using Control.Application.Interfaces;
using Control.Infrastructure.Storage.Models;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;

namespace Control.Infrastructure.Storage
{
    public class SeaweedFsStorage : IFileStorage
    {

        public readonly HttpClient _http;
        private readonly SeaweedFsSettings _settings;
        public SeaweedFsStorage(
          HttpClient http,
          IOptions<SeaweedFsSettings> options)
        {
            _http = http;
            _settings = options.Value;
        }
        public async Task<string> SaveAsync(byte[] content, string fileName, string contentType, CancellationToken cancellationToken = default)
        {
            var path = $"/excel/{Guid.NewGuid()}_{fileName}";
            var url = $"{_settings.MasterUrl}{path}";

          //  var uploadUrl = $"http://{assignResponse.PublicUrl}/{assignResponse.Fid}";

            using var form = new MultipartFormDataContent();
            var fileContent = new ByteArrayContent(content);
            fileContent.Headers.ContentType =
                new MediaTypeHeaderValue(contentType);

            form.Add(fileContent, "file", fileName);

            var response = await _http.PostAsync(url, form, cancellationToken);
            response.EnsureSuccessStatusCode();

            return path;
        }
    }
}
