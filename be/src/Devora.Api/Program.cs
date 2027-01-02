using Devora.Api.ErrorHandling;
using Devora.Api.Extensions;
using Devora.Data;
using Devora.Repositories;
using Devora.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseStructuredLogging();
builder.AddStagingProxy();

// Connection string lấy từ user-secrets / biến môi trường (ConnectionStrings__DevoraDb), không ghi vào appsettings.
// Không chỉ định schema: search_path của tài khoản DB quyết định schema.
builder.Services.AddDbContext<DevoraDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DevoraDb"),
        npgsql => npgsql.UseVector()));

builder.Services.AddRepositories();
builder.Services.AddServices(builder.Configuration);
builder.Services.AddBackgroundJobs(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddApiAuthentication();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<BusinessExceptionHandler>();
builder.Services.AddFrontendCors(builder.Configuration);
builder.Services.AddApiHealthChecks();
builder.Services.AddOpenApi();

var app = builder.Build();

// Apply the proxy headers before logging, redirects and authentication.
app.UseForwardedHeaders();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseCors(CorsExtensions.FrontendPolicy);
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // /openapi/v1.json
}

app.MapApiHealthChecks();
app.MapControllers();
app.UseBackgroundJobs();

app.Run();

// Makes the generated Program class visible to WebApplicationFactory<Program> in the integration tests.
public partial class Program;
