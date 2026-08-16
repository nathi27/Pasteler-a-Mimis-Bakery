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
        private readonly IRegistrarBitacoraLN _registrarBitacoraLN;

        public CajasController()
        {
            _obtenerCajasPorComercioLN = new ObtenerCajasPorComercioLN();
            _registrarCajasLN = new RegistrarCajasLN();
            _editarCajasLN = new EditarCajasLN();
            _obtenerCajaPorId = new ObtenerCajaPorIdLN();
            _registrarBitacoraLN = new RegistrarBitacoraLN();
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
                    _registrarCajasLN.Agregar(laCajaParaRegistrar);

                    _registrarBitacoraLN.Registrar(new BitacoraDto
                    {
                        TablaDeEvento = "CAJAS",
                        TipoDeEvento = "Registrar",
                        DescripcionDeEvento = $"Se registró nueva caja: {laCajaParaRegistrar.Nombre}",
                        StackTrace = "",
                        DatosPosteriores = JsonConvert.SerializeObject(laCajaParaRegistrar)
                    });

                    return RedirectToAction("Index", new { idComercio = laCajaParaRegistrar.IdComercio });
                }
                return View(laCajaParaRegistrar);
            }
            catch (Exception elError)
            {
                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "CAJAS",
                    TipoDeEvento = "Error",
                    DescripcionDeEvento = $"Error al registrar caja: {elError.Message}",
                    StackTrace = elError.ToString()
                });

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
        public ActionResult Edit(int id, CajaDto laCajaParaEditar)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    CajaDto laCajaAnterior = _obtenerCajaPorId.ObtenerCajaPorId(id);

                    _editarCajasLN.Editar(laCajaParaEditar);

                    _registrarBitacoraLN.Registrar(new BitacoraDto
                    {
                        TablaDeEvento = "CAJAS",
                        TipoDeEvento = "Editar",
                        DescripcionDeEvento = $"Se editó la caja: {laCajaParaEditar.Nombre}",
                        StackTrace = "",
                        DatosAnteriores = JsonConvert.SerializeObject(laCajaAnterior),
                        DatosPosteriores = JsonConvert.SerializeObject(laCajaParaEditar)
                    });

                    return RedirectToAction("Index", new { idComercio = laCajaParaEditar.IdComercio });
                }
                return View(laCajaParaEditar);
            }
            catch (Exception elError)
            {
                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "CAJAS",
                    TipoDeEvento = "Error",
                    DescripcionDeEvento = $"Error al editar caja: {elError.Message}",
                    StackTrace = elError.ToString()
                });

                ViewBag.Error = elError.Message;
                return View(laCajaParaEditar);
            }
        }
    }
}