using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.ObtenerNombreComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ConfiguracionComercio.AgregarConfiguracionComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ConfiguracionComercio.ListarConfiguracion;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ConfiguracionComercio;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Comercios.ObtenerNombreComercio;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.ConfiguracionComercio.AgregarConfiguracionComercio;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.ConfiguracionComercio.ListarConfiguracion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Proyecto404EquipoNoEncontrado.UI.Controllers
{
    public class ConfiguracionComercioController : Controller
    {
        private readonly IListarConfiguracionLN _listarConfiguracionLN;
        private readonly IObtenerNombreComercioAD _obtenerNombreComercioAD;
        private readonly IAgregarConfiguracionComercioLN _agregarConfiguracionComercioLN;

        public ConfiguracionComercioController()
        {
            _listarConfiguracionLN = new ListarConfiguracionLN();
            _obtenerNombreComercioAD = new ObtenerNombreComercioAD();
            _agregarConfiguracionComercioLN = new AgregarConfiguracionComercioLN();
        }

        // GET: ConfiguracionComercio/Details/5
        public ActionResult Details(int idComercio)
        {
            ConfiguracionComercioDto configuracionComercio = _listarConfiguracionLN.ObtenerConfiguracionPorId(idComercio);

            if (configuracionComercio == null)
            {
                ViewBag.NombreComercio = _obtenerNombreComercioAD.ObtenerNombreComercio(idComercio);
                ViewBag.IdComercio = idComercio;
                return View();
            }
            return View(configuracionComercio);
        }

        // GET: ConfiguracionComercio/Create
        public ActionResult Create(int idComercio, string nombreComercio)
        {
            ConfiguracionComercioDto modelo = new ConfiguracionComercioDto
            {
                IdComercio = idComercio
            };

            ViewBag.NombreComercio = nombreComercio;

            return View(modelo);
        }

        // POST: ConfiguracionComercio/Create
        [HttpPost]
        public ActionResult Create(ConfiguracionComercioDto configuracionComercioParaGuardar)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _agregarConfiguracionComercioLN.AgregarConfiguracionComercio(configuracionComercioParaGuardar);
                    return RedirectToAction("Details", new { idComercio = configuracionComercioParaGuardar.IdComercio });
                }
                return View(configuracionComercioParaGuardar);
            }
            catch (Exception elError)
            {
                ViewBag.Error = elError.Message;
                return View(configuracionComercioParaGuardar);
            }
        }

        // GET: ConfiguracionComercio/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ConfiguracionComercio/Edit/5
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

        // GET: ConfiguracionComercio/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ConfiguracionComercio/Delete/5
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
