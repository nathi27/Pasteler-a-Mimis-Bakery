using System;
using System.Net;
using System.Net.Http;
using System.Web.Http.Filters;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.General.Fechas;

namespace Proyecto404EquipoNoEncontrado.UI.Filters
{
    public class ApiExceptionFilterAttribute : ExceptionFilterAttribute
    {
        private readonly IRegistrarBitacoraLN _registrarBitacoraLN;

        public ApiExceptionFilterAttribute()
        {
            _registrarBitacoraLN = new RegistrarBitacoraLN();
        }

        public override void OnException(HttpActionExecutedContext context)
        {
            if (context.Exception != null)
            {
                try
                {
                    _registrarBitacoraLN.Registrar(new BitacoraDto
                    {
                        TablaDeEvento = "API",
                        TipoDeEvento = "Error",
                        DescripcionDeEvento = $"Error en API: {context.Exception.Message}",
                        StackTrace = context.Exception.StackTrace ?? "Sin stack trace",
                        DatosAnteriores = null,
                        DatosPosteriores = null
                    });
                }
                catch
                {
                    // Si falla el registro en bitácora, no interrumpe la respuesta (Sigue funcionando la bitacora)
                }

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