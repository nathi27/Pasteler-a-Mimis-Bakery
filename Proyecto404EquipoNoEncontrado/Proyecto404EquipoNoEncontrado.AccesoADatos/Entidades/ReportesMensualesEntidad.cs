using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades
{
    [Table("REPORTES_MENSUALES")]
    public class ReportesMensualesEntidad
    {
        [Column("IdReporte")]
        [Key]
        public int IdReporte { get; set; }

        [Column("IdComercio")]
        public int IdComercio { get; set; }

        [Column("CantidadDeCajas")]
        public int CantidadDeCajas { get; set; }

        [Column("MontoTotalRecaudado")]
        public decimal MontoTotalRecaudado { get; set; }


        [Column("CantidadDeSINPES")]
        public int CantidadDeSINPES { get; set; }

        [Column("MontoTotalComision")]
        public decimal MontoTotalComision { get; set; }

        [Column("FechaDelReporte")]
        public DateTime? FechaDelReporte { get; set; }

    }
}
