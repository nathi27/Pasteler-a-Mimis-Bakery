using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.ReportesMensuales.CrearReportesMensuales;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.General.Fechas;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ReportesMensuales.CrearReportesMensuales;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using Proyecto404EquipoNoEncontrado.AccesoADatos.ReportesMensuales.CrearReportesMensuales;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.General.Fechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.ReportesMensuales.CrearReportesMensuales
{
    public class CrearReportesMensualesLN : ICrearReportesMensualesLN
    {
        private readonly ICrearReportesMensualesAD _crearReportesMensualesAD;
        private readonly IFecha _fechas;
        private readonly IRegistrarBitacoraLN _registrarBitacoraLN;

        public CrearReportesMensualesLN()
        {
            _crearReportesMensualesAD = new CrearReportesMensualesAD();
            _fechas = new Fechas();
            _registrarBitacoraLN = new RegistrarBitacoraLN();
        }

        public int Crear()
        {
            try
            {
                int cantidadDeDatosAfectados = _crearReportesMensualesAD.Crear();

                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "ReportesMensuales",
                    TipoDeEvento = "Registrar",
                    DescripcionDeEvento = "Se generaron los reportes mensuales.",
                    DatosAnteriores = null,
                    DatosPosteriores = null
                });

                return cantidadDeDatosAfectados;
            }
            catch (Exception ex)
            {
                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "ReportesMensuales",
                    TipoDeEvento = "Error",
                    DescripcionDeEvento = ex.Message,
                    StackTrace = ex.StackTrace,
                    DatosAnteriores = null,
                    DatosPosteriores = null
                });

                throw;
            }
        }
    }
}
