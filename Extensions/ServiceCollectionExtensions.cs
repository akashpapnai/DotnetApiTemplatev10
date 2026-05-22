using QrKawach.Interfaces.v1;
using QrKawach.Services.v1;

namespace qr_kawach.Extensions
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