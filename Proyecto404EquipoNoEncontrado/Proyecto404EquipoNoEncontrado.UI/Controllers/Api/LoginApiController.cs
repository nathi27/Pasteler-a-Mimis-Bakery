using Microsoft.AspNetCore.Identity.UI.V4.Pages.Account.Internal;
using Proyecto404EquipoNoEncontrado.UI.Helpers;
using Proyecto404EquipoNoEncontrado.UI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
namespace Proyecto404EquipoNoEncontrado.UI.Controllers.Api
{
    public class LoginApiController : ApiController
    {
        ITokenHelper _elToken;

        public LoginApiController()
        {
            _elToken = new TokenHelper();
        }
        public async Task<IHttpActionResult> Post([FromBody] LoginModel elUsuario)
        {
            string token = string.Empty;
            if (elUsuario.usuario == "admin" && elUsuario.contrasena == "password")
            {
                token = _elToken.GenerateToken("1", "admin", new[] { "Admin" });
                return Ok(new { token = token });
            }
            return Unauthorized();
        }
    }
}