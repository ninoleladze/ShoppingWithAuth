using ShoppingWithAuth.Common;
using ShoppingWithAuth.DTOs.Auth;

namespace ShoppingWithAuth.Services.Auth
{
    public interface IAuthService
    {
        Result<int> Register(RegisterDto req);
        Result<string> Login(LoginDto req);
        Result<string> VerifyEmail(VerifyEmailDto req);

        Result<int> ResendVerification(string email);
        Result<int> ForgotPassword(string email);
        Result<int> ResetPassword(ResetPasswordDto req);

    }
}
