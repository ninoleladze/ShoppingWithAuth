using Microsoft.IdentityModel.Tokens;
using ShoppingWithAuth.Common;
using ShoppingWithAuth.Data;
using ShoppingWithAuth.DTOs.Auth;
using ShoppingWithAuth.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ShoppingWithAuth.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly DataContext _db;
        private readonly IConfiguration _config;
        private readonly SmtpService _smtpService;

        public AuthService(DataContext db, IConfiguration config, SmtpService smtpService)
        {
            _db = db;
            _config = config;
            _smtpService = smtpService;
        }

        public Result<int> Register(RegisterDto req)
        {
            if (string.IsNullOrWhiteSpace(req.FirstName))
                return Result<int>.BadRequest("First name is required.");
            if (string.IsNullOrWhiteSpace(req.LastName))
                return Result<int>.BadRequest("Last name is required.");
            if (string.IsNullOrWhiteSpace(req.Email))
                return Result<int>.BadRequest("Email is required.");
            if (string.IsNullOrWhiteSpace(req.Password))
                return Result<int>.BadRequest("Password is required.");
            if (_db.Users.Any(u => u.Email == req.Email))
                return Result<int>.BadRequest("Email is already in use.");

            Random random = new Random();

            User user = new User
            {
                FirstName = req.FirstName,
                LastName = req.LastName,
                Email = req.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(req.Password),
                VerificationCode = random.Next(100_000, 999_999).ToString()
            };
            _db.Users.Add(user);
            _db.SaveChanges();

            try
            {
                _smtpService.SendEmail("Verify Your Email", BuildVerificationEmail(user.FirstName, user.VerificationCode!), user.Email);
            }
            catch
            {
                _db.Users.Remove(user);
                _db.SaveChanges();
                return Result<int>.BadRequest("Failed to send verification email. Please try again.");
            }

            return Result<int>.Ok(user.Id);
        }

        public Result<string> Login(LoginDto req)
        {
            var user = _db.Users.FirstOrDefault(u => u.Email == req.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.Password))
                return Result<string>.BadRequest("Invalid email or password.");

            if (!user.IsVerified)
                return Result<string>.BadRequest("Please verify your email before logging in.");

            string accessToken = CreateAccessToken(user);
            return Result<string>.Ok(accessToken);
        }

        public Result<int> ResendVerification(string email)
        {
            var user = _db.Users.FirstOrDefault(u => u.Email == email);
            if (user == null)
                return Result<int>.NotFound("User not found.");
            if (user.IsVerified)
                return Result<int>.BadRequest("Email is already verified.");

            user.VerificationCode = new Random().Next(100_000, 999_999).ToString();
            user.UpdatedAt = DateTime.UtcNow;
            _db.SaveChanges();

            _smtpService.SendEmail("Verify Your Email", BuildVerificationEmail(user.FirstName, user.VerificationCode!), user.Email);
            return Result<int>.Ok(user.Id);
        }

        public Result<int> ForgotPassword(string email)
        {
            var user = _db.Users.FirstOrDefault(u => u.Email == email);
            if (user == null)
                return Result<int>.NotFound("User with this email not found.");
            if (!user.IsVerified)
                return Result<int>.BadRequest("Email is not verified.");

            user.ResetPasswordCode = new Random().Next(100_000, 999_999).ToString();
            user.UpdatedAt = DateTime.UtcNow;
            _db.SaveChanges();

            _smtpService.SendEmail("Reset Your Password", BuildPasswordResetEmail(user.FirstName, user.ResetPasswordCode!), user.Email);
            return Result<int>.Ok(user.Id);
        }

        public Result<int> ResetPassword(ResetPasswordDto req)
        {
            var user = _db.Users.FirstOrDefault(u => u.Email == req.Email);
            if (user == null)
                return Result<int>.NotFound("User not found.");
            if (user.ResetPasswordCode == null || user.ResetPasswordCode != req.Code)
                return Result<int>.BadRequest("Invalid or expired reset code.");

            user.Password = BCrypt.Net.BCrypt.HashPassword(req.Password);
            user.ResetPasswordCode = null;
            user.UpdatedAt = DateTime.UtcNow;

            _db.SaveChanges();
            return Result<int>.Ok(user.Id);
        }

        public Result<string> VerifyEmail(VerifyEmailDto req)
        {
            var user = _db.Users.FirstOrDefault(u => u.Email == req.Email);
            if (user == null)
                return Result<string>.NotFound("user not found");

            if (user.VerificationCode != req.Code)
                return Result<string>.BadRequest("verification code is not correct");

            user.IsVerified = true;
            user.VerificationCode = null;
            _db.SaveChanges();

            string accessToken = CreateAccessToken(user);
            return Result<string>.Ok(accessToken);
        }

        private static string BuildVerificationEmail(string firstName, string code) => $@"
