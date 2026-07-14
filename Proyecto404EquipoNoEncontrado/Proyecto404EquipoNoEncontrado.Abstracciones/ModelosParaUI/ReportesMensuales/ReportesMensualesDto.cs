using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ReportesMensuales
{
    public class ReportesMensualesDto
    {
        public int IdReporte { get; set; }

        public int IdComercio { get; set; }

        [DisplayName("Nombre del comercio")]
        public string NombreComercio { get; set; }

        [DisplayName("Cantidad de cajas")]
        public int CantidadDeCajas { get; set; }

        [DisplayName("Monto recaudado")]
        public decimal MontoTotalRecaudado { get; set; }

        [DisplayName("Cantidad de SINPES")]
        public int CantidadDeSINPES { get; set; }

        [DisplayName("Monto total de comisión")]
        public decimal MontoTotalComision { get; set; }

        [DisplayName("Fecha del reporte")]
        public DateTime? FechaDelReporte { get; set; }

    }
}
