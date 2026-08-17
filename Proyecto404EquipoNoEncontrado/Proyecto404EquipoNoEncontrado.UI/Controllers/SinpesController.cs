using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Sinpes.ObtenerSinpesPorCaja;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Sinpes.RegistrarSinpe;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Sinpes.SincronizarSinpe;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Sinpes;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.ObtenerCajaConTelefono;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Sinpes.ObtenerSinpesPorCaja;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Sinpes.RegistrarSinpe;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Sinpes.SincronizarSinpe;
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
        private readonly ISincronizarSinpeLN _sincronizarSinpeLN;

        public SinpesController()
        {
            _obtenerSinpesPorCajaLN = new ObtenerSinpesPorCajaLN();
            _registrarSinpeLN = new RegistrarSinpeLN();
            _sincronizarSinpeLN = new SincronizarSinpeLN();
        }

        [Authorize(Roles = "Administrador, Cajero")]
        // GET: Sinpes
        public ActionResult Index(string telefonoComercio, int idComercio)
        {
            ViewBag.idComercio = idComercio;
            ViewBag.telefonoComercio = telefonoComercio;
            List<SinpeDto> sinpesPorComercio = _obtenerSinpesPorCajaLN.ObtenerSinpesPorCaja(telefonoComercio);
            return View(sinpesPorComercio);
        }
        [Authorize(Roles = "Administrador")]
        // GET: Sinpes/Create
        public ActionResult Create()
        {
            return View();
        }
        [Authorize(Roles = "Administrador")]
        // POST: Sinpes/Create
        [HttpPost]
        public ActionResult Create(SinpeDto sinpeParaGuardar)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    ModeloResultadoOperacionSinpeDto validacionRegistrarSinpe = _registrarSinpeLN.RegistrarSinpe(sinpeParaGuardar);

                    if (!validacionRegistrarSinpe.EsValido)
                    {
                        ViewBag.Error = validacionRegistrarSinpe.MensajeDeValidacion;
                        return View(sinpeParaGuardar);
                    }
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
        [Authorize(Roles = "Administrador, Cajero")]
        public ActionResult Sincronizar(int idSinpe, string telefonoComercio, int idComercio)
        {
            try
            {
                _sincronizarSinpeLN.Sincronizar(idSinpe);
                TempData["Exito"] = "El SINPE se sincronizó correctamente.";
            }
            catch (Exception elError)
            {
                TempData["Error"] = elError.Message;
            }

            return RedirectToAction("Index", new { telefonoComercio, idComercio });
        }
    }
}
