    using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.ObtenerNombreComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ConfiguracionComercio.AgregarConfiguracionComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ConfiguracionComercio.EditarConfiguracionComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ConfiguracionComercio.ObtenerConfiguracionPorIdComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ConfiguracionComercio;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Comercios.ObtenerNombreComercio;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.ConfiguracionComercio.AgregarConfiguracionComercio;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.ConfiguracionComercio.EditarConfiguracionComercio;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.ConfiguracionComercio.ObtenerConfiguracionPorIdComercio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Proyecto404EquipoNoEncontrado.UI.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ConfiguracionComercioController : Controller
    {
        private readonly IObtenerConfiguracionPorIdComercioLN _obtenerConfiguracionPorIdComercioLN;
        private readonly IObtenerNombreComercioAD _obtenerNombreComercioAD;
        private readonly IAgregarConfiguracionComercioLN _agregarConfiguracionComercioLN;
        private readonly IEditarConfiguracionComercioLN _editarConfiguracionComercioLN;

        public ConfiguracionComercioController()
        {
            _obtenerConfiguracionPorIdComercioLN = new ObtenerConfiguracionPorIdComercioLN();
            _obtenerNombreComercioAD = new ObtenerNombreComercioAD();
            _agregarConfiguracionComercioLN = new AgregarConfiguracionComercioLN();
            _editarConfiguracionComercioLN = new EditarConfiguracionComercioLN();
        }

        // GET: ConfiguracionComercio/Details/5
        public ActionResult Details(int idComercio)
        {
            ConfiguracionComercioDto configuracionComercio =
                _obtenerConfiguracionPorIdComercioLN.ObtenerConfiguracionPorId(idComercio);

            if (configuracionComercio == null)
            {
                configuracionComercio = new ConfiguracionComercioDto();
            }

            configuracionComercio.IdComercio = idComercio;
            configuracionComercio.NombreComercio = _obtenerNombreComercioAD.ObtenerNombreComercio(idComercio);

            return View(configuracionComercio);
        }

        // GET: ConfiguracionComercio/Create
        public ActionResult Create(int idComercio, string nombreComercio)
        {
            ConfiguracionComercioDto configuracionComercioDto = new ConfiguracionComercioDto
            {
                IdComercio = idComercio,
                NombreComercio = nombreComercio
            };

            return View(configuracionComercioDto);
        }

        // POST: ConfiguracionComercio/Create
        [HttpPost]
        public ActionResult Create(ConfiguracionComercioDto configuracionComercioParaGuardar)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    ModeloResultadoOperacionConfiguracionComercioDto validacionAgregarConfiguracionComercio = _agregarConfiguracionComercioLN.AgregarConfiguracionComercio(configuracionComercioParaGuardar);

                    if (!validacionAgregarConfiguracionComercio.EsValido)
                    {
                        ModelState.AddModelError("", validacionAgregarConfiguracionComercio.MensajeDeValidacion);
                        return View(configuracionComercioParaGuardar);
                    }
                    return RedirectToAction("Details", new { idComercio = configuracionComercioParaGuardar.IdComercio });
                }
                return View(configuracionComercioParaGuardar);
            }
            catch (Exception elError)
            {
                ModelState.AddModelError("", elError.Message);
                return View(configuracionComercioParaGuardar);
            }
        }

        // GET: ConfiguracionComercio/Edit/5
        public ActionResult Edit(int idComercio)
        {
            ConfiguracionComercioDto configuracionExistente = _obtenerConfiguracionPorIdComercioLN.ObtenerConfiguracionPorId(idComercio);

            configuracionExistente.NombreComercio = _obtenerNombreComercioAD.ObtenerNombreComercio(configuracionExistente.IdComercio);

            return View(configuracionExistente);
        }

        // POST: ConfiguracionComercio/Edit/5
        [HttpPost]
        public ActionResult Edit(ConfiguracionComercioDto configuracionComercioParaEditar)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    ModeloResultadoOperacionConfiguracionComercioDto validacionEditarConfiguracionComercio = _editarConfiguracionComercioLN.Editar(configuracionComercioParaEditar);

                    if (!validacionEditarConfiguracionComercio.EsValido)
                    {
                        ModelState.AddModelError("", validacionEditarConfiguracionComercio.MensajeDeValidacion);
                        return View(configuracionComercioParaEditar);
                    }

                    return RedirectToAction("Details", new { idComercio = configuracionComercioParaEditar.IdComercio });
                }
                return View(configuracionComercioParaEditar);
            }
            catch (Exception elError)
            {
                ModelState.AddModelError("", elError.Message);
                return View(configuracionComercioParaEditar);
            }
        }
    }
}
