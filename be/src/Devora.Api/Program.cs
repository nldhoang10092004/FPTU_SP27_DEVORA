using Devora.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Connection string lấy từ user-secrets / biến môi trường (ConnectionStrings__DevoraDb), không ghi vào appsettings.
// Không chỉ định schema: search_path của tài khoản DB quyết định schema.
builder.Services.AddDbContext<DevoraDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DevoraDb"),
        npgsql => npgsql.UseVector()));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
