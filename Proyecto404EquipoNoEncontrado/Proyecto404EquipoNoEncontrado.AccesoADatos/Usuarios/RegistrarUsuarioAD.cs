using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.RegistrarUsuario;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Usuarios.RegistrarUsuario;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System.Linq;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Usuarios.RegistrarUsuario
{
    public class RegistrarUsuarioAD : IRegistrarUsuarioAD
    {
        private readonly Contexto _contexto;

        public RegistrarUsuarioAD()
        {
            _contexto = new Contexto();
        }

        public int Registrar(UsuarioDto usuario)
        {
            var entidad = new UsuarioEntidad
            {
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

            _contexto.Usuarios.Add(entidad);
            _contexto.SaveChanges();
            return entidad.IdUsuario;
        }

        public bool ExisteIdentificacion(string identificacion)
        {
            return _contexto.Usuarios.Any(u => u.Identificacion == identificacion);
        }
    }
}