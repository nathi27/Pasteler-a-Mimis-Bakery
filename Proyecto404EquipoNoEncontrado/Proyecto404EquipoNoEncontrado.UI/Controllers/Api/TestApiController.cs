using System.Web.Http;

namespace Proyecto404EquipoNoEncontrado.UI.Controllers.Api
{
    [Authorize]
    [RoutePrefix("api/test")]
    public class TestApiController : ApiController
    {
        [HttpGet]
        [Route("ping")]
        public IHttpActionResult Ping()
        {
            return Ok(new
            {
                mensaje = "El Token es válido. API se encuentra funcionando correctamente.",
                usuario = User.Identity?.Name ?? "Usuario no identificado"
            });
        }
    }
}