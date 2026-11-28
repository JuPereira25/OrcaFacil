using Microsoft.EntityFrameworkCore;
using OrcaFacil.Infrastructure.AppDbContext;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("AppDbContext") ??
    throw new InvalidCastException("Connection string 'AppDbContext' not found.");


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention());
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi


var app = builder.Build();
app.MapControllers();
app.Run();
