using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ReporteMensual;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ReporteMensual.ObtenerReporteMensual
{
    public interface IObtenerReporteMensualLN
    {
        List<ReporteMensualDto> Obtener();
    }
}
