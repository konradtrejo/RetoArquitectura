using AuthService.Domain.Auth.Application.DTOs;
using AuthService.Domain.Auth.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

//using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.API.Controllers.Auth
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
        private readonly IJwtTokenService _jwt;

        public AuthController(IJwtTokenService jwt)
        {
            _jwt = jwt;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (request.Email != "user@test.com" ||
                request.Password != "123456")
            {
                return Unauthorized();
            }

            var token = _jwt.GenerateToken(request.Email);

            return Ok(new
            {
                access_token = token,
                user= new {email= request.Email , password =request.Password }
            });
        }
    }
}
