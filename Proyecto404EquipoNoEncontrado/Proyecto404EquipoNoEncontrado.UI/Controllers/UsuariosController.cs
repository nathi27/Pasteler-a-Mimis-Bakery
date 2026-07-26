using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Comercios.ObtenerNombreComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Usuarios.AgregarUsuario;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Usuarios.ListarUsuarios;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Comercios.ObtenerNombreComercio;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Usuarios.AgregarUsuario;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Usuarios.ListarUsuarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Proyecto404EquipoNoEncontrado.UI.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly IListarUsuariosLN _listarUsuariosLN;
        private readonly IObtenerNombreComercioLN _obtenerNombreComercioLN;
        private readonly IAgregarUsuarioLN _agregarUsuarioLN;

        public UsuariosController()
        {
            _listarUsuariosLN = new ListarUsuariosLN();
            _obtenerNombreComercioLN = new ObtenerNombreComercioLN();
            _agregarUsuarioLN = new AgregarUsuarioLN();
        }
        // GET: Usuarios
        public ActionResult Index(int idComercio)
        {
            List<UsuarioDto> usuarios = _listarUsuariosLN.ObtenerUsuarios(idComercio);

            if (usuarios.Count == 0)
            {
                ViewBag.Mensaje = "No se encontraron usuarios para este comercio.";
                ViewBag.IdComercio = idComercio;
            }

            ViewBag.NombreComercio = _obtenerNombreComercioLN.ObtenerNombreComercio(idComercio);

            return View(usuarios);
        }

        // GET: Usuarios/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Usuarios/Create
        public ActionResult Create(int idComercio, string nombreComercio)
        {
            ViewBag.NombreComercio = nombreComercio;

            UsuarioDto usuario = new UsuarioDto
            {
                IdComercio = idComercio
            };
            return View(usuario);
        }

        // POST: Usuarios/Create
        [HttpPost]
        public ActionResult Create(UsuarioDto usuarioParaGuardar)
        {
            ModeloValidacionAgregarUsuarioDto resultadoValidacion = _agregarUsuarioLN.AgregarUsuario(usuarioParaGuardar);
            if (resultadoValidacion.EsValido == true)
            {
                return RedirectToAction("Index", new { idComercio = usuarioParaGuardar.IdComercio });
            }
            else
            {
                ViewBag.NombreComercio = _obtenerNombreComercioLN.ObtenerNombreComercio(usuarioParaGuardar.IdComercio);
                ViewBag.MensajeError = resultadoValidacion.MensajeDeValidacion;
                return View(usuarioParaGuardar);
            }
        }

        // GET: Usuarios/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Usuarios/Edit/5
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

        // GET: Usuarios/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Usuarios/Delete/5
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
