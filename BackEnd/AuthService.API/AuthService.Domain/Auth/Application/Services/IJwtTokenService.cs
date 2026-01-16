using System;
using System.Collections.Generic;
using System.Text;

namespace AuthService.Domain.Auth.Application.Services
{
    public interface IJwtTokenService
    {
        string GenerateToken(string email);
    }
}
