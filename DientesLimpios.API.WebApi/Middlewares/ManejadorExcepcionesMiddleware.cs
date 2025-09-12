using DientesLimpios.Core.Aplicacion.Excepciones;
using DientesLimpios.Core.Dominio.Excepciones;
using System.Net;
using System.Text.Json;

namespace DientesLimpios.API.WebApi.Middlewares
{
    public class ManejadorExcepcionesMiddleware
    {
        private readonly RequestDelegate next;

        public ManejadorExcepcionesMiddleware(RequestDelegate next)
        {
            this.next = next;
        }
        //creamos un metodo invoke para invocar nuestro middleware
        //si la respuesta es exitosa, continua de forma normal
        //pero si no es exitosa

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch(Exception ex)
            {
                await ManejarExcepcion(context, ex);
            }
        }

        //creamos un metodo para manejar las excepciones, si mi codigo da un error 500, que quiero que haga?
        //pues va a manejar los distintos tipos de excepciones que creamos
        private Task ManejarExcepcion(HttpContext context, Exception exception)
        {
            HttpStatusCode httpStatusCode = HttpStatusCode.InternalServerError; //osea si es un error 500
            context.Response.ContentType = "application/json";
            var resultado = string.Empty;

            switch (exception)
            {
                case ExcepcionNoEncontrada:
                    httpStatusCode = HttpStatusCode.NotFound;
                    break;
                case ExcepcionDeValidacion excepcionDeValidacion:
                    httpStatusCode = HttpStatusCode.BadRequest;
                    resultado = JsonSerializer.Serialize(excepcionDeValidacion.ErroresDeValidacion);
                    break;
                case ExcepcionDeReglaDeNegocio excepcionDeReglaDeNegocio:
                    httpStatusCode = HttpStatusCode.BadRequest;
                    resultado = JsonSerializer.Serialize(excepcionDeReglaDeNegocio.Message);
                    break;

            }

            context.Response.StatusCode = (int)httpStatusCode;
            return context.Response.WriteAsync(resultado);
        }
    }

    //es costumbre en ASP.NET Core crear una mini clase como extension para trabajar con la clase del
    //middleware mas facil
    public static class ManejadorExcepcionesMiddlewareExtensions
    {
        public static IApplicationBuilder UseManejadorExcepciones(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ManejadorExcepcionesMiddleware>();
        }
    }
}
