using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora
{
    public class BitacoraDto
    {
        [Required]
        [Display(Name = "ID de evento")]
        public int IdEvento { get; set; }
        [Required]
        [Display(Name = "Tabla de evento")]
        public string TablaDeEvento { get; set; }
        [Required]
        [Display(Name = "Tipo de evento")]
        public string TipoDeEvento { get; set; }
        [Required]
        [Display(Name = "Fecha de evento")]
        public DateTime FechaDeEvento { get; set; }
        [Required]
        [Display(Name = "Descripción de evento")]
        public string DescripcionDeEvento { get; set; }
        [Required]
        [Display(Name = "StackTrace")]
        public string StackTrace { get; set; }
        [Required]
        [Display(Name = "Datos anteriores")]
        public string DatosAnteriores { get; set; }
        [Required]
        [Display(Name = "Datos posteriores")]
        public string DatosPosteriores { get; set; }
    }
}