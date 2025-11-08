using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Threading.Tasks;

namespace Infrastructure.Middlewares
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext); // Pasar al siguiente middleware
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(httpContext, ex); // Manejar la excepción
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // Configurar el tipo de contenido de la respuesta
            context.Response.ContentType = "application/json";

            // Por defecto, devolvemos un código de error 500 (Internal Server Error)
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            // Preparar el mensaje de error
            var response = new
            {
                StatusCode = context.Response.StatusCode,
                Message = "Ha ocurrido un error inesperado en el servidor.",
                Detailed = exception.Message // Puedes cambiar esto para dar más detalles si es necesario.
            };

            // Serializar el error a JSON y escribirlo en la respuesta
            return context.Response.WriteAsync(JsonConvert.SerializeObject(response));
        }
    }
}
