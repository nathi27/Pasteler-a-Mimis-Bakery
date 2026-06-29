using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Sinpes.ObtenerSinpesPorCaja;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Sinpes;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Sinpes.ObtenerSinpesPorCaja;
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

        public SinpesController()
        {
            _obtenerSinpesPorCajaLN = new ObtenerSinpesPorCajaLN();
        }
        // GET: Sinpes
        public ActionResult Index(string telefonoComercio, int idComercio)
        {
            ViewBag.idComercio = idComercio;
            List<SinpeDto> sinpesPorComercio = _obtenerSinpesPorCajaLN.ObtenerSinpesPorCaja(telefonoComercio); 
            return View(sinpesPorComercio);
        }

        // GET: Sinpes/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Sinpes/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Sinpes/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Sinpes/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Sinpes/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Sinpes/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Sinpes/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
