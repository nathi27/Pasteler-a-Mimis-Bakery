using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Web.Http;
using System.Configuration;
using Microsoft.IdentityModel.Tokens;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ConfiguracionComercio.ObtenerConfiguracionPorIdComercio;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.ConfiguracionComercio.ObtenerConfiguracionPorIdComercio;

namespace Proyecto404EquipoNoEncontrado.UI.Controllers.Api
{
    public class TokenApiController : ApiController
    {
        private readonly IObtenerConfiguracionPorIdComercioLN _configLN;

        public TokenApiController()
        {
            _configLN = new ObtenerConfiguracionPorIdComercioLN();
        }

        [HttpPost]
        [AllowAnonymous] // Este endpoint es público para obtener el token
        public IHttpActionResult GenerarToken([FromBody] SolicitudToken model)
        {
            if (model == null || model.IdComercio <= 0)
                return Unauthorized();

            // Verificar que el comercio existe y su configuración es Externa o Ambas
            var config = _configLN.ObtenerConfiguracionPorId(model.IdComercio);
            if (config == null)
                return Unauthorized();

            // Suponiendo que TipoConfiguracion: 1=Interna, 2=Externa, 3=Ambas
            if (config.TipoConfiguracion != 2 && config.TipoConfiguracion != 3)
                return Unauthorized();

            // Generar JWT usando las mismas claves que en Startup.Auth
            var issuer = ConfigurationManager.AppSettings["JwtIssuer"];
            var audience = ConfigurationManager.AppSettings["JwtAudience"];
            var secret = ConfigurationManager.AppSettings["JwtSecret"];

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var signingCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, model.IdComercio.ToString()),
                new Claim("IdComercio", model.IdComercio.ToString()),
                new Claim(ClaimTypes.Role, "API_User")
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: signingCredentials
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return Ok(new { Token = tokenString });
        }
    }

    public class SolicitudToken
    {
        public int IdComercio { get; set; }
    }
}