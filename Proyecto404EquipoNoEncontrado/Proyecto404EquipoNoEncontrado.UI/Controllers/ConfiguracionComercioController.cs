using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ConfiguracionComercio.ListarConfiguracion;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ConfiguracionComercio;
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

        public ConfiguracionComercioController()
        {
            _listarConfiguracionLN = new ListarConfiguracionLN();
        }

        // GET: ConfiguracionComercio/Details/5
        public ActionResult Details(int idComercio)
        {
            ConfiguracionComercioDto configuracionComercio = _listarConfiguracionLN.ObtenerConfiguracionPorId(idComercio);

            if (configuracionComercio == null)
            {
                return View();
            }
            return View(configuracionComercio);
        }

        // GET: ConfiguracionComercio/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ConfiguracionComercio/Create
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
