using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.ReportesMensuales.ObtenerReportesMensuales;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ReportesMensuales;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.ReportesMensuales.ObtenerReportesMensuales
{
    public class ObtenerReportesMensualesAD: IObtenerReportesMensualesAD
    {
        private readonly Contexto elContexto;

        public ObtenerReportesMensualesAD()
        {
            elContexto = new Contexto();
        }

        public List<ReportesMensualesDto> ObtenerReportesMensuales()
        {
            List<ReportesMensualesDto> losReportesEnBaseDeDatos =
                (from elReporte in elContexto.ReportesMensuales
                 join elComercio in elContexto.Comercios
                 on elReporte.IdComercio equals elComercio.IdComercio

                 select new ReportesMensualesDto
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
