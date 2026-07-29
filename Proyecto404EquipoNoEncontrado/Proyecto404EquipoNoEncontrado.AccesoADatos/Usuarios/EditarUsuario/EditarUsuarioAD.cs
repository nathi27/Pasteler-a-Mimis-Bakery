using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.EditarUsuario;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Usuarios.EditarUsuario
{
    public class EditarUsuarioAD : IEditarUsuarioAD
    {
        private readonly Contexto _contexto;

        public EditarUsuarioAD()
        {
            _contexto = new Contexto();
        }

        public int EditarUsuario(UsuarioDto usuarioParaEditar)
        {
            UsuarioEntidad usuarioExistente = _contexto.Usuarios.Where(u => u.IdUsuario == usuarioParaEditar.IdUsuario).FirstOrDefault();

            if (usuarioExistente != null)
            {
                usuarioExistente.IdNetUser = usuarioParaEditar.IdNetUser;
                usuarioExistente.Nombres = usuarioParaEditar.Nombres;
                usuarioExistente.PrimerApellido = usuarioParaEditar.PrimerApellido;
                usuarioExistente.SegundoApellido = usuarioParaEditar.SegundoApellido;
                usuarioExistente.Identificacion = usuarioParaEditar.Identificacion;
                usuarioExistente.CorreoElectronico = usuarioParaEditar.CorreoElectronico;
                usuarioExistente.FechaDeModificacion = usuarioParaEditar.FechaDeModificacion;
                usuarioExistente.Estado = usuarioParaEditar.Estado;
                int registrosAfectados = _contexto.SaveChanges();
                return registrosAfectados;
            }
            else 
            { 
                return 0; 
            }
        }
    }
}
