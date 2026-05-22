using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DotnetApiTemplatev10.Models.Requests;
using DotnetApiTemplatev10.Interfaces.v1;
using DotnetApiTemplatev10.Models.Responses;

namespace DotnetApiTemplatev10.Controllers.v1
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize]
    public class AuthorizationController(IAuthorizedService authorizedService) : ControllerBase
    {

        #region Private Methods
        private CookieOptions GetCookieOptions(long epochDateAndTime)
        {
            var isHttps = HttpContext.Request.IsHttps;

            return new CookieOptions
            {
                HttpOnly = true,
                Secure = isHttps,
                SameSite = isHttps ? SameSiteMode.None : SameSiteMode.Lax,
                // Domain = "localhost", 
                Expires = DateTimeOffset.FromUnixTimeMilliseconds(epochDateAndTime)
            };
        }

        private async Task SetRefreshAndAccessToken()
        {
            var refToken = Request.Cookies["RefToken"] ?? throw new Exception("Token Not Found");

            var accAndRefToken = await authorizedService.GetNewAccessAndRefreshToken(refToken);

            if (accAndRefToken.Item1 == null) throw new Exception("Something went wrong");
            Response.Cookies.Append("AuthToken", accAndRefToken.Item1.Value.Item1, GetCookieOptions(accAndRefToken.Item1.Value.Item2));
        }

        #endregion

        /// <summary>
        /// Generates OTP
        /// </summary>
        /// <param name="lr">Mobile Number</param>
        /// <returns>JOTP</returns>
        /// <response code="200">Login successful</response>
        /// <response code="400">User Not Found</response>
        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest lr)
        {
            var otp = await authorizedService.Login(lr);
            return Ok(new
            {
                Authorized = true,
                OTP = otp
            });
        }
        [AllowAnonymous]
        [HttpPost("SignUp")]
        public async Task<IActionResult> SignUp([FromBody] SignUpRequest sur)
        {
            var otp = await authorizedService.SignUp(sur);
            return Ok(new
            {
                Authorized = true,
                sur.MobileNumber,
                OTP = otp
            });
        }
        /// <summary>
        /// Verifies Generated OTP
        /// </summary>
        /// <returns>Creates Auth Token and Refresh Token once OTP is verified</returns>
        /// <response code="200">Login successful</response>
        /// <response code="400">User Not Found</response>
        [AllowAnonymous]
        [HttpPost("VerifyOTP")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOTPRequest vr)
        {
            var chkUser = await authorizedService.VerifyOTP(vr);
            if (chkUser != null)
            {
                Response.Cookies.Append("AuthToken", chkUser.Value.Item1, GetCookieOptions(chkUser.Value.Item2));
                Response.Cookies.Append("RefToken", chkUser.Value.Item3, GetCookieOptions(chkUser.Value.Item4));

                return Ok(new
                {
                    Authorized = true
                });
            }
            else
            {
                return Unauthorized("OTP Expired".Serialize());
            }
        }
        /// <summary>
        /// Generate Auth Token if Expired
        /// </summary>
        /// <returns></returns>
        /// <response code="200"></response>
        [AllowAnonymous]
        [Tags("🔴 Auth - Critical")]
        [HttpPost("RefreshToken")]
        public async Task<IActionResult> RefreshToken()
        {
            await SetRefreshAndAccessToken();
            return Ok();
        }
        /// <summary>
        /// LogOut already logged-in user
        /// </summary>
        /// <response code="200">Logout successful</response>
        [HttpPost("LogOut")]
        public async Task<IActionResult> LogOut()
        {
            string refToken = Request.Cookies["RefToken"] ?? throw new Exception("Token Not Found");
            bool logout = await authorizedService.LogOut(refToken);
            if (logout)
            {
                Response.Cookies.Append("AuthToken", string.Empty, GetCookieOptions(0));
                Response.Cookies.Append("RefToken", string.Empty, GetCookieOptions(0));
                return Ok("Logged out successfully".Serialize());
            }
            return BadRequest("Couldn't Log Out. Something went wrong".Serialize());
        }
        [HttpGet("GetProfileDetails")]
        public async Task<IActionResult> GetProfileDetails()
        {
            int userId = Convert.ToInt32(HttpContext.User.FindFirst("UserId")?.Value ?? "0");
            if (userId == 0) return Unauthorized("User Not Found".Serialize());

            ProfileDetailsResponse profileDetails = await authorizedService.GetProfileDetails(userId);
            return Ok(profileDetails);
        }
        [HttpPut("ProfileUpdate")]
        public async Task<IActionResult> ProfileUpdate([FromBody] ProfileUpdateRequest pur)
        {
            int userId = Convert.ToInt32(HttpContext.User.FindFirst("UserId")?.Value ?? "0");
            if (userId == 0) return Unauthorized("User Not Found".Serialize());

            bool isUpdated = await authorizedService.ProfileUpdate(pur, userId);
            if (isUpdated)
            {
                return Ok("Profile Updated Successfully".Serialize());
            }
            else
            {
                return BadRequest("Couldn't update profile. Something went wrong".Serialize());
            }
        }
    }
}
