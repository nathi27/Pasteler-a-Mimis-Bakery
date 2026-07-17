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

        public int AgregarConfiguracionComercio(ConfiguracionComercioDto configuracionComercioParaGuardar)
        {
            try
            {
                ConfiguracionComercioDto configuracionExistente = _obtenerConfiguracionPorIdComercioAD.ObtenerConfiguracionPorId(configuracionComercioParaGuardar.IdComercio);
                
                if (configuracionExistente != null)
                    throw new Exception("Ya existe una configuración para este comercio.");
                
                configuracionComercioParaGuardar.FechaDeRegistro = _fecha.ObtenerFechaActual();
                configuracionComercioParaGuardar.Estado = ObtenerEstado();
                int cantidadRegistrosAfectados = _agregarConfiguracionComercioAD.AgregarConfiguracionComercio(configuracionComercioParaGuardar);

                string datosJson = JsonConvert.SerializeObject(configuracionComercioParaGuardar);

                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "CFG_COMERCIO",
                    TipoDeEvento = "Registrar",
                    DescripcionDeEvento = "Se registró una configuración de comercio",
                    DatosAnteriores = datosJson,
                    DatosPosteriores = null
                });

                return cantidadRegistrosAfectados;
            }
            catch (Exception ex)
            {
                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "CFG_COMERCIO",
                    TipoDeEvento = "Error",
                    DescripcionDeEvento = ex.Message,
                    StackTrace = "",
                    DatosAnteriores = null,
                    DatosPosteriores = null
                });

                throw new Exception("Error al registrar configuración de comercio: " + ex.Message);
            }


        }

        private bool ObtenerEstado()
        {
            return true;
        }
    }
}
