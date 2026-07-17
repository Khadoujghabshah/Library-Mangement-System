using Bibliotek.Data;
using Bibliotek.DTOs;
using Bibliotek.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MailKit.Net.Smtp;
using MimeKit;
namespace Bibliotek.Controllers
    
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }
     
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var exists = await _context.Users.AnyAsync(u => u.UserName == dto.UserName.ToLower());

            if (exists)
                return BadRequest("User already exists");
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.PassWord);
            var user = new User
            {
                FirstName=dto.FirstName.Trim(),
                LastName=dto.LastName.Trim(),
                UserName = dto.UserName.ToLower().Trim(),
                PassWord = hashedPassword,
                Phone = dto.Phone,
                Email=dto.Email.ToLower().Trim(),
                Role="User",
                IsEmailVerified=false
            };
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            var token = Guid.NewGuid().ToString();
            var verifiction = new EmailVerification
            {
                UserId = user.Id,
                Token = token,
                ExpiryDate= DateTime.Now.AddDays(24)
            };

            _context.EmailVerifications.Add(verifiction);
            await _context.SaveChangesAsync();
            var link = $"https://localhost:7293/api/auth/verify?token={token}";


            return Ok(new { message = "User created", link = link });
        }
        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.UserName == dto.UserName.ToLower());

            if (user == null)
                return BadRequest("Invalid username");
            bool isvalid = BCrypt.Net.BCrypt.Verify(dto.PassWord, user.PassWord);
            if(!isvalid)
                return BadRequest("Invalid username or password");
            if (!user.IsEmailVerified)
                return BadRequest("Please verify your email first");
            var key = new SymmetricSecurityKey(
     Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
        new Claim("userId", user.Id.ToString()),
        new Claim("username", user.UserName),
        new Claim(ClaimTypes.Role, user.Role)
    };
            if(!ModelState.IsValid) return BadRequest(ModelState);
        

        var token = new JwtSecurityToken(
    issuer: _configuration["Jwt:Issuer"],
    audience: _configuration["Jwt:Audience"],
    claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token)
            });
        }
        private async Task SendEmail(string email, string token)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress("Library App", "khadoujgh90@gmail.com"));
            message.To.Add(new MailboxAddress("", email));

            message.Subject = "Verify your account";

            message.Body = new TextPart("plain")
            {
                Text = $"Click to verify your account: https://localhost:7293/api/auth/verify?token={token}"
            };

            using var client = new SmtpClient();

            await client.ConnectAsync("smtp.gmail.com", 587, false);
            await client.AuthenticateAsync("khadoujgh90@gmail.com", "app-password");
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
                [HttpGet("verify")]
        public async Task<IActionResult> Verify(string token)
        {
            var record = await _context.EmailVerifications
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Token == token);

            if (record == null)
                return BadRequest("Invalid token");

          
            if (record.ExpiryDate < DateTime.Now)
                return BadRequest("Token expired");

       
            record.User.IsEmailVerified = true;

           
            _context.EmailVerifications.Remove(record);

            await _context.SaveChangesAsync();

            return Ok("Account verified successfully");
        }
    }
}

