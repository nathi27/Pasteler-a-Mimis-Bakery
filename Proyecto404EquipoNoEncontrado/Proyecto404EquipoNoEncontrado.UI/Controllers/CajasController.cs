using Newtonsoft.Json;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.RegistrarCajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.EditarCajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.ObtenerCajaPorId;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.RegistrarCajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.VerCajasPorComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.EditarCajas;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.RegistrarCajas;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas.EditarCajas;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas.ObtenerCajaPorId;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas.ObtenerCajasPorComercio;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas.RegistrarCajas;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace Proyecto404EquipoNoEncontrado.UI.Controllers
{
    [Authorize(Roles = "Administrador,Cajero")]
    public class CajasController : Controller
    {

        private readonly IObtenerCajasPorComercioLN _obtenerCajasPorComercioLN;
        private readonly IRegistrarCajasLN _registrarCajasLN;
        private readonly IEditarCajasLN _editarCajasLN;
        private readonly IObtenerCajaPorIdLN _obtenerCajaPorId;

        public CajasController()
        {
            _obtenerCajasPorComercioLN = new ObtenerCajasPorComercioLN();
            _registrarCajasLN = new RegistrarCajasLN();
            _editarCajasLN = new EditarCajasLN();
            _obtenerCajaPorId = new ObtenerCajaPorIdLN();
        }

        public ActionResult Index(int idComercio)
        {
            ViewBag.idComercio = idComercio;
            List<CajaDto> elResultadoDeCajas = _obtenerCajasPorComercioLN.ObtenerLasCajasPorComercio(idComercio);
            return View(elResultadoDeCajas);
        }

        public ActionResult Create(int idComercio)
        {
            CajaDto laNuevaCaja = new CajaDto
            {
                IdComercio = idComercio
            };
            return View(laNuevaCaja);
        }

        [HttpPost]
        public ActionResult Create(CajaDto laCajaParaRegistrar)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    ModeloResultadoOperacionCajaDto validacionRegistrarCaja = _registrarCajasLN.Agregar(laCajaParaRegistrar);

                    if (!validacionRegistrarCaja.EsValido)
                    {
                        ViewBag.Error = validacionRegistrarCaja.MensajeDeValidacion;
                        return View(laCajaParaRegistrar);
                    }

                    return RedirectToAction("Index", new { idComercio = laCajaParaRegistrar.IdComercio });
                }
                return View(laCajaParaRegistrar);
            }
            catch (Exception elError)
            {
                ViewBag.Error = elError.Message;
                return View(laCajaParaRegistrar);
            }
        }

        public ActionResult Edit(int id)
        {
            CajaDto laCajaExistente = _obtenerCajaPorId.ObtenerCajaPorId(id);
            return View(laCajaExistente);
        }

        [HttpPost]
        public ActionResult Edit(CajaDto laCajaParaEditar)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    ModeloResultadoOperacionCajaDto validacionEditarCaja = _editarCajasLN.Editar(laCajaParaEditar);

                    if (!validacionEditarCaja.EsValido)
                    {
                        ViewBag.Error = validacionEditarCaja.MensajeDeValidacion;
                        return View(laCajaParaEditar);
                    }

                    return RedirectToAction("Index", new { idComercio = laCajaParaEditar.IdComercio });
                }
                return View(laCajaParaEditar);
            }
            catch (Exception elError)
            {
                ViewBag.Error = elError.Message;
                return View(laCajaParaEditar);
            }
        }
    }
}