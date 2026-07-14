using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ConfiguracionComercio
{
    public class ConfiguracionComercioDto
    {
        public int IdConfiguracion { get; set; }
        [Required]
        public int IdComercio { get; set; }
        [Required]
        public int TipoConfiguracion { get; set; }
        [Required]
        [Display(Name = "Comisión")]
        public int Comision { get; set; }
        [Required]
        [Display(Name = "Fecha de registro")]
        public DateTime FechaDeRegistro { get; set; }
        [Required]
        [Display(Name = "Fecha de modificación")]
        public DateTime? FechaDeModificacion { get; set; }
        public bool Estado { get; set; }
        [Required]
        [Display(Name = "Tipo de configuración")]
        public string TipoConfiguracionEnProsa { get; set; }
        [Required]
        [Display(Name = "Nombre del comercio")]
        public string NombreComercio { get; set; }
    }
}