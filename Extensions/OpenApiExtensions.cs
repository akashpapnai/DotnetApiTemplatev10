using System.Reflection;
using Asp.Versioning.ApiExplorer;
using Microsoft.OpenApi;

namespace DotnetApiTemplatev10.Extensions
{
    public static class OpenApiExtensions
    {
        public static IServiceCollection AddOpenApiDocumentation(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen(options =>
            {
                var provider = services
                    .BuildServiceProvider()
                    .GetRequiredService<IApiVersionDescriptionProvider>();

                foreach (var description in provider.ApiVersionDescriptions)
                {
                    options.SwaggerDoc(description.GroupName, new OpenApiInfo
                    {
                        Title = $"QR Kavach {description.GroupName} API",
                        Version = description.ApiVersion.ToString(),
                        Description = description.IsDeprecated
                            ? $"API version {description.GroupName} has been deprecated."
                            : null
                    });

                    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                    options.IncludeXmlComments(xmlPath);
                }
            });

            return services;
        }
    }
}