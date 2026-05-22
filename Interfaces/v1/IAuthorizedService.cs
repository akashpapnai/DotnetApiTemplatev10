using qr_kawach.Models.Requests;
using QrKawach.Models;
using QrKawach.Models.Requests;
using QrKawach.Models.Responses;

namespace QrKawach.Interfaces.v1
{
    public interface IAuthorizedService
    {
        Task<((string, long, string, long)?, RefreshToken)> GetNewAccessAndRefreshToken(string refToken);
        Task<ProfileDetailsResponse> GetProfileDetails(int userId);
        public Task<string> Login(LoginRequest lr);
        public Task<bool> LogOut(string refToken);
        Task<bool> ProfileUpdate(ProfileUpdateRequest pur, int userId);
        Task<string> SignUp(SignUpRequest sur);
        public Task<(string, long, string, long)?> VerifyOTP(VerifyOTPRequest vr);
    }
}
