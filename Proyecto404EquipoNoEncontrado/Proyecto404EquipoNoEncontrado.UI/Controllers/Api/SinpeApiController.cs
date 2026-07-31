using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Sinpes.RegistrarSinpe;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Sinpes;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Sinpes.RegistrarSinpe;
using System;
using System.Web.Http;

namespace Proyecto404EquipoNoEncontrado.UI.Controllers.Api
{
    [Authorize]
    [RoutePrefix("api/sinpe")]
    public class SinpeApiController : ApiController
    {
        private readonly IRegistrarSinpeLN _registrarSinpeLN;

        public SinpeApiController()
        {
            _registrarSinpeLN = new RegistrarSinpeLN();
        }

      
        [HttpPost]
        [Route("recibir")]
        public IHttpActionResult RecibirSinpe([FromBody] SinpeDto sinpeEntrante)
        {
            try
            {
                if (sinpeEntrante == null)
                {
                    return BadRequest("Los datos del SINPE no pueden estar vacíos.");
                }

                if (string.IsNullOrWhiteSpace(sinpeEntrante.TelefonoDestinatario))
                {
                    return BadRequest("El teléfono destinatario es obligatorio.");
                }

                if (sinpeEntrante.Monto <= 0)
                {
                    return BadRequest("El monto debe ser mayor a cero.");
                }

                int idSinpeRegistrado = _registrarSinpeLN.RegistrarSinpe(sinpeEntrante);

                return Ok(new
                {
                    EsValido = true,
                    Mensaje = "SINPE recibido y registrado exitosamente.",
                    IdSinpe = idSinpeRegistrado
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    EsValido = false,
                    Mensaje = $"Error al recibir el SINPE: {ex.Message}"
                });
            }
        }
    }
}
