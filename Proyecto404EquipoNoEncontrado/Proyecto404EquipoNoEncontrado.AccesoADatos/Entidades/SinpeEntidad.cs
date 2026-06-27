using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades
{
    [Table("SINPE")]
    public class SinpeEntidad
    {
        [Column("IdSinpe")]
        [Key]
        public int IdSinpe { get; set; }
        [Column("TelefonoOrigen")]
        public string TelefonoOrigen { get; set; }
        [Column("NombreOrigen")]
        public string NombreOrigen { get; set; }
        [Column("TelefonoDestinatario")]
        public string TelefonoDestinatario { get; set; }
        [Column("NombreDestinatario")]
        public string NombreDestinatario { get; set; }
        [Column("Monto")]
        public decimal Monto { get; set; }
        [Column("Descripcion")]
        public string Descripcion { get; set; }
        [Column("FechaDeRegistro")]
        public DateTime FechaDeRegistro { get; set; }
        [Column("Estado")]
        public bool Estado { get; set; }
    }
}