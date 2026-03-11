using UsandoVerbosHTTP.Services;
using UsandoVerbosHTTP.Services.Impl;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

//Injeção de dependencia
// Registrando no container 
builder.Services.AddScoped<IPersonSevices, PersonServicesImpl>();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
