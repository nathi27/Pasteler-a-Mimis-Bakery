using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.VerCajasPorComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Comercios.AgregarComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Comercios.DetallesComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Comercios.EditarComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Comercios.ObtenerComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Comercios.AgregarComercios;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Comercios.DetallesComercios;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Comercios.EditarComercios;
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
        
        private readonly IVerCajasPorComercioLN _verCajasPorComerciosLN;
        private readonly IEditarComerciosLN _editarComerciosLN;
        private readonly IDetallesComerciosLN _detallesComerciosLN;

        public ComerciosController()
        {
            _obtenerComerciosLN = new ObtenerComerciosLN();
            _agregarComerciosLN = new AgregarComerciosLN();
            _obtenerCajasPorComerciosLN = new ObtenerCajasPorComercioLN();
            _verCajasPorComerciosLN = new CajasLN();
            _editarComerciosLN = new EditarComerciosLN();
            _detallesComerciosLN = new DetallesComerciosLN();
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
            try
            {
                ComercioDto elComercio = _detallesComerciosLN.ObtenerPorId(id);

                if (elComercio == null)
                {
                    TempData["Error"] = "El comercio no existe, por favor seleccione otro.";
                    return RedirectToAction("Index");
                }

                return View(elComercio);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Ocurrió un error al cargar los detalles: " + ex.Message;
                return RedirectToAction("Index");
            }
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
                    TempData["Exito"] = "El comercio se ha registrado correctamente.";
                    return RedirectToAction("Index");
                }
                return View(elComercioParaGuardar);
            }
            catch
            {
                TempData["Error"] = "Ocurrió un error al registrar el comercio.";
                return View(elComercioParaGuardar);
            }
        }

        // GET: Comercios/Edit/5
        public ActionResult Edit(int id)
        {
            try
            {
                ComercioDto elComercio = _editarComerciosLN.ObtenerPorId(id);

                if (elComercio == null)
                {
                    TempData["Error"] = "El comercio no existe, por favor ingrese el comercio de nuevo.";
                    return RedirectToAction("Index");
                }

                ComercioEditDTO comercioParaEditar = new ComercioEditDTO
                {
                    IdComercio = elComercio.IdComercio,
                    Nombre = elComercio.Nombre,
                    TipoDeComercio = elComercio.TipoDeComercio,
                    Telefono = elComercio.Telefono,
                    CorreoElectronico = elComercio.CorreoElectronico,
                    Direccion = elComercio.Direccion,
                    Estado = elComercio.Estado
                };

                return View(comercioParaEditar);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Ocurrió un error al cargar el comercio: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // POST: Comercios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ComercioEditDTO comercioParaEditar)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _editarComerciosLN.Editar(comercioParaEditar);
                    TempData["Exito"] = "Comercio actualizado correctamente.";
                    return RedirectToAction("Index");
                }

                return View(comercioParaEditar);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(comercioParaEditar);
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
