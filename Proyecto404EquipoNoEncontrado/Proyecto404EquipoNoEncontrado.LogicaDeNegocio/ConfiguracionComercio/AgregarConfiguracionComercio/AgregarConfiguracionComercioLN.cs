using Newtonsoft.Json;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.ConfiguracionComercio.AgregarConfiguracionComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.ConfiguracionComercio.ObtenerConfiguracionPorIdComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ConfiguracionComercio.AgregarConfiguracionComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.General.Fechas;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ConfiguracionComercio;
using Proyecto404EquipoNoEncontrado.AccesoADatos.ConfiguracionComercio.AgregarConfiguracionComercio;
using Proyecto404EquipoNoEncontrado.AccesoADatos.ConfiguracionComercio.ObtenerConfiguracionPorIdComercio;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.General.Fechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.ConfiguracionComercio.AgregarConfiguracionComercio
{
    public class AgregarConfiguracionComercioLN : IAgregarConfiguracionComercioLN
    {
        private readonly IAgregarConfiguracionComercioAD _agregarConfiguracionComercioAD;
        private readonly IFecha _fecha;
        private readonly IObtenerConfiguracionPorIdComercioAD _obtenerConfiguracionPorIdComercioAD;
        private readonly IRegistrarBitacoraLN _registrarBitacoraLN;

        public AgregarConfiguracionComercioLN()
        {
            _agregarConfiguracionComercioAD = new AgregarConfiguracionComercioAD();
            _fecha = new Fechas();
            _obtenerConfiguracionPorIdComercioAD = new ObtenerConfiguracionPorIdComercioAD();
            _registrarBitacoraLN = new RegistrarBitacoraLN();
        }

        public ModeloResultadoOperacionConfiguracionComercioDto AgregarConfiguracionComercio(ConfiguracionComercioDto configuracionComercioParaGuardar)
        {
            try
            {
                ConfiguracionComercioDto configuracionExistente = _obtenerConfiguracionPorIdComercioAD.ObtenerConfiguracionPorId(configuracionComercioParaGuardar.IdComercio);
                
                if (configuracionExistente != null)
                {
                    return new ModeloResultadoOperacionConfiguracionComercioDto
                    {
                        EsValido = false,
                        MensajeDeValidacion = "Ya existe una configuración para este comercio.",
                        Id = configuracionExistente.IdConfiguracion,
                        RegistrosAfectados = 0
                    };
                }
                
                configuracionComercioParaGuardar.FechaDeRegistro = _fecha.ObtenerFechaActual();
                configuracionComercioParaGuardar.Estado = ObtenerEstado();

                ModeloResultadoOperacionConfiguracionComercioDto validacionAgregarConfiguracionComercio = new ModeloResultadoOperacionConfiguracionComercioDto
                {
                    EsValido = true,
                    MensajeDeValidacion = "Configuración de comercio agregada correctamente.",
                    Id = _agregarConfiguracionComercioAD.AgregarConfiguracionComercio(configuracionComercioParaGuardar),
                    RegistrosAfectados = 1
                };

                configuracionComercioParaGuardar.IdConfiguracion = validacionAgregarConfiguracionComercio.Id;
                string datosJson = JsonConvert.SerializeObject(configuracionComercioParaGuardar);

                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "CFG_COMERCIO",
                    TipoDeEvento = "Registrar",
                    DescripcionDeEvento = "Se registró una configuración de comercio",
                    DatosAnteriores = null,
                    DatosPosteriores = datosJson
                });

                return validacionAgregarConfiguracionComercio;
            }
            catch (Exception ex)
            {
                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "CFG_COMERCIO",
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
            return true;
        }
    }
}
