using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ReporteMensual;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.ReporteMensual.ObtenerReporteMensual
{
    public interface IObtenerReporteMensualAD
    {
        List<ReporteMensualDto> ObtenerReportesMensuales();
    }
}
