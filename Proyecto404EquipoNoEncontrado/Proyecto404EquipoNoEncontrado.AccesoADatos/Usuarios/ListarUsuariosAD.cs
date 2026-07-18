using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.ListarUsuarios;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System.Collections.Generic;
using System.Linq;

using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.ListarUsuarios;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System.Collections.Generic;
using System.Linq;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Usuarios.ListarUsuarios
{
    public class ListarUsuariosAD : IListarUsuariosAD
    {
        private readonly Contexto _contexto;

        public ListarUsuariosAD()
        {
            _contexto = new Contexto();
        }

        public List<UsuarioDto> Obtener()
        {
            return (from usuario in _contexto.Usuarios
                    join comercio in _contexto.Comercios
                    on usuario.IdComercio equals comercio.IdComercio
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
                        Estado = usuario.Estado,
                        NombreComercio = comercio.Nombre
                    }).ToList();
        }

        public UsuarioDto ObtenerPorId(int id)
        {
            return (from usuario in _contexto.Usuarios
                    join comercio in _contexto.Comercios
                    on usuario.IdComercio equals comercio.IdComercio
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
                        Estado = usuario.Estado,
                        NombreComercio = comercio.Nombre
                    }).FirstOrDefault();
        }
    }
}

