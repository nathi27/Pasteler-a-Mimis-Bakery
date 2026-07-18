using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.EditarUsuario;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System.Linq;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Usuarios.EditarUsuario
{
    public class EditarUsuarioAD : IEditarUsuarioAD
    {
        private readonly Contexto _contexto;

        public EditarUsuarioAD()
        {
            _contexto = new Contexto();
        }

        public int Editar(UsuarioDto usuario)
        {
            var existente = _contexto.Usuarios.Find(usuario.IdUsuario);

            if (existente != null)
            {
                existente.Nombres = usuario.Nombres;
                existente.PrimerApellido = usuario.PrimerApellido;
                existente.SegundoApellido = usuario.SegundoApellido;
                existente.Identificacion = usuario.Identificacion;
                existente.CorreoElectronico = usuario.CorreoElectronico;
                existente.FechaDeModificacion = usuario.FechaDeModificacion;
                existente.Estado = usuario.Estado;

                _contexto.SaveChanges();
                return 1;
            }
            return 0;
        }

        public bool ExisteIdentificacionEnOtroUsuario(string identificacion, int idUsuario)
        {
            return _contexto.Usuarios.Any(u =>
                u.Identificacion == identificacion &&
                u.IdUsuario != idUsuario);
        }
    }
}