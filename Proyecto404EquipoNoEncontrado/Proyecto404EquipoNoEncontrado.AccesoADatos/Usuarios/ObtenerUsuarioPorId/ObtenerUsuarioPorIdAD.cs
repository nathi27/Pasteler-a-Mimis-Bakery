using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.ObtenerUsuarioPorId;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ConfiguracionComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Usuarios.ObtenerUsuarioPorId
{
    public class ObtenerUsuarioPorIdAD : IObtenerUsuarioPorIdAD
    {
        private readonly Contexto _contexto;

        public ObtenerUsuarioPorIdAD()
        {
            _contexto = new Contexto();
        }

        public UsuarioDto ObtenerUsuarioPorId(int id)
        {
            UsuarioDto usuarioEnBd = (from usuario in _contexto.Usuarios
                                      where usuario.IdUsuario == id
                                      select new UsuarioDto
                                      {
                                          IdUsuario = usuario.IdUsuario,
                                          IdComercio = usuario.IdComercio,
                                          IdNetUser = usuario.IdNetUser,
                                          Nombres = usuario.Nombres,
                                          PrimerApellido = usuario.PrimerApellido,
                                          SegundoApellido = usuario.SegundoApellido,
                                          Identificacion = usuario.Identificacion,
                                          CorreoElectronico = usuario.CorreoElectronico,
                                          FechaDeRegistro = usuario.FechaDeRegistro,
                                          FechaDeModificacion = usuario.FechaDeModificacion,
                                          Estado = usuario.Estado
                                      }).FirstOrDefault();
            return usuarioEnBd;
        }
    }
}
