using Microsoft.AspNetCore.Mvc;
using ProjectManagmentSystem.Controllers.DTO;
using ProjectManagmentSystem.Controllers.personDTO;
using ProjectManagmentSystem.Models;

namespace ProjectManagmentSystem.Controllers.Services.Inteface
{
    public interface TokenServiceInterface
    {
        public string GenerateToken(InfoDTO info);
        Task <RefreshToken> GenerateRefreshToken(Employee employee);

      //  string GenerateTokenForAdmin(LoginDto loginDto, string role, Guid userId);


    }
}
