using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.ObtenerUsuarioPorCorreo;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Usuarios.ObtenerUsuarioPorCorreo
{
    public class ObtenerUsuarioPorCorreoAD : IObtenerUsuarioPorCorreoAD
    {
        public UsuarioDto ObtenerPorCorreo(string correo)
        {
            using (var contexto = new Contexto())
            {
                var usuario = contexto.Usuarios
                    .FirstOrDefault(u => u.CorreoElectronico == correo);

                if (usuario == null)
                    return null;

                return new UsuarioDto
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
                };
            }
        }
    }
}