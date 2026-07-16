using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.ReporteMensual.CrearReporteMensual;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.General.Fechas;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ReporteMensual.CrearReporteMensual;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using Proyecto404EquipoNoEncontrado.AccesoADatos.ReporteMensual.CrearReporteMensual;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.General.Fechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.ReporteMensual.CrearReporteMensual
{
    public class CrearReporteMensualLN : ICrearReporteMensualLN
    {
        private readonly ICrearReporteMensualAD _crearReporteMensualAD;
        private readonly IFecha _fechas;

        public CrearReporteMensualLN()
        {
            _crearReporteMensualAD = new CrearReporteMensualAD();
            _fechas = new Fechas();
        }

        public int GenerarReportes()
        {
            DateTime fechaActual = _fechas.ObtenerFechaActual();

            return _crearReporteMensualAD.GenerarReportes(fechaActual);
        }
    }
}