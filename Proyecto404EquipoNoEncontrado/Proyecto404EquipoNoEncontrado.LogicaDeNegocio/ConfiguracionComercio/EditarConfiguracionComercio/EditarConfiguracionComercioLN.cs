using Newtonsoft.Json;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.ConfiguracionComercio.EditarConfiguracionComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.ConfiguracionComercio.ObtenerConfiguracionPorIdComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ConfiguracionComercio.EditarConfiguracionComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.General.Fechas;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ConfiguracionComercio;
using Proyecto404EquipoNoEncontrado.AccesoADatos.ConfiguracionComercio.EditarConfiguracionComercio;
using Proyecto404EquipoNoEncontrado.AccesoADatos.ConfiguracionComercio.ObtenerConfiguracionPorIdComercio;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.General.Fechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.ConfiguracionComercio.EditarConfiguracionComercio
{
    public class EditarConfiguracionComercioLN : IEditarConfiguracionComercioLN
    {
        private readonly EditarConfiguracionComercioAD _editarConfiguracionComercioAD;
        private readonly IFecha _fecha;
        private readonly IObtenerConfiguracionPorIdComercioAD _obtenerConfiguracionPorIdComercioAD;
        private readonly IRegistrarBitacoraLN _registrarBitacoraLN;
        public EditarConfiguracionComercioLN()
        {
            _editarConfiguracionComercioAD = new EditarConfiguracionComercioAD();
            _fecha = new Fechas();
            _obtenerConfiguracionPorIdComercioAD = new ObtenerConfiguracionPorIdComercioAD();
            _registrarBitacoraLN = new RegistrarBitacoraLN();
        }

        public int Editar(ConfiguracionComercioDto configuracionComercioParaEditar)
        {
            try
            {
                ConfiguracionComercioDto configuracionActual = _obtenerConfiguracionPorIdComercioAD.ObtenerConfiguracionPorId(configuracionComercioParaEditar.IdComercio);

                if (configuracionActual == null)
                    throw new Exception("La configuración de comercio no existe.");

                string datosAntes = JsonConvert.SerializeObject(configuracionActual);

                configuracionComercioParaEditar.FechaDeModificacion = _fecha.ObtenerFechaActual();

                int cantidadRegistrosAfectados = _editarConfiguracionComercioAD.Editar(configuracionComercioParaEditar);

                string datosDespues = JsonConvert.SerializeObject(configuracionComercioParaEditar);

                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "CFG_COMERCIO",
                    TipoDeEvento = "Editar",
                    DescripcionDeEvento = "Se editó una configuración de comercio",
                    DatosAnteriores = datosAntes,
                    DatosPosteriores = datosDespues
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

                throw new Exception("Error al editar la configuración de comercio.", ex);
            }
        }
    }
}
