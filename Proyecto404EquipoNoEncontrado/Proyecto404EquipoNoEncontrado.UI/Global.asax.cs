using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace Proyecto404EquipoNoEncontrado.UI
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            Exception exception = Server.GetLastError();
            // Aquí puedes registrar el error o realizar otras acciones según tus necesidades
            // Por ejemplo, puedes redirigir a una página de error personalizada
            // Interfaz de manejo de error en base de datos
            // guardarEnBaseDeDatos.Error(exception);
            Response.Clear();
            Server.ClearError();
            Response.Redirect("/Error");
        }
    }
}
