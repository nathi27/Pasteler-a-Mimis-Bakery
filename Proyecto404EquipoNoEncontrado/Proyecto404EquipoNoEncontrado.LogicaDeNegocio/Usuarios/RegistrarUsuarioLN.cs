using Newtonsoft.Json;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.RegistrarUsuario;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.General.Fechas;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Usuarios.RegistrarUsuario;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Usuarios.RegistrarUsuario;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.General.Fechas;
using System;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Usuarios.RegistrarUsuario
{
    public class RegistrarUsuarioLN : IRegistrarUsuarioLN
    {
        private readonly IRegistrarUsuarioAD _registrarUsuarioAD;
        private readonly IFecha _fecha;
        private readonly IRegistrarBitacoraLN _registrarBitacoraLN;

        public RegistrarUsuarioLN()
        {
            _registrarUsuarioAD = new RegistrarUsuarioAD();
            _fecha = new Fechas();
            _registrarBitacoraLN = new RegistrarBitacoraLN();
        }

        public int Registrar(UsuarioDto usuario)
        {
            try
            {
                if (_registrarUsuarioAD.ExisteIdentificacion(usuario.Identificacion))
                {
                    throw new Exception("Ya existe un usuario con esta identificación.");
                }

                if (!IsValidEmail(usuario.CorreoElectronico))
                {
                    throw new Exception("El formato del correo electrónico no es válido.");
                }

                usuario.FechaDeRegistro = _fecha.ObtenerFechaActual();
                usuario.FechaDeModificacion = null;
                usuario.Estado = true;
                usuario.IdNetUser = null; 

                int idUsuario = _registrarUsuarioAD.Registrar(usuario);
                usuario.IdUsuario = idUsuario;

                string datosJson = JsonConvert.SerializeObject(usuario);

                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "Usuarios",
                    TipoDeEvento = "Registrar",
                    DescripcionDeEvento = "Se registró un nuevo usuario",
                    DatosAnteriores = datosJson,
                    DatosPosteriores = null
                });

                return idUsuario;
            }
            catch (Exception ex)
            {
                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "Usuarios",
                    TipoDeEvento = "Error",
                    DescripcionDeEvento = ex.Message,
                    StackTrace = "",
                    DatosAnteriores = null,
                    DatosPosteriores = null
                });

                throw new Exception("Error al registrar el usuario: " + ex.Message);
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}