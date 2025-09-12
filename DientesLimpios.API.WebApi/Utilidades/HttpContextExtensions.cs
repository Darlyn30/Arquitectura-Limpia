namespace DientesLimpios.API.WebApi.Utilidades
{
    public static class HttpContextExtensions
    {
        public static void InsertarPaginacionEnCabecera(this HttpContext httpcontext, int cantidadTotalRegistros) 
        {
            httpcontext.Response.Headers.Append("cantidad-total-registros", cantidadTotalRegistros.ToString());
        }
    }
}
