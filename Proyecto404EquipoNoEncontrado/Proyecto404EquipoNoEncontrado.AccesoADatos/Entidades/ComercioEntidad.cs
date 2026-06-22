using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades
{
    [Table("COMERCIOS")]
    public class ComercioEntidad
    {
            [Column("IdComercio")]
            [Key]
            public int IdComercio { get; set; }


            [Column("Identificacion")]
            public string Identificacion { get; set; }


            [Column("TipoIdentificacion")]
            public int TipoIdentificacion { get; set; }


            [Column("Nombre")]
            public string Nombre { get; set; }


            [Column("TipoDeComercio")]
            public int TipoDeComercio { get; set; }


            [Column("Telefono")]
            public string Telefono { get; set; }


            [Column("CorreoElectronico")]
            public string CorreoElectronico { get; set; }


            [Column("Direccion")]
            public string Direccion { get; set; }


            [Column("FechaDeRegistro")]
            public DateTime FechaDeRegistro { get; set; }


            [Column("FechaDeModificacion")]
            public DateTime? FechaDeModificacion { get; set; }

            [Column("Estado")]
            public bool Estado { get; set; }
        }
    }
}
