using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ReporteMensual.CrearReporteMensual;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ReporteMensual.ObtenerReporteMensual;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ReporteMensual;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.ReporteMensual.CrearReporteMensual;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.ReporteMensual.ObtenerReporteMensual;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Proyecto404EquipoNoEncontrado.UI.Controllers
{
    public class ReporteMensualController : Controller
    {
        private readonly IObtenerReporteMensualLN _obtenerReportesMensualesLN;
        private readonly ICrearReporteMensualLN _crearReportesMensualesLN;

        public ReporteMensualController()
        {
            _obtenerReportesMensualesLN = new ObtenerReporteMensualLN();
            _crearReportesMensualesLN = new CrearReporteMensualLN();
        }

        // GET: ReporteMensual
        public ActionResult Index()
        {
            List<ReporteMensualDto> reportes = _obtenerReportesMensualesLN.Obtener();
            return View(reportes);
        }

        public JsonResult ObtenerReporteMensual()
        {
            List<ReporteMensualDto> reportes = _obtenerReportesMensualesLN.Obtener();
            return Json(reportes, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear()
        {
            try
            {
                int cantidadDeDatosModificados = _crearReportesMensualesLN.Crear();

                if (cantidadDeDatosModificados > 0)
                {
                    TempData["Exito"] = "Los reportes mensuales se generaron correctamente.";
                }
                else
                {
                    TempData["Error"] = "No se generó ningún reporte.";
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Ocurrió un error al generar los reportes: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // GET: ReporteMensual/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ReporteMensual/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ReporteMensual/Create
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

        // GET: ReporteMensual/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ReporteMensual/Edit/5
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

        // GET: ReporteMensual/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ReporteMensual/Delete/5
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
