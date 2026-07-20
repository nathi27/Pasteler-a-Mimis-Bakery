using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Usuarios.ListarUsuarios;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Usuarios.RegistrarUsuario;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Usuarios.EditarUsuario;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Usuarios.ListarUsuarios;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Usuarios.RegistrarUsuario;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Usuarios.EditarUsuario;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace Proyecto404EquipoNoEncontrado.UI.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly IListarUsuariosLN _listarUsuariosLN;
        private readonly IRegistrarUsuarioLN _registrarUsuarioLN;
        private readonly IEditarUsuarioLN _editarUsuarioLN;

        public UsuariosController()
        {
            _listarUsuariosLN = new ListarUsuariosLN();
            _registrarUsuarioLN = new RegistrarUsuarioLN();
            _editarUsuarioLN = new EditarUsuarioLN();
        }

        public ActionResult Index()
        {
            try
            {
                List<UsuarioDto> usuarios = _listarUsuariosLN.Obtener();
                return View(usuarios);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Ocurrió un error al cargar los usuarios: " + ex.Message;
                return View(new List<UsuarioDto>());
            }
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(UsuarioDto usuario)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _registrarUsuarioLN.Registrar(usuario);
                    TempData["Exito"] = "Usuario registrado correctamente.";
                    return RedirectToAction("Index");
                }
                return View(usuario);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(usuario);
            }
        }

        public ActionResult Edit(int id)
        {
            try
            {
                UsuarioDto usuario = _listarUsuariosLN.ObtenerPorId(id);

                if (usuario == null)
                {
                    TempData["Error"] = "El usuario no existe.";
                    return RedirectToAction("Index");
                }

                return View(usuario);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Ocurrió un error al cargar el usuario: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(UsuarioDto usuario)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _editarUsuarioLN.Editar(usuario);
                    TempData["Exito"] = "Usuario actualizado correctamente.";
                    return RedirectToAction("Index");
                }
                return View(usuario);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(usuario);
            }
        }
    }
}