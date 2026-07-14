using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.ReporteMensual.ObtenerReporteMensual;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ReporteMensual.ObtenerReporteMensual;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ReporteMensual;
using Proyecto404EquipoNoEncontrado.AccesoADatos.ReporteMensual.ObtenerReporteMensual;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.ReporteMensual.ObtenerReporteMensual
{
    public class ObtenerReporteMensualLN : IObtenerReporteMensualLN
    {
        private readonly IObtenerReporteMensualAD _obtenerReportesMensualesAD;

        public ObtenerReporteMensualLN()
        {
            _obtenerReportesMensualesAD = new ObtenerReporteMensualAD();
        }

        public List<ReporteMensualDto> Obtener()
        {
            Log("Obteniendo reportes mensuales...");

            List<ReporteMensualDto> reportes =
                _obtenerReportesMensualesAD.ObtenerReportesMensuales();

            return reportes;
        }

        private void Log(string mensaje)
        {
            Console.WriteLine($"[{nameof(ObtenerReporteMensualLN)}] {mensaje}");
        }
    }
}
