using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ReportesMensuales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ReportesMensuales.ObtenerReportesMensuales
{
    public interface IObtenerReportesMensualesLN
    {
        List<ReportesMensualesDto> Obtener();
    }
}
