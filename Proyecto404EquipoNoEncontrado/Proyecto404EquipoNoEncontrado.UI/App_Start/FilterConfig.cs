using Proyecto404EquipoNoEncontrado.UI.Filters;
using System.Web;
using System.Web.Mvc;

namespace Proyecto404EquipoNoEncontrado.UI
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new MvcExceptionFilterAttribute());
        }
    }
}
