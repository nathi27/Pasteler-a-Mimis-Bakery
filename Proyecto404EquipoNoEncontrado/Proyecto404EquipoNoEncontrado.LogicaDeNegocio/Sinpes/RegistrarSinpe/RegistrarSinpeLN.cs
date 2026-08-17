using Newtonsoft.Json;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.ObtenerCajaConTelefono;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Sinpes.RegistrarSinpe;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.General.Fechas;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Sinpes.RegistrarSinpe;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Sinpes;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.ObtenerCajaConTelefono;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Sinpes.RegistrarSinpe;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.General.Fechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Sinpes.RegistrarSinpe
{
    public class RegistrarSinpeLN : IRegistrarSinpeLN
    {
        private readonly IRegistrarSinpeAD _registrarSinpeAD;
        private readonly IObtenerCajaConTelefonoAD _obtenerCajaConTelefonoAD;
        private readonly IFecha _fecha;
        private readonly IRegistrarBitacoraLN _registrarBitacoraLN;

        public RegistrarSinpeLN()
        {
            _registrarSinpeAD = new RegistrarSinpeAD();
            _obtenerCajaConTelefonoAD = new ObtenerCajaConTelefonoAD();
            _fecha = new Fechas();
            _registrarBitacoraLN = new RegistrarBitacoraLN();
        }

        public ModeloResultadoOperacionSinpeDto RegistrarSinpe(SinpeDto sinpeParaGuardar)
        {
            try
            {
                CajaDto cajaAsociadaATelefono =
                    _obtenerCajaConTelefonoAD.Obtener(sinpeParaGuardar.TelefonoDestinatario);

                if (cajaAsociadaATelefono == null)
                {
                    return new ModeloResultadoOperacionSinpeDto
                    {
                        EsValido = false,
                        MensajeDeValidacion = "No se encontró una caja asociada al teléfono proporcionado.",
                        Id = 0,
                        RegistrosAfectados = 0
                    };
                }

                if (!cajaAsociadaATelefono.Estado)
                {
                    return new ModeloResultadoOperacionSinpeDto
                    {
                        EsValido = false,
                        MensajeDeValidacion = "La caja asociada al teléfono proporcionado está inactiva.",
                        Id = 0,
                        RegistrosAfectados = 0
                    };
                }

                sinpeParaGuardar.FechaDeRegistro = _fecha.ObtenerFechaActual();
                sinpeParaGuardar.Estado = ObtenerEstado();
                sinpeParaGuardar.NombreDestinatario = cajaAsociadaATelefono.Nombre;

                ModeloResultadoOperacionSinpeDto validacionRegistrarSinpe = new ModeloResultadoOperacionSinpeDto
                {
                    EsValido = true,
                    MensajeDeValidacion = "Registro de SINPE exitoso.",
                    Id = _registrarSinpeAD.RegistrarSinpe(sinpeParaGuardar),
                    RegistrosAfectados = 1
                };

                sinpeParaGuardar.IdSinpe = validacionRegistrarSinpe.Id;
                string datosJson = JsonConvert.SerializeObject(sinpeParaGuardar);

                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "Sinpe",
                    TipoDeEvento = "Registrar",
                    DescripcionDeEvento = "Se registró un pago SINPE",
                    DatosAnteriores = null,
                    DatosPosteriores = datosJson
                });

                return validacionRegistrarSinpe;
            }
            catch (Exception ex)
            {
                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "Sinpe",
                    TipoDeEvento = "Error",
                    DescripcionDeEvento = ex.Message,
                    StackTrace = ex.StackTrace,
                    DatosAnteriores = null,
                    DatosPosteriores = null
                });

                throw;
            }
        }

        private bool ObtenerEstado()
        {
            return false;
        }
    }
}
