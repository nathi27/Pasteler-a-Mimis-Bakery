using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades
{
    [Table("CONFIGURACION_COMERCIO")]
    public class ConfiguracionComercioEntidad
    {
        [Column("IdConfiguracion")]
        [Key]
        public int IdConfiguracion { get; set; }
        [Column("IdComercio")]
        public int IdComercio { get; set; }
        [Column("TipoConfiguracion")]
        public int TipoConfiguracion { get; set; }
        [Column("Comision")]
        public int Comision { get; set; }
        [Column("FechaDeRegistro")]
        public DateTime FechaDeRegistro { get; set; }
        [Column("FechaDeModificacion")]
        public DateTime? FechaDeModificacion { get; set; }
        [Column("Estado")]
        public bool Estado { get; set; }
    }
}