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

        public int GenerarReportes()
        {
            List<ComercioEntidad> losComercios = elContexto.Comercios
                .Where(x => x.Estado)
                .ToList();

            foreach (ComercioEntidad elComercio in losComercios)
            {
                List<CajasEntidad> lasCajas = elContexto.Cajas
                    .Where(x => x.IdComercio == elComercio.IdComercio && x.Estado)
                    .ToList();

                int cantidadDeCajas = lasCajas.Count;

                List<string> losTelefonos = lasCajas
                    .Select(x => x.TelefonoSINPE)
                    .ToList();

                List<SinpeEntidad> losSinpes = elContexto.Sinpes
                    .Where(x =>
                        losTelefonos.Contains(x.TelefonoDestinatario)
                        && x.Estado
                        && x.FechaDeRegistro.Month == DateTime.Now.Month
                        && x.FechaDeRegistro.Year == DateTime.Now.Year)
                    .ToList();

                int cantidadDeSinpes = losSinpes.Count;

                decimal montoTotalRecaudado = 0;

                if (losSinpes.Any())
                {
                    montoTotalRecaudado = losSinpes.Sum(x => x.Monto);
                }

                ConfiguracionComercioEntidad laConfiguracion =
                    elContexto.ConfiguracionComercios.FirstOrDefault(x =>
                        x.IdComercio == elComercio.IdComercio &&
                        x.Estado);

                decimal montoComision = 0;

                if (laConfiguracion != null)
                {
                    decimal porcentaje = laConfiguracion.Comision / 100m;

                    montoComision = montoTotalRecaudado * porcentaje;
                }

                ReporteMensualEntidad elReporteExistente =
                    elContexto.ReporteMensual.FirstOrDefault(x =>
                        x.IdComercio == elComercio.IdComercio
                        && x.FechaDelReporte.Value.Month == DateTime.Now.Month
                        && x.FechaDelReporte.Value.Year == DateTime.Now.Year);

                if (elReporteExistente == null)
                {
                    ReporteMensualEntidad nuevoReporte = new ReporteMensualEntidad
                    {
                        IdComercio = elComercio.IdComercio,
                        CantidadDeCajas = cantidadDeCajas,
                        CantidadDeSINPES = cantidadDeSinpes,
                        MontoTotalRecaudado = montoTotalRecaudado,
                        MontoTotalComision = montoComision,
                        FechaDelReporte = DateTime.Now
                    };

                    elContexto.ReporteMensual.Add(nuevoReporte);
                }
                else
                {
                    elReporteExistente.CantidadDeCajas = cantidadDeCajas;
                    elReporteExistente.CantidadDeSINPES = cantidadDeSinpes;
                    elReporteExistente.MontoTotalRecaudado = montoTotalRecaudado;
                    elReporteExistente.MontoTotalComision = montoComision;
                    elReporteExistente.FechaDelReporte = DateTime.Now;
                }
            }

            return elContexto.SaveChanges();
        }
    }
}