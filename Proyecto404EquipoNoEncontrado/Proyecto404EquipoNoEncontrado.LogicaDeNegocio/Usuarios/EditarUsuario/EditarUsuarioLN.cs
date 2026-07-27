using Newtonsoft.Json;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.EditarUsuario;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.ExisteIdentificacionUsuario;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.General.Fechas;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Usuarios.EditarUsuario;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Usuarios.ObtenerUsuarioPorId;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Usuarios.EditarUsuario;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Usuarios.ExisteIdentificacionUsuario;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.General.Fechas;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Usuarios.ObtenerUsuarioPorId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Usuarios.EditarUsuario
{
    public class EditarUsuarioLN : IEditarUsuarioLN
    {
        private readonly IEditarUsuarioAD _editarUsuarioAD;
        private readonly IObtenerUsuarioPorIdLN _obtenerUsuarioPorIdLN;
        private readonly IExisteIdentificacionUsuarioAD _existeIdentificacionUsuarioAD;
        private readonly IFecha _fechas;
        private readonly IRegistrarBitacoraLN _registrarBitacoraLN;

        public EditarUsuarioLN()
        {
            _editarUsuarioAD = new EditarUsuarioAD();
            _obtenerUsuarioPorIdLN = new ObtenerUsuarioPorIdLN();
            _existeIdentificacionUsuarioAD = new ExisteIdentificacionUsuarioAD();
            _fechas = new Fechas();
            _registrarBitacoraLN = new RegistrarBitacoraLN();
        }

        public ModeloResultadoOperacionUsuarioDto EditarUsuario(UsuarioDto usuarioParaEditar)
        {
            try
            {
                UsuarioDto usuarioEnBd = _obtenerUsuarioPorIdLN.ObtenerUsuarioPorId(usuarioParaEditar.IdUsuario);

                if (usuarioEnBd == null)
                {
                    return new ModeloResultadoOperacionUsuarioDto
                    {
                        EsValido = false,
                        MensajeDeValidacion = "El usuario no existe en la base de datos."
                    };
                }
                if (_existeIdentificacionUsuarioAD.ExisteIdentificacionUsuario(usuarioParaEditar.Identificacion, usuarioParaEditar.IdUsuario))
                {
                    return new ModeloResultadoOperacionUsuarioDto
                    {
                        EsValido = false,
                        MensajeDeValidacion = "La identificación ya está en uso por otro usuario."
                    };
                }

                string datosAntes = JsonConvert.SerializeObject(usuarioEnBd);

                usuarioParaEditar.FechaDeModificacion = _fechas.ObtenerFechaActual();
                int cantidadRegistrosAfectados = _editarUsuarioAD.EditarUsuario(usuarioParaEditar);

                string datosDespues = JsonConvert.SerializeObject(usuarioParaEditar);

                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "Usuarios",
                    TipoDeEvento = "Editar",
                    DescripcionDeEvento = "Se editó un usuario.",
                    DatosAnteriores = datosAntes,
                    DatosPosteriores = datosDespues
                });

                return new ModeloResultadoOperacionUsuarioDto
                {
                    EsValido = true,
                    MensajeDeValidacion = "Usuario editado correctamente.",
                    Id = usuarioParaEditar.IdUsuario,
                    RegistrosAfectados = cantidadRegistrosAfectados
                };
            }
            catch (Exception ex)
            {
                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "Usuarios",
                    TipoDeEvento = "Error",
                    DescripcionDeEvento = ex.Message,
                    StackTrace = ex.StackTrace,
                    DatosAnteriores = null,
                    DatosPosteriores = null
                });

                throw new Exception("Error al editar la configuración de comercio.", ex);
            }
        }
    }
}
