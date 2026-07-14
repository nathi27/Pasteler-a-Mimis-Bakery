using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ReportesMensuales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.ReportesMensuales.ObtenerReportesMensuales
{
    public interface IObtenerReportesMensualesAD
    {
        List<ReportesMensualesDto> ObtenerReportesMensuales();
    }
}
