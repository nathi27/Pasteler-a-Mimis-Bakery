using Proyecto404EquipoNoEncontrado.UI.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace Proyecto404EquipoNoEncontrado.UI
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Registrar filtro global de excepciones
            config.Filters.Add(new ApiExceptionFilterAttribute());

            // Web API configuration and services

            // Web API routes
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}
