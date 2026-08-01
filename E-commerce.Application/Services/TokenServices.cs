using E_commerce.Application.Contracts;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.Services
{
    public class TokenServices(IOptions<JwtSettings> options) : ITokenServices
    {
        private readonly JwtSettings settings = options.Value;
        public string CreateToken(string UserId, string Email, string UserName, IEnumerable<string> roles)
        {
            var Claims = new List<Claim>()
            {
                new(ClaimTypes.NameIdentifier, UserId),
                new(ClaimTypes.Email, Email),
                new(ClaimTypes.Name, UserName ),

            };

            Claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
            var Key  = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SecretKey));
            var credentials = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken
                (
                issuer: settings.Issure,
                audience: settings.Audience,
                claims: Claims,
                expires: DateTime.Now.AddMinutes(settings.ExpirationMinutes),
                signingCredentials: credentials
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public class JwtSettings
    {
        public string SecretKey { get; set; } = default ;
        public string Issure { get; set; } = default;

        public string Audience { get; set; } = default;
        public int ExpirationMinutes { get; set; } = 60; 

    }
}
