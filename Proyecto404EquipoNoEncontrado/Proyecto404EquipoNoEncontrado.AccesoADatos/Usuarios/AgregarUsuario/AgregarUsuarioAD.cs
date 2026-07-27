using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.AgregarUsuario;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Usuarios.AgregarUsuario
{
    public class AgregarUsuarioAD : IAgregarUsuarioAD
    {
        private readonly Contexto _contexto;

        public AgregarUsuarioAD()
        {
            _contexto = new Contexto();
        }

        public ModeloValidacionAgregarUsuarioDto AgregarUsuario(UsuarioDto usuarioParaAgregar)
        {
            UsuarioEntidad usuarioEntidad = ConvertirADominio(usuarioParaAgregar);
            _contexto.Usuarios.Add(usuarioEntidad);
            int registrosAfectados = _contexto.SaveChanges();
            return new ModeloValidacionAgregarUsuarioDto
            {
                EsValido = true,
                MensajeDeValidacion = "Usuario agregado correctamente.",
                CantidadDeDatosAgregados = registrosAfectados,
                Id = usuarioEntidad.IdUsuario
            };
        }

        private UsuarioEntidad ConvertirADominio(UsuarioDto usuarioParaAgregar)
        {
            return new UsuarioEntidad
            {
                IdComercio = usuarioParaAgregar.IdComercio,
                IdNetUser = usuarioParaAgregar.IdNetUser,
                Nombres = usuarioParaAgregar.Nombres,
                PrimerApellido = usuarioParaAgregar.PrimerApellido,
                SegundoApellido = usuarioParaAgregar.SegundoApellido,
                Identificacion = usuarioParaAgregar.Identificacion,
                CorreoElectronico = usuarioParaAgregar.CorreoElectronico,
                FechaDeRegistro = usuarioParaAgregar.FechaDeRegistro,
                FechaDeModificacion = usuarioParaAgregar.FechaDeModificacion,
                Estado = usuarioParaAgregar.Estado
            };
        }
    }
}
