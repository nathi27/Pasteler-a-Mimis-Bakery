using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.ReporteMensual.CrearReporteMensual;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.ReporteMensual.CrearReporteMensual
{
    public class CrearReporteMensualAD : ICrearReporteMensualAD
    {
        private readonly Contexto elContexto;

        public CrearReporteMensualAD()
        {
            elContexto = new Contexto();
        }

        public int GenerarReportes(DateTime fechaActual)
        {
            List<ComercioEntidad> losComercios = elContexto.Comercios
                .Where(elComercio => elComercio.Estado)
                .ToList();

            foreach (ComercioEntidad elComercio in losComercios)
            {
                List<CajasEntidad> lasCajas = elContexto.Cajas
                    .Where(laCaja => laCaja.IdComercio == elComercio.IdComercio
                                  && laCaja.Estado)
                    .ToList();

                int cantidadDeCajas = lasCajas.Count;

                List<string> losTelefonos = lasCajas
                    .Select(laCaja => laCaja.TelefonoSINPE)
                    .ToList();

                List<SinpeEntidad> losSinpes = elContexto.Sinpes
                    .Where(elSinpe =>
                        losTelefonos.Contains(elSinpe.TelefonoDestinatario)
                        && elSinpe.Estado
                        && elSinpe.FechaDeRegistro.Month == fechaActual.Month
                        && elSinpe.FechaDeRegistro.Year == fechaActual.Year)
                    .ToList();

                int cantidadDeSinpes = losSinpes.Count;

                decimal montoTotalRecaudado = 0;

                if (losSinpes.Any())
                {
                    montoTotalRecaudado = losSinpes.Sum(elSinpe => elSinpe.Monto);
                }

                ConfiguracionComercioEntidad laConfiguracion =
                    elContexto.ConfiguracionComercios.FirstOrDefault(laConfiguracionBD =>
                        laConfiguracionBD.IdComercio == elComercio.IdComercio
                        && laConfiguracionBD.Estado);

                decimal montoComision = 0;

                if (laConfiguracion != null)
                {
                    decimal porcentaje = laConfiguracion.Comision / 100m;
                    montoComision = montoTotalRecaudado * porcentaje;
                }

                DateTime inicioMes = new DateTime(fechaActual.Year, fechaActual.Month, 1);
                DateTime inicioSiguienteMes = inicioMes.AddMonths(1);

                ReporteMensualEntidad elReporteExistente =
                    elContexto.ReporteMensual.FirstOrDefault(elReporte =>
                        elReporte.IdComercio == elComercio.IdComercio
                        && elReporte.FechaDelReporte >= inicioMes
                        && elReporte.FechaDelReporte < inicioSiguienteMes);

                if (elReporteExistente == null)
                {
                    ReporteMensualEntidad nuevoReporte = new ReporteMensualEntidad
                    {
                        IdComercio = elComercio.IdComercio,
                        CantidadDeCajas = cantidadDeCajas,
                        CantidadDeSINPES = cantidadDeSinpes,
                        MontoTotalRecaudado = montoTotalRecaudado,
                        MontoTotalComision = montoComision,
                        FechaDelReporte = fechaActual
                    };

                    elContexto.ReporteMensual.Add(nuevoReporte);
                }
                else
                {
                    elReporteExistente.CantidadDeCajas = cantidadDeCajas;
                    elReporteExistente.CantidadDeSINPES = cantidadDeSinpes;
                    elReporteExistente.MontoTotalRecaudado = montoTotalRecaudado;
                    elReporteExistente.MontoTotalComision = montoComision;
                    elReporteExistente.FechaDelReporte = fechaActual;
                }
            }

            return elContexto.SaveChanges();
        }
    }
}