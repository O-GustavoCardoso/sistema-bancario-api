using CrudBancoApi.Models.Exceptions;
using Microsoft.AspNetCore.Http;
namespace CrudBancoApi.Models.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch(Exception ex) {
                {
                    context.Response.StatusCode = ex switch
                    {
                        SaldoInsuficienteException => 400,
                        ArgumentException => 400,
                        RecursoNaoEncontradoException => 404,
                        _ => 500
                    };
                    context.Response.ContentType = "text/plain";
                    await context.Response.WriteAsync(ex.Message);
                }
            }
        }
    }
}

