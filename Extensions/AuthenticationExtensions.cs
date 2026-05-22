using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using DotnetApiTemplatev10.Configurations;

namespace DotnetApiTemplatev10.Extensions
{
    public static class AuthenticationExtensions
    {
        public static IServiceCollection AddJwtAuthentication(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var disableHttps = configuration.GetValue<bool>("DisableHttpsMetadata");

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();
            
            services.Configure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                var sp = services.BuildServiceProvider();
                var jwt = sp.GetRequiredService<IOptions<JwtSettings>>().Value;

                options.RequireHttpsMetadata = !disableHttps;
                options.SaveToken = true;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwt.Key)
                    ),
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ClockSkew = TimeSpan.Zero,
                    RoleClaimType = ClaimTypes.Role
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        if (context.Request.Cookies.TryGetValue("AuthToken", out var token)) context.Token = token;
                        return Task.CompletedTask;
                    },
                    OnAuthenticationFailed = context =>
                    {
                        if (context.Exception is SecurityTokenExpiredException)
                        {
                            DeleteToken(context.HttpContext, disableHttps);

                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            context.Response.ContentType = "application/json";

                            return context.Response.WriteAsync(
                                "{\"error\":\"Token expired\"}"
                            );
                        }

                        return Task.CompletedTask;
                    },
                    OnChallenge = context =>
                        {
                            if (!context.Response.HasStarted)
                            {
                                context.HandleResponse();
                                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                                context.Response.ContentType = "application/json";

                                return context.Response.WriteAsync(
                                    "{\"error\":\"Unauthorized\"}"
                                );
                            }

                            return Task.CompletedTask;
                        }
                };
            });

            return services;
        }

        private static void DeleteToken(HttpContext context, bool disableHttps)
        {
            context.Response.Cookies.Append(
                "AuthToken",
                string.Empty,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = !disableHttps,
                    SameSite = SameSiteMode.None,
                    Expires = DateTimeOffset.UtcNow.AddDays(-1)
                });
        }
    }
}