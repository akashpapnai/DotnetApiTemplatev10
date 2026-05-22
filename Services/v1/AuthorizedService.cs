using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using DotnetApiTemplatev10.Models.Exceptions;
using DotnetApiTemplatev10.Models.Requests;
using DotnetApiTemplatev10.Context;
using DotnetApiTemplatev10.Interfaces.v1;
using DotnetApiTemplatev10.Models;
using DotnetApiTemplatev10.Models.Responses;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using DotnetApiTemplatev10.Configurations;

namespace DotnetApiTemplatev10.Services.v1
{
    public class AuthorizedService(DatabaseContext dbContext, IOptions<JwtSettings> jwtOptions) : IAuthorizedService
    {
        private readonly JwtSettings _jwt = jwtOptions.Value;
        private const int OtpExpiryInMinutes = 10;

        private static string GenerateRefreshToken
        {
            get
            {
                var randomBytes = new byte[64];
                using var rng = RandomNumberGenerator.Create();
                rng.GetBytes(randomBytes);
                return Convert.ToBase64String(randomBytes);
            }
        }

        private async Task<RefreshToken> SaveRefreshToken(int id)
        {
            var refreshTokenExpiry = Convert.ToInt32(_jwt.RefreshTokenExpirationInDays);

            RefreshToken tokenRecord = new()
            {
                Token = GenerateRefreshToken,
                CreatedBy = id,
                Expires = DateTime.UtcNow.AddDays(refreshTokenExpiry),
                CreatedOn = DateTime.UtcNow
            };

            dbContext.RefreshToken.Add(tokenRecord);
            await dbContext.SaveChangesAsync();

            return tokenRecord;
        }
        private async Task<(string, long, string, long)> GenerateToken(bool createRefreshToken, LoginMaster lm)
        {
            RefreshToken? refreshToken = null;

            if (createRefreshToken)
            {
                refreshToken = await SaveRefreshToken(lm.ID ?? 0);
            }

            var tokenValidityMinutes = Convert.ToInt32(_jwt.ExpirationInMinutes);
            var tokenExpiryTimeStamp = DateTime.UtcNow.AddMinutes(tokenValidityMinutes);

            var roleName = (await dbContext.RoleMaster.FirstOrDefaultAsync(x => x.ID == lm.RoleId))?.RoleName ?? "";

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(
                [
                    new Claim(JwtRegisteredClaimNames.Name, lm.UserName ?? ""),
                    new Claim("UserId", (lm.ID ?? 0).ToString()),
                    new Claim(ClaimTypes.Role, roleName),
                    new Claim("roleId", (lm.RoleId ?? 0).ToString())
                ]),
                Expires = tokenExpiryTimeStamp,
                Issuer = _jwt.Issuer,
                Audience = _jwt.Audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_jwt.Key)), SecurityAlgorithms.HmacSha512Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var accesstoken = tokenHandler.WriteToken(securityToken);

