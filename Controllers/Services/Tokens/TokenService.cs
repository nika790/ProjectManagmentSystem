using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ProjectManagmentSystem.Controllers.DTO;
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
        public string GenerateToken(InfoDTO info)
        {

            var jwtSettings = _configuration.GetSection("JwtSettings");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("ThisIsA_Super_Long_Secret_Key_For_JWT_Token_Validation_123456789!"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);




            var claims = new List<Claim>
            {

              new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),

                new Claim("Role", info.Role),

               new Claim("UserId", info.Id.ToString())

              //new Claim(ClaimTypes.NameIdentifier, info.Id.ToString())

         

            };


            var token = new JwtSecurityToken(
                issuer: "ProjectManagementSystem",
                audience: "ProjectManagementSystemUsers",
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}










      
//        public string GenerateTokenForAdmin(LoginDto loginDto, string role, Guid userId)
//        {

//            var jwtSettings = _configuration.GetSection("JwtSettings");
//            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
//            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

//            var claims = new List<Claim>
//    {
//        new Claim(JwtRegisteredClaimNames.Sub, loginDto.E_Name),
//        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
//        new Claim(ClaimTypes.NameIdentifier, userId.ToString()), // who is calling
//        new Claim(ClaimTypes.Role, role)                          // what role they have
//    };

//            var token = new JwtSecurityToken(
//                issuer: jwtSettings["Issuer"],
//                audience: jwtSettings["Audience"],
//                claims: claims,
//                expires: DateTime.Now.AddMinutes(Convert.ToDouble(jwtSettings["DurationInMinutes"])),
//                signingCredentials: creds
//            );

//            return new JwtSecurityTokenHandler().WriteToken(token);
//        }
//    }



//}


