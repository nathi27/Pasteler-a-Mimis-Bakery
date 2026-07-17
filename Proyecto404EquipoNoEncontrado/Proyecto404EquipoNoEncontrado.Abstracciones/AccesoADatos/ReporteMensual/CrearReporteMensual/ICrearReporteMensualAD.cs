using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.ReporteMensual.CrearReporteMensual
{
    public interface ICrearReporteMensualAD
    {
        int GenerarReportes(DateTime fechaActual);
    }
}
