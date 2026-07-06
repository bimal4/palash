using PalashEnterprise.Application.DependencyInjection;
using PalashEnterprise.Infrastructure.DependencyInjection;
using PalashEnterprise.Persistence.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddOpenApi();

builder.Services.AddApplication();

builder.Services.AddPersistence();

builder.Services.AddInfrastructure();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Serves the files saved by FileStorageService, e.g.
// https://localhost:7042/images/suppliers/{file}.jpg
// Requires a wwwroot folder to exist under PalashEnterprise.API.
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();