using Microsoft.AspNet.Identity;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Usuarios.ObtenerIdComercioPorIdNetUser;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Usuarios.ObtenerIdComercioPorIdNetUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Proyecto404EquipoNoEncontrado.UI.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IObtenerIdComercioPorIdNetUserLN _obtenerIdComercioPorIdNetUserLN;

        public HomeController()
        {
            _obtenerIdComercioPorIdNetUserLN = new ObtenerIdComercioPorIdNetUserLN();
        }
        public ActionResult Index()
        {
            if (User.IsInRole("Cajero"))
            {
                string idNetUser = User.Identity.GetUserId();

                int idComercio = _obtenerIdComercioPorIdNetUserLN.ObtenerIdComercio(idNetUser);

                ViewBag.IdComercio = idComercio;
            }
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}