using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades
{
    [Table("USUARIOS")]
    public class UsuarioEntidad
    {
        [Column("IdUsuario")]
        [Key]
        public int IdUsuario { get; set; }

        [Column("IdComercio")]
        public int IdComercio { get; set; }

        [Column("IdNetUser")]
        public Guid? IdNetUser { get; set; }

        [Column("Nombres")]
        [MaxLength(100)]
        public string Nombres { get; set; }

        [Column("PrimerApellido")]
        [MaxLength(100)]
        public string PrimerApellido { get; set; }

        [Column("SegundoApellido")]
        [MaxLength(100)]
        public string SegundoApellido { get; set; }

        [Column("Identificacion")]
        [MaxLength(10)]
        public string Identificacion { get; set; }

        [Column("CorreoElectronico")]
        [MaxLength(200)]
        public string CorreoElectronico { get; set; }

        [Column("FechaDeRegistro")]
        public DateTime FechaDeRegistro { get; set; }

        [Column("FechaDeModificacion")]
        public DateTime? FechaDeModificacion { get; set; }

        [Column("Estado")]
        public bool Estado { get; set; }
    }
}