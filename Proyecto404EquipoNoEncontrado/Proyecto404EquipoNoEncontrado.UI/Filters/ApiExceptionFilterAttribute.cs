using System;
using System.Net;
using System.Net.Http;
using System.Web.Http.Filters;

namespace Proyecto404EquipoNoEncontrado.UI.Filters
{
    public class ApiExceptionFilterAttribute : ExceptionFilterAttribute
    {
        public override void OnException(HttpActionExecutedContext context)
        {
            if (context.Exception != null)
            {
                var response = new
                {
                    EsValido = false,
                    Mensaje = "Ha ocurrido un error inesperado en el servidor. Por favor, intente nuevamente más tarde.",
                    Detalle = context.Exception.Message
                };

                context.Response = context.Request.CreateResponse(
                    HttpStatusCode.InternalServerError,
                    response
                );
            }

            base.OnException(context);
        }
    }
}
