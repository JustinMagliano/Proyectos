namespace DientesLimpios.API.Utilidades
{
    public static class HttpContextExtensions
    {
        public static void InsertarPaginacionEnCabecera(this HttpContext httpContext, int cantidadTotalregistro) 
        {
            httpContext.Response.Headers.Append("cantidad-registro-total", cantidadTotalregistro.ToString());
        }
    }
}
