using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.ReportesMensuales.ObtenerReportesMensuales;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ReportesMensuales.ObtenerReportesMensuales;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ReportesMensuales;
using Proyecto404EquipoNoEncontrado.AccesoADatos.ReportesMensuales.ObtenerReportesMensuales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.ReportesMensuales.ObtenerReportesMensuales
{
    public class ObtenerReportesMensualesLN : IObtenerReportesMensualesLN
    {
        private readonly IObtenerReportesMensualesAD _obtenerReportesMensualesAD;

        public ObtenerReportesMensualesLN()
        {
            _obtenerReportesMensualesAD = new ObtenerReportesMensualesAD();
        }

        public List<ReportesMensualesDto> Obtener()
        {
            Log("Obteniendo reportes mensuales...");

            List<ReportesMensualesDto> reportes =
                _obtenerReportesMensualesAD.ObtenerReportesMensuales();

            return reportes;
        }

        private void Log(string mensaje)
        {
            Console.WriteLine($"[{nameof(ObtenerReportesMensualesLN)}] {mensaje}");
        }
    }
}
