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
        public int IdComercio { get; set; }
        [Required(ErrorMessage = "Debe seleccionar un tipo de configuración.")]
        [Display(Name = "Tipo de configuración")]
        public int TipoConfiguracion { get; set; }
        [Required(ErrorMessage = "La comisión es obligatoria.")]
        [Range(0, int.MaxValue, ErrorMessage = "La comisión no puede ser menor que 0.")]
        [Display(Name = "Comisión")]
        public int Comision { get; set; }
        [Display(Name = "Fecha de registro")]
        public DateTime FechaDeRegistro { get; set; }
        [Display(Name = "Fecha de modificación")]
        public DateTime? FechaDeModificacion { get; set; }
        public bool Estado { get; set; }
        [Display(Name = "Tipo de configuración")]
        public string TipoConfiguracionEnProsa { get; set; }
        [Display(Name = "Nombre del comercio")]
        public string NombreComercio { get; set; }
        [Display(Name = "Estado")]
        public string EstadoEnProsa { get; set; }
        [Display(Name = "Porcentaje de comisión")]
        public string PorcentajeComision { get; set; }

    }
}