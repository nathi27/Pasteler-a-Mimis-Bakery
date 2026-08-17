using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas
{
    public class CajaDto
    {
        public int IdCaja { get; set; }
        public int IdComercio { get; set; }
        [Display(Name = "Nombre")]
        [Required(ErrorMessage = "El nombre de la caja es obligatorio.")]
        public string Nombre { get; set; }
        [Display(Name = "Descripción")]
        [Required(ErrorMessage = "La descripción de la caja es obligatoria.")]
        public string Descripcion { get; set; }
        [Display(Name = "Teléfono SINPE")]
        [Required(ErrorMessage = "El teléfono SINPE de la caja es obligatorio.")]
        public string TelefonoSINPE { get; set; }
        [Display(Name = "Fecha de registro")]
        public DateTime FechaDeRegistro { get; set; }
        public DateTime? FechaDeModificacion { get; set; }
        [Display(Name = "Estado")]
        public bool Estado { get; set; }
        [Display(Name = "Estado")]
        public string EstadoEnProsa { get; set; }
    }
}

