using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.VerCajasPorComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Comercios.AgregarComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Comercios.ObtenerComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Comercios.AgregarComercios;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Comercios.ObtenerComercios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas.ObtenerCajasPorComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;

namespace Proyecto404EquipoNoEncontrado.UI.Controllers
{
    public class ComerciosController : Controller
    {
        private readonly IObtenerComerciosLN _obtenerComerciosLN;
        private readonly IAgregarComerciosLN _agregarComerciosLN;
        private readonly IObtenerCajasPorComercioLN _obtenerCajasPorComerciosLN;
        

        public ComerciosController()
        {
            _obtenerComerciosLN = new ObtenerComerciosLN();
            _agregarComerciosLN = new AgregarComerciosLN();
            _obtenerCajasPorComerciosLN = new ObtenerCajasPorComercioLN();
        }
//-----------------------------------------------------------------------------------------------------------------//
        // GET: Comercios
        public ActionResult Index()
        {
            List<ComercioDto> comercios = _obtenerComerciosLN.Obtener();
            return View(comercios);
        }
        public JsonResult ObtenerElComercio()
        {
            List<ComercioDto> comercios = _obtenerComerciosLN.Obtener();
            return Json(comercios, JsonRequestBehavior.AllowGet);
        }

        // GET: Comercios/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Comercios/VerCajas
        public ActionResult VerCajas(int idComercio)
        {
            ViewBag.IdComercio = idComercio;
            List<CajaDto> cajas = _obtenerCajasPorComerciosLN.ObtenerLasCajasPorComercio(idComercio);
            return View(cajas);
        }

        // GET: Comercios/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Comercios/Create
        [HttpPost]
        public ActionResult Create(ComercioDto elComercioParaGuardar)
        {
            try
            {
                // TODO: Add insert logic here

                int cantidadDeDatosModificados = _agregarComerciosLN.Agregar(elComercioParaGuardar);
                if (cantidadDeDatosModificados > 0)
                {
                    return RedirectToAction("Index");
                }
                return View(elComercioParaGuardar);
            }
            catch
            {
                return View(elComercioParaGuardar);
            }
        }

        // GET: Comercios/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Comercios/Edit/5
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

        // GET: Comercios/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Comercios/Delete/5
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
