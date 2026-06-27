using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades
{
    [Table("BITACORA")]
    public class BitacoraEntidad
    {
        [Column("IdEvento")]
        [Key]
        public int IdEvento { get; set; }
        [Column("TablaDeEvento")]
        public string TablaDeEvento { get; set; }
        [Column("TipoDeEvento")]
        public string TipoDeEvento { get; set; }
        [Column("FechaDeEvento")]
        public DateTime FechaDeEvento { get; set; }
        [Column("DescripcionDeEvento")]
        public string DescripcionDeEvento { get; set; }
        [Column("StackTrace")]
        public string StackTrace { get; set; }
        [Column("DatosAnteriores")]
        public string DatosAnteriores { get; set; }
        [Column("DatosPosteriores")]
        public string DatosPosteriores { get; set; }

    }
}