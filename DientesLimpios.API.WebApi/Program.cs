using DientesLimpios.API.WebApi.Middlewares;
using DientesLimpios.Core.Aplicacion;
using DientesLimpios.Infraestructura.Persistencia;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//traer servicios
builder.Services.AgregarServiciosDeAplicacion();
builder.Services.AgregarServiciosDePersistencia();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseManejadorExcepciones(); //solo con esto ya tenemos toda la logica de nuestro middleware

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