            (string, long, string, long) lrm = (accesstoken ?? "", tokenExpiryTimeStamp.GetTimestamp() ?? 0, refreshToken?.Token ?? "", refreshToken?.Expires.GetTimestamp() ?? 0);
            return lrm;
        }
        private async Task<LoginMaster> GetUserByMobileNumber(string mobileNumber)
        {
            LoginMaster ulm = await (from user in dbContext.LoginMaster
                                     where user.MobileNumber == mobileNumber && user.IsActive == true
                                     select user).FirstOrDefaultAsync() ?? throw new AppException("User Not Found");
            return ulm;
        }

        public async Task<string> Login(LoginRequest lr)
        {
            LoginMaster ulm = await GetUserByMobileNumber(lr.MobileNumber);
            ulm.VerificationGuid = 4.GenerateOTP();
            ulm.ExpiryTime = DateTime.UtcNow.AddMinutes(OtpExpiryInMinutes);
            dbContext.Update(ulm);
            await dbContext.SaveChangesAsync();
            return ulm.VerificationGuid;
        }
        public async Task<bool> LogOut(string refToken)
        {
            var token = await dbContext.RefreshToken.FirstOrDefaultAsync(r => r.Token == refToken);

            if (token == null) throw new AppException("Not Found");

            token.Revoked = DateTime.UtcNow;
            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<(string, long, string, long)?> VerifyOTP(VerifyOTPRequest vr)
        {
            LoginMaster ulm = await GetUserByMobileNumber(vr.MobileNumber);
            if (ulm.VerificationGuid == vr.OTP && ulm.ExpiryTime > DateTime.UtcNow)
            {
                ulm.VerificationGuid = null;
                ulm.ExpiryTime = null;
                dbContext.Update(ulm);
                await dbContext.SaveChangesAsync();
                return await GenerateToken(true, ulm);
            }
            return null;
        }

        public async Task<((string, long, string, long)?, RefreshToken)> GetNewAccessAndRefreshToken(string refToken)
        {
            var refreshToken = await dbContext.RefreshToken.AsNoTracking().FirstOrDefaultAsync(rt => rt.Token == refToken);
            if (refreshToken == null || refreshToken.Expires < DateTime.UtcNow || refreshToken.Revoked != null) throw new AppException("Invalid refresh token");

            var user = await dbContext.LoginMaster.FindAsync(refreshToken.CreatedBy) ?? throw new AppException("User not found");
            var newAccessToken = await GenerateToken(false, user);

            await dbContext.SaveChangesAsync();
            return (newAccessToken, refreshToken);
        }

        public async Task<ProfileDetailsResponse> GetProfileDetails(int userId)
        {
            var pdr =
            from user in dbContext.LoginMaster
            join country in dbContext.CountryMaster on user.CountryId equals country.id into countryJoin
            from country in countryJoin.DefaultIfEmpty()
            join state in dbContext.StateMaster on user.StateId equals state.id into stateJoin
            from state in stateJoin.DefaultIfEmpty()
            join city in dbContext.CityMaster on user.CityId equals city.id into cityJoin
            from city in cityJoin.DefaultIfEmpty()
            where user.ID == userId
            join gender in dbContext.GenderMaster on user.Gender equals gender.Id into genderJoin
            from gender in genderJoin.DefaultIfEmpty()
            select new ProfileDetailsResponse
            {
                UserId = userId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                MobileNumber = user.MobileNumber,
                Address = user.Address,
                CountryId = user.CountryId,
                CountryName = country.name,
                StateId = user.StateId,
                StateName = state.name,
                CityId = user.CityId,
                CityName = city.name,
                PinCode = user.PinCode,
                GenderId = user.Gender,
                GenderName = gender.GenderName
            };
            return await pdr.FirstOrDefaultAsync() ?? throw new AppException("User Not Found");
        }

        public async Task<bool> ProfileUpdate(ProfileUpdateRequest pur, int userId)
        {
            var user = await dbContext.LoginMaster.FindAsync(userId) ?? throw new AppException("User Not Found");

            if (!(pur.Email ?? "").IsValidEmail())
            {
                throw new AppException("Invalid email format");
            }
            if (!(pur.MobileNumber ?? "").IsValidMobileNumber())
            {
                throw new AppException("Invalid mobile number format (Use Country Code with a + sign, e.g. +919876543210)");
            }

            await dbContext.LoginMaster.AnyAsync(x => x.Email == pur.Email && x.ID != userId).ContinueWith(t =>
            {
                if (t.Result) throw new AppException("Email already in use");
            });

            await dbContext.LoginMaster.AnyAsync(x => x.MobileNumber == pur.MobileNumber && x.ID != userId).ContinueWith(t =>
           {
               if (t.Result) throw new AppException("Mobile number already in use");
           });

            await dbContext.CountryMaster.AnyAsync(x => x.id == pur.CountryId).ContinueWith(t =>
            {
                if (!t.Result) throw new AppException("Country not found");
            });

            await dbContext.StateMaster.AnyAsync(x => x.id == pur.StateId).ContinueWith(t =>
            {
                if (!t.Result) throw new AppException("State not found");
            });

            await dbContext.CityMaster.AnyAsync(x => x.id == pur.CityId).ContinueWith(t =>
            {
                if (!t.Result) throw new AppException("City not found");
            });

            await dbContext.GenderMaster.AnyAsync(x => x.Id == pur.GenderId).ContinueWith(t =>
            {
                if (!t.Result) throw new AppException("Gender not found");
            });

            user.FirstName = pur.FirstName;
            user.MiddleName = pur.MiddleName;
            user.LastName = pur.LastName;
            user.Email = pur.Email;
            user.MobileNumber = pur.MobileNumber;
            user.Address = pur.Address;
            user.CountryId = pur.CountryId;
            user.StateId = pur.StateId;
            user.CityId = pur.CityId;
            user.PinCode = pur.PinCode;
            user.Gender = pur.GenderId;
            dbContext.Update(user);
            return await dbContext.SaveChangesAsync().ContinueWith(t => true);
        }

        public Task<string> SignUp(SignUpRequest sur)
        {
            return Task.Run(async () =>
            {
                if (!(sur.Email ?? "").IsValidEmail())
                {
                    throw new AppException("Invalid email format");
                }

                if (string.IsNullOrEmpty(sur.MobileNumber)) throw new AppException("Mobile number is required");

                if (!sur.MobileNumber.IsValidMobileNumber())
                {
                    throw new AppException("Invalid mobile number format (Use Country Code with a + sign, e.g. +919876543210)");
                }

                await dbContext.LoginMaster.AnyAsync(x => x.Email == sur.Email).ContinueWith(t =>
                {
                    if (t.Result) throw new AppException("Email already in use");
                });

                await dbContext.LoginMaster.AnyAsync(x => x.MobileNumber == sur.MobileNumber).ContinueWith(t =>
               {
                   if (t.Result) throw new AppException("Mobile number already in use");
               });

                if (sur.CountryId != 0)
                {
                    await dbContext.CountryMaster.AnyAsync(x => x.id == sur.CountryId).ContinueWith(t =>
                    {
                        if (!t.Result) throw new Exception("Country not found");
                    });
                }

                if (sur.StateId != 0)
                {
                    await dbContext.StateMaster.AnyAsync(x => x.id == sur.StateId).ContinueWith(t =>
                    {
                        if (!t.Result) throw new AppException("State not found");
                    });
                }

                if (sur.CityId != 0)
                {
                    await dbContext.CityMaster.AnyAsync(x => x.id == sur.CityId).ContinueWith(t =>
                    {
                        if (!t.Result) throw new AppException("City not found");
                    });
                }

                if (sur.GenderId != 0)
                {
                    await dbContext.GenderMaster.AnyAsync(x => x.Id == sur.GenderId).ContinueWith(t =>
                    {
                        if (!t.Result) throw new AppException("Gender not found");
                    });
                }

                LoginMaster newUser = new()
                {
                    FirstName = sur.FirstName,
                    MiddleName = sur.MiddleName,
                    LastName = sur.LastName,
                    Email = sur.Email,
                    UserName = sur.UserName,
                    MobileNumber = sur.MobileNumber,
                    Address = sur.Address,
                    CountryId = sur.CountryId,
                    StateId = sur.StateId,
                    CityId = sur.CityId,
                    PinCode = sur.PinCode,
                    Gender = sur.GenderId,
                    IsActive = true,
                    RoleId = 2,
                    CreateDate = DateTime.UtcNow
                };
                dbContext.LoginMaster.Add(newUser);
                await dbContext.SaveChangesAsync();
                return await Login(new LoginRequest { MobileNumber = sur.MobileNumber });
            });
        }
    }
}
