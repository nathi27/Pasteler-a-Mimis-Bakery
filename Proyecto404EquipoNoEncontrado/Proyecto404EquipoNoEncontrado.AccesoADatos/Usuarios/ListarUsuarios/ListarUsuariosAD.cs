using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.ListarUsuarios;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Usuarios.ListarUsuarios
{
    public class ListarUsuariosAD : IListarUsuariosAD
    {
        private readonly Contexto _contexto;

        public ListarUsuariosAD()
        {
            _contexto = new Contexto();
        }

        public List<UsuarioDto> ObtenerUsuarios(int idComercio)
        {
            List<UsuarioDto> usuariosEnBd = (from usuario in _contexto.Usuarios
                                             where usuario.IdComercio == idComercio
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
                                             }).ToList();
            return usuariosEnBd;
        }
    }
}
