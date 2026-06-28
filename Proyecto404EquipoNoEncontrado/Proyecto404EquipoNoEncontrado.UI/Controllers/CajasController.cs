using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.VerCajasPorComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace Proyecto404EquipoNoEncontrado.UI.Controllers
{
    public class CajasController : Controller
    {
        private readonly CajasLN laCapaDeLogicaDeNegocio;
        //private readonly IVerCajasPorComercioLN laCapaDeLogicaDeNegocioParaVerCajas;

        public CajasController()
        {
            laCapaDeLogicaDeNegocio = new CajasLN();
            //laCapaDeLogicaDeNegocioParaVerCajas = new CajasLN();
        }

        public ActionResult VerCajasPorComercio(int idComercio)
        {
            List<CajaDto> elResultadoDeCajas = laCapaDeLogicaDeNegocio.ObtenerLasCajasPorComercio(idComercio);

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
                    laCapaDeLogicaDeNegocio.Agregar(laCajaParaRegistrar);
                    return RedirectToAction("VerCajasPorComercio", new { idComercio = laCajaParaRegistrar.IdComercio });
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
            CajaDto laCajaExistente = laCapaDeLogicaDeNegocio.ObtenerCajaPorId(id);
            return View(laCajaExistente);
        }

        [HttpPost]
        public ActionResult Edit(int id, CajaDto laCajaParaEditar)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    laCapaDeLogicaDeNegocio.Editar(laCajaParaEditar);
                    return RedirectToAction("VerCajasPorComercio", new { idComercio = laCajaParaEditar.IdComercio });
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