<!DOCTYPE html>
<html lang=""en"">
<head><meta charset=""UTF-8""/><title>Verify Your Email</title></head>
<body style=""margin:0;padding:0;background-color:#fdf2f4;font-family:'Segoe UI',Tahoma,Geneva,Verdana,sans-serif;"">
  <table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background-color:#fdf2f4;padding:40px 0;"">
    <tr><td align=""center"">
      <table width=""520"" cellpadding=""0"" cellspacing=""0"" style=""background:#ffffff;border-radius:16px;overflow:hidden;box-shadow:0 4px 24px rgba(220,53,69,0.10);"">
        <tr><td style=""background:linear-gradient(135deg,#e83e5a 0%,#ff758c 60%,#ffb3c1 100%);padding:40px 40px 32px;text-align:center;"">
          <div style=""font-size:36px;margin-bottom:8px;"">🛍️</div>
          <h1 style=""margin:0;color:#ffffff;font-size:26px;font-weight:700;"">Shopping App</h1>
          <p style=""margin:6px 0 0;color:rgba(255,255,255,0.85);font-size:14px;"">Email Verification</p>
        </td></tr>
        <tr><td style=""padding:40px 40px 32px;"">
          <p style=""margin:0 0 8px;color:#6b2737;font-size:15px;font-weight:600;"">Hi {firstName},</p>
          <p style=""margin:0 0 28px;color:#7a7a8a;font-size:15px;line-height:1.6;"">Thanks for signing up! Use the code below to verify your email address.</p>
          <div style=""background:linear-gradient(135deg,#fff0f3,#ffe4ea);border:2px dashed #f4a3b0;border-radius:12px;padding:28px;text-align:center;margin-bottom:28px;"">
            <p style=""margin:0 0 6px;color:#c0526a;font-size:12px;font-weight:600;letter-spacing:1.5px;text-transform:uppercase;"">Your Verification Code</p>
            <p style=""margin:0;color:#d63051;font-size:42px;font-weight:800;letter-spacing:10px;font-family:'Courier New',monospace;"">{code}</p>
          </div>
          <p style=""margin:0;color:#a0a0b0;font-size:13px;text-align:center;"">If you didn't create an account, you can safely ignore this email.</p>
        </td></tr>
        <tr><td style=""background:#fdf2f4;padding:20px 40px;text-align:center;border-top:1px solid #fce4ea;"">
          <p style=""margin:0;color:#c0a0a8;font-size:12px;"">© {DateTime.UtcNow.Year} Shopping App · Sent with ❤️</p>
        </td></tr>
      </table>
    </td></tr>
  </table>
</body></html>";

        private static string BuildPasswordResetEmail(string firstName, string code) => $@"
<!DOCTYPE html>
<html lang=""en"">
<head><meta charset=""UTF-8""/><title>Reset Your Password</title></head>
<body style=""margin:0;padding:0;background-color:#fdf2f4;font-family:'Segoe UI',Tahoma,Geneva,Verdana,sans-serif;"">
  <table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background-color:#fdf2f4;padding:40px 0;"">
    <tr><td align=""center"">
      <table width=""520"" cellpadding=""0"" cellspacing=""0"" style=""background:#ffffff;border-radius:16px;overflow:hidden;box-shadow:0 4px 24px rgba(220,53,69,0.10);"">
        <tr><td style=""background:linear-gradient(135deg,#c0392b 0%,#e83e5a 50%,#ff758c 100%);padding:40px 40px 32px;text-align:center;"">
          <div style=""font-size:36px;margin-bottom:8px;"">🔐</div>
          <h1 style=""margin:0;color:#ffffff;font-size:26px;font-weight:700;"">Shopping App</h1>
          <p style=""margin:6px 0 0;color:rgba(255,255,255,0.85);font-size:14px;"">Password Reset Request</p>
        </td></tr>
        <tr><td style=""padding:40px 40px 32px;"">
          <p style=""margin:0 0 8px;color:#6b2737;font-size:15px;font-weight:600;"">Hi {firstName},</p>
          <p style=""margin:0 0 28px;color:#7a7a8a;font-size:15px;line-height:1.6;"">We received a request to reset your password. Enter the code below to proceed.</p>
          <div style=""background:linear-gradient(135deg,#fff0f3,#ffe4ea);border:2px dashed #f4a3b0;border-radius:12px;padding:28px;text-align:center;margin-bottom:28px;"">
            <p style=""margin:0 0 6px;color:#c0526a;font-size:12px;font-weight:600;letter-spacing:1.5px;text-transform:uppercase;"">Your Reset Code</p>
            <p style=""margin:0;color:#d63051;font-size:42px;font-weight:800;letter-spacing:10px;font-family:'Courier New',monospace;"">{code}</p>
          </div>
          <div style=""background:#fff5f7;border-left:4px solid #e83e5a;border-radius:0 8px 8px 0;padding:14px 16px;"">
            <p style=""margin:0;color:#c0526a;font-size:13px;"">⚠️ &nbsp;This code can only be used <strong>once</strong>. Never share it with anyone.</p>
          </div>
        </td></tr>
        <tr><td style=""background:#fdf2f4;padding:20px 40px;text-align:center;border-top:1px solid #fce4ea;"">
          <p style=""margin:0;color:#c0a0a8;font-size:12px;"">© {DateTime.UtcNow.Year} Shopping App · Sent with ❤️</p>
        </td></tr>
      </table>
    </td></tr>
  </table>
</body></html>";

        private string CreateAccessToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Role, user.Role),
                new("firstName", user.FirstName),
                new("lastName", user.LastName),
            };

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}