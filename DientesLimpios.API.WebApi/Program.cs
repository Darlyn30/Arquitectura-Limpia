using DientesLimpios.API.WebApi.Middlewares;
using DientesLimpios.Core.Aplicacion;
using DientesLimpios.Infraestructura.Persistencia;
using DientesLimpios.Infraestructura.Correos;
using DientesLimpios.API.WebApi.Jobs;
using DientesLimpios.Infraestructura.Identidad;
using DientesLimpios.Infraestructura.Identidad.Modelos;
using Microsoft.AspNetCore.Mvc.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(opciones =>
{
    opciones.Filters.Add(new AuthorizeFilter("esadmin"));
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//traer servicios
builder.Services.AgregarServiciosDeAplicacion();
builder.Services.AgregarServiciosDePersistencia();
builder.Services.AgregarServiciosDeCorreos();
builder.Services.AgregarServiciosDeIdentidad();

//incluir el job
builder.Services.AddHostedService<RecordatorioCitasJob>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapIdentityApi<Usuario>();

app.UseManejadorExcepciones(); //solo con esto ya tenemos toda la logica de nuestro middleware

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
