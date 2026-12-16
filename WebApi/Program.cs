using Microsoft.EntityFrameworkCore;
using WebApi.DbContext;

var builder = WebApplication.CreateBuilder(args);
var secretsPath = Path.GetFullPath("../../../FortBilda.secrets.json",
    builder.Environment.ContentRootPath);

builder.Configuration.AddJsonFile(secretsPath, optional: false);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("DefaultConnection was not found.");

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<WebApi.DbContext.MainDbContext>(options =>
    options.UseSqlServer(connectionString));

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
