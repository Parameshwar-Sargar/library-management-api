using LibraryManagementSystem.Dto;
using LibraryManagementSystem.Entity;
using LibraryManagementSystem.Enums;
using LibraryManagementSystem.Ripositry;
using LibraryManagementSystem.Services;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LibraryManagementSystem.ServicesImplementations
{
    public class UserService : IUserService
    {
        private readonly UserRepo _repo;

        public UserService(UserRepo repo)
        {
            _repo = repo;
        }


        public async Task<string> RegisterUser(RegisterDto dto)
        {
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new SignUp
            {
                UserName = dto.UserName,
                MailId = dto.MailId,
                Password = hashedPassword,
                Role = UserRole.User
            };

            await _repo.AddUser(user);

            return "User Registered Successfully";
        }


        public async Task<object> Login(LoginDto dto)
        {
            var user = await _repo.GetUserByEmail(dto.MailId);

            if (user == null)
                return "User not found";

            bool isValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.Password);

            if (!isValid)
                return "Invalid Password";

            var token = GenerateToken(user);

            return new
            {
                Token = token,
                UserName = user.UserName,
                Role = user.Role.ToString()
            };
        }

        private string GenerateToken(SignUp user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("THIS_IS_MY_SUPER_SECRET_KEY_123456789012345"));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
