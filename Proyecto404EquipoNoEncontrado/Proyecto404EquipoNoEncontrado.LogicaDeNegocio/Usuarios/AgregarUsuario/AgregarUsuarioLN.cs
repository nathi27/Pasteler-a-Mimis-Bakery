using Newtonsoft.Json;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.AgregarUsuario;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.ExisteIdentificacionUsuario;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.General.Fechas;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Usuarios.AgregarUsuario;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Usuarios.AgregarUsuario;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Usuarios.ExisteIdentificacionUsuario;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.General.Fechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Usuarios.AgregarUsuario
{
    public class AgregarUsuarioLN : IAgregarUsuarioLN
    {
        private readonly IAgregarUsuarioAD _agregarUsuarioAD;
        private readonly IExisteIdentificacionUsuarioAD _existeIdentificacionUsuarioAD;
        private readonly IFecha _fechas;
        private readonly IRegistrarBitacoraLN _registrarBitacoraLN;

        public AgregarUsuarioLN()
        {
            _agregarUsuarioAD = new AgregarUsuarioAD();
            _existeIdentificacionUsuarioAD = new ExisteIdentificacionUsuarioAD();
            _fechas = new Fechas();
            _registrarBitacoraLN = new RegistrarBitacoraLN();
        }

        public ModeloResultadoOperacionUsuarioDto AgregarUsuario(UsuarioDto usuarioParaAgregar)
        {
            try
            {
                if (_existeIdentificacionUsuarioAD.ExisteIdentificacionUsuario(usuarioParaAgregar.Identificacion))
                {
                    return new ModeloResultadoOperacionUsuarioDto
                    {
                        EsValido = false,
                        MensajeDeValidacion = "La identificación ya existe en el sistema."
                    };
                }

                usuarioParaAgregar.IdNetUser = null;
                usuarioParaAgregar.FechaDeRegistro = _fechas.ObtenerFechaActual();
                usuarioParaAgregar.FechaDeModificacion = null;
                usuarioParaAgregar.Estado = ObtenerEstado();
                usuarioParaAgregar.IdUsuario = _agregarUsuarioAD.AgregarUsuario(usuarioParaAgregar);

                string datosJson = JsonConvert.SerializeObject(usuarioParaAgregar);

                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "Usuarios",
                    TipoDeEvento = "Registrar",
                    DescripcionDeEvento = "Se registró un usuario",
                    DatosAnteriores = null,
                    DatosPosteriores = datosJson
                });

                return new ModeloResultadoOperacionUsuarioDto
                {
                    EsValido = true,
                    MensajeDeValidacion = "Usuario registrado exitosamente.",
                    Id = usuarioParaAgregar.IdUsuario
                };
            }
            catch (Exception ex)
            {
                try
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
                }
                catch
                {
                    // No hacer nada.
                }

                throw new Exception("Error al registrar usuario.", ex);
            }

        }

        public bool ObtenerEstado()
        {
            return true;
        }

    }
}
