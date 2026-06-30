using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Sinpes.ObtenerSinpesPorCaja;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Sinpes.RegistrarSinpe;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Sinpes;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.ObtenerCajaConTelefono;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Sinpes.ObtenerSinpesPorCaja;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Sinpes.RegistrarSinpe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Proyecto404EquipoNoEncontrado.UI.Controllers
{
    public class SinpesController : Controller
    {
        private readonly IObtenerSinpesPorCajaLN _obtenerSinpesPorCajaLN;
        private readonly IRegistrarSinpeLN _registrarSinpeLN;

        public SinpesController()
        {
            _obtenerSinpesPorCajaLN = new ObtenerSinpesPorCajaLN();
            _registrarSinpeLN = new RegistrarSinpeLN();
        }
        // GET: Sinpes
        public ActionResult Index(string telefonoComercio, int idComercio)
        {
            ViewBag.idComercio = idComercio;
            List<SinpeDto> sinpesPorComercio = _obtenerSinpesPorCajaLN.ObtenerSinpesPorCaja(telefonoComercio); 
            return View(sinpesPorComercio);
        }

        // GET: Sinpes/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Sinpes/Create
        [HttpPost]
        public ActionResult Create(SinpeDto sinpeParaGuardar)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _registrarSinpeLN.RegistrarSinpe(sinpeParaGuardar);
                    return RedirectToAction("Create");
                }
                return View(sinpeParaGuardar);
            }
            catch (Exception elError)
            {
                ViewBag.Error = elError.Message;
                return View(sinpeParaGuardar);
            }
        }

        public JsonResult ObtenerPorTelefono(string telefono)
        {
            var caja = new ObtenerCajaConTelefonoAD().Obtener(telefono);

            if (caja == null)
            {
                return Json(null, JsonRequestBehavior.AllowGet);
            }

            return Json(new { nombre = caja.Nombre }, JsonRequestBehavior.AllowGet);
        }

    }
}
