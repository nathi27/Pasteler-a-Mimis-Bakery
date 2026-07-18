using Newtonsoft.Json;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.EditarUsuario;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.General.Fechas;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Usuarios.EditarUsuario;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Usuarios.EditarUsuario;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Usuarios.ListarUsuarios;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.General.Fechas;
using System;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Usuarios.EditarUsuario
{
    public class EditarUsuarioLN : IEditarUsuarioLN
    {
        private readonly IEditarUsuarioAD _editarUsuarioAD;
        private readonly IFecha _fecha;
        private readonly IRegistrarBitacoraLN _registrarBitacoraLN;

        public EditarUsuarioLN()
        {
            _editarUsuarioAD = new EditarUsuarioAD();
            _fecha = new Fechas();
            _registrarBitacoraLN = new RegistrarBitacoraLN();
        }

        public int Editar(UsuarioDto usuario)
        {
            try
            {
                if (_editarUsuarioAD.ExisteIdentificacionEnOtroUsuario(usuario.Identificacion, usuario.IdUsuario))
                {
                    throw new Exception("Ya existe otro usuario con esta identificación.");
                }

                if (!IsValidEmail(usuario.CorreoElectronico))
                {
                    throw new Exception("El formato del correo electrónico no es válido.");
                }

                var listarAD = new ListarUsuariosAD();
                var usuarioActual = listarAD.ObtenerPorId(usuario.IdUsuario);
                string datosAntes = JsonConvert.SerializeObject(usuarioActual);

                usuario.FechaDeModificacion = _fecha.ObtenerFechaActual();

                int resultado = _editarUsuarioAD.Editar(usuario);

                string datosDespues = JsonConvert.SerializeObject(usuario);

                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "Usuarios",
                    TipoDeEvento = "Editar",
                    DescripcionDeEvento = "Se editó un usuario",
                    DatosAnteriores = datosAntes,
                    DatosPosteriores = datosDespues
                });

                return resultado;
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

                throw new Exception("Error al editar el usuario: " + ex.Message);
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