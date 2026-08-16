using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Sinpes.RegistrarSinpe;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Sinpes.ObtenerSinpesPorCaja;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Sinpes.SincronizarSinpe;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Sinpes;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Sinpes.RegistrarSinpe;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Sinpes.ObtenerSinpesPorCaja;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Sinpes.SincronizarSinpe;
using Proyecto404EquipoNoEncontrado.UI.Filters;
using Proyecto404EquipoNoEncontrado.UI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace Proyecto404EquipoNoEncontrado.UI.Controllers.Api
{
    [RoutePrefix("api/sinpe")]
    [ApiExceptionFilter] 
    public class SinpeApiController : ApiController
    {
        private readonly IRegistrarSinpeLN _registrarSinpeLN;
        private readonly IObtenerSinpesPorCajaLN _obtenerSinpesPorCajaLN;
        private readonly ISincronizarSinpeLN _sincronizarSinpeLN;

        public SinpeApiController()
        {
            _registrarSinpeLN = new RegistrarSinpeLN();
            _obtenerSinpesPorCajaLN = new ObtenerSinpesPorCajaLN();
            _sincronizarSinpeLN = new SincronizarSinpeLN();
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

        [HttpGet]
        [Route("consultar/{telefono}")]
        public IHttpActionResult ConsultarSinpe(string telefono)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(telefono))
                {
                    return Ok(ApiResponse<List<SinpeConsultaDto>>.Failure(
                        "El número de teléfono es requerido."
                    ));
                }

                var sinpes = _obtenerSinpesPorCajaLN.ObtenerSinpesPorCaja(telefono);

                var resultado = sinpes.Select(s => new SinpeConsultaDto
                {
                    IdSinpe = s.IdSinpe,
                    TelefonoOrigen = s.TelefonoOrigen,
                    NombreOrigen = s.NombreOrigen,
                    TelefonoDestinatario = s.TelefonoDestinatario,
                    NombreDestinatario = s.NombreDestinatario,
                    Monto = s.Monto,
                    Descripcion = s.Descripcion,
                    Fecha = s.FechaDeRegistro,
                    Estado = s.Estado 
                }).ToList();

                return Ok(ApiResponse<List<SinpeConsultaDto>>.Success(
                    resultado,
                    resultado.Count > 0
                        ? $"Se encontraron {resultado.Count} SINPEs."
                        : "No se encontraron SINPEs para este teléfono."
                ));
            }
            catch (Exception ex)
            {
                return Ok(ApiResponse<List<SinpeConsultaDto>>.Failure(
                    $"Error al consultar SINPEs: {ex.Message}"
                ));
            }
        }

        [HttpPost]
        [Route("sincronizar")]
        public IHttpActionResult SincronizarSinpe([FromBody] SincronizarSinpeRequest request)
        {
            try
            {
                if (request == null || request.IdSinpe <= 0)
                {
                    return Ok(ApiResponse<object>.Failure(
                        "El ID del SINPE es requerido y debe ser mayor a cero."
                    ));
                }

                int registrosAfectados = _sincronizarSinpeLN.Sincronizar(request.IdSinpe);

                if (registrosAfectados <= 0)
                {
                    return Ok(ApiResponse<object>.Failure(
                        "El SINPE no existe o ya se encuentra sincronizado."
                    ));
                }

                return Ok(ApiResponse<object>.Success(
                    null,
                    $"SINPE #{request.IdSinpe} sincronizado exitosamente."
                ));
            }
            catch (Exception ex)
            {
                return Ok(ApiResponse<object>.Failure(
                    $"Error al sincronizar SINPE: {ex.Message}"
                ));
            }
        }
    }
}