using System.Web.Mvc;

namespace Proyecto404EquipoNoEncontrado.UI.Filters
{
    public class MvcExceptionFilterAttribute : HandleErrorAttribute
    {
        public override void OnException(ExceptionContext filterContext)
        {
            if (!filterContext.ExceptionHandled)
            {
                filterContext.Result = new RedirectResult("~/Error");
                filterContext.ExceptionHandled = true;
            }

            base.OnException(filterContext);
        }
    }
}
