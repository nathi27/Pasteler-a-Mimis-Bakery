using System.Web.Http;
using Microsoft.Owin.Security.OAuth;
using Proyecto404EquipoNoEncontrado.UI.Filters;

namespace Proyecto404EquipoNoEncontrado.UI
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Deshabilitar autenticación por defecto y usar Bearer
            config.SuppressDefaultHostAuthentication();
            config.Filters.Add(new HostAuthenticationFilter("Bearer"));

            config.Filters.Add(new ApiExceptionFilterAttribute());

            // Rutas de Web API
            config.MapHttpAttributeRoutes();
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}