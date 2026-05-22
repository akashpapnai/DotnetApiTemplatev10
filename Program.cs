global using DotnetApiTemplatev10.Extensions;
using Asp.Versioning;
using Serilog;
using Asp.Versioning.ApiExplorer;
using Microsoft.EntityFrameworkCore;
using DotnetApiTemplatev10.Context;
using DotnetApiTemplatev10.Middlewares;
using DotnetApiTemplatev10.Filters;
using DotnetApiTemplatev10.Configurations;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
}).AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

builder.Services.AddOpenApiDocumentation();
builder.Services.AddExceptionHandler<GlobalExceptionHandling>();
builder.Services.AddProblemDetails();

builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("Jwt")
);

builder.Host.UseSerilog();

builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ApiResponseFilter>();
}).AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
});

string CorsName = "AllowAll";

builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsName, builder =>
    {
        builder
            .SetIsOriginAllowed(origin =>
            {
                return true;
            })
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

builder.Services.AddDbContext<DatabaseContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgresKawachDB"), o => o.UseVector());
});

builder.Services.AddLogging();
builder.Services.AddMemoryCache();

builder.Services.AddApplicationServices(builder.Configuration);

builder.Services.AddOpenApi();

var app = builder.Build();

// using (var scope = app.Services.CreateScope())
// {
//     var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
//     db.Database.Migrate();
// }

var logDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Logs");
if(Directory.Exists(logDirectory)) 
{
    Directory.CreateDirectory(logDirectory);
}

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", 
    rollingInterval: app.Environment.IsDevelopment() ? RollingInterval.Minute : RollingInterval.Day,
    retainedFileCountLimit: 7,
    rollOnFileSizeLimit: true,
    fileSizeLimitBytes: 10 * 1024 * 1024)
    .CreateLogger();

app.UseExceptionHandler(_ => { });
app.UseMiddleware<RequestTimingMiddleware>();

//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();

    foreach (var description in provider.ApiVersionDescriptions)
    {
        options.SwaggerEndpoint(
            $"/swagger/{description.GroupName}/swagger.json",
            $"QR Kavach API {description.GroupName.ToUpper()}"
        );
    }

    options.RoutePrefix = "swagger";
});
//}
app.UseHttpsRedirection();

app.UseCors(CorsName);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();