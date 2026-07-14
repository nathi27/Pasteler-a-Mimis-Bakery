using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ReportesMensuales.CrearReportesMensuales;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ReportesMensuales.ObtenerReportesMensuales;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ReportesMensuales;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.ReportesMensuales.CrearReportesMensuales;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.ReportesMensuales.ObtenerReportesMensuales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Proyecto404EquipoNoEncontrado.UI.Controllers
{
    public class ReportesMensualesController : Controller
    {
        private readonly IObtenerReportesMensualesLN _obtenerReportesMensualesLN;
        private readonly ICrearReportesMensualesLN _crearReportesMensualesLN;

        public ReportesMensualesController()
        {
            _obtenerReportesMensualesLN = new ObtenerReportesMensualesLN();
            _crearReportesMensualesLN = new CrearReportesMensualesLN();
        }

        // GET: ReportesMensuales
        public ActionResult Index()
        {
            List<ReportesMensualesDto> reportes = _obtenerReportesMensualesLN.Obtener();
            return View(reportes);
        }

        public JsonResult ObtenerReportesMensuales()
        {
            List<ReportesMensualesDto> reportes = _obtenerReportesMensualesLN.Obtener();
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
    }
}
