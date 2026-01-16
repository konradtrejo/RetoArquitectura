using Control.Application.Commands.CreateCargaArchivo;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ControlService.API.Controllers.Upload
{
    //[Authorize]
    [Route("control/upload")]
    [ApiController]
    public class UploadController : ControllerBase
    {

        private readonly IMediator _mediator;

        public UploadController(IMediator mediator)
        {
            _mediator = mediator;
        }

      //  [Authorize]
        [HttpPost]
        public async Task<IActionResult> UploadExcel([FromForm] IFormFile file)
        {

            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);

            var command = new CreateCargaArchivoCommand(
                                                       ms.ToArray(), 
                                                       file.FileName, 
                                                       file.ContentType, 
                                                       file.Length, 
                                                       User!.Identity!.Name!??"user"
                                                       );

            var cargaId = await _mediator.Send( command );

            return Ok(new { cargaId });
        }


    }
}
