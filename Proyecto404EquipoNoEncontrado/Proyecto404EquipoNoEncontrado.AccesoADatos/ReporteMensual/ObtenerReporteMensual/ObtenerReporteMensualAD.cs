using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.ReporteMensual.ObtenerReporteMensual;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ReporteMensual;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.ReporteMensual.ObtenerReporteMensual
{
    public class ObtenerReporteMensualAD : IObtenerReporteMensualAD
    {
        private readonly Contexto elContexto;

        public ObtenerReporteMensualAD()
        {
            elContexto = new Contexto();
        }

        public List<ReporteMensualDto> ObtenerReportesMensuales()
        {
            List<ReporteMensualDto> losReportesEnBaseDeDatos =
                (from elReporte in elContexto.ReporteMensual
                 join elComercio in elContexto.Comercios
                 on elReporte.IdComercio equals elComercio.IdComercio

                 select new ReporteMensualDto
                 {
                     IdReporte = elReporte.IdReporte,
                     IdComercio = elReporte.IdComercio,
                     NombreComercio = elComercio.Nombre,
                     CantidadDeCajas = elReporte.CantidadDeCajas,
                     MontoTotalRecaudado = elReporte.MontoTotalRecaudado,
                     CantidadDeSINPES = elReporte.CantidadDeSINPES,
                     MontoTotalComision = elReporte.MontoTotalComision,
                     FechaDelReporte = elReporte.FechaDelReporte

                 }).ToList();

            return losReportesEnBaseDeDatos;
        }

    }
}
