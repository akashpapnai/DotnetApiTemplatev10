using DotnetApiTemplatev10.Interfaces.v1;
using DotnetApiTemplatev10.Services.v1;

namespace DotnetApiTemplatev10.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            #region  Version 1.0
            services.AddScoped<IAuthorizedService, AuthorizedService>();
            #endregion

            return services;
        }
    }
}