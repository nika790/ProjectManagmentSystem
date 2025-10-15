using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ProjectManagmentSystem.Controllers.personDTO;
using ProjectManagmentSystem.Controllers.Services.Inteface;

using ProjectManagmentSystem.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ProjectManagmentSystem.Controllers.TokenService.accessToken
{
    public class TokenService : TokenServiceInterface
    {
        private readonly IConfiguration _configuration;
        private readonly ProjectManagmentSystemContext _context;


        public TokenService(IConfiguration configuration, ProjectManagmentSystemContext context)
        {
            _configuration = configuration;
            _context = context;
        }

    


        public async Task<RefreshToken> GenerateRefreshToken(Employee employee)
        {
            var generatedRefreshTokenString = Convert.ToBase64String(Guid.NewGuid().ToByteArray());

            var refreshToken = new RefreshToken
            {

                RefreshTokenId = Guid.NewGuid(),
                Token = generatedRefreshTokenString,
                Expiration = DateTime.UtcNow.AddDays(7),
                EmployeeId = employee.Id,
            };

             _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();

            return refreshToken;


        }







        //Access Token
        public string GenerateToken(LoginDto logindto)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("ThisIsASecretKeyForJwtToken12345!"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {

                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                  
                new Claim(JwtRegisteredClaimNames.Sub, logindto.E_Name),
               new Claim(ClaimTypes.Role, logindto.RoleName)

            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(Convert.ToDouble(jwtSettings["DurationInMinutes"])),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateTokenForAdmin(LoginDto loginDto, string role, Guid userId)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
    {
        new Claim(JwtRegisteredClaimNames.Sub, loginDto.E_Name),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        new Claim(ClaimTypes.NameIdentifier, userId.ToString()), // who is calling
        new Claim(ClaimTypes.Role, role)                          // what role they have
    };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(Convert.ToDouble(jwtSettings["DurationInMinutes"])),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }



}


