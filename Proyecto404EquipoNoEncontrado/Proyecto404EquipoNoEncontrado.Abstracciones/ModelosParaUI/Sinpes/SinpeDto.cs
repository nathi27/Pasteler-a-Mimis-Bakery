using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Sinpes
{
    public class SinpeDto
    {
        public int IdSinpe { get; set; }
        [Required]
        [Display(Name = "Teléfono origen")]
        public string TelefonoOrigen { get; set; }
        [Required]
        [Display(Name = "Nombre origen")]
        public string NombreOrigen { get; set; }
        [Required]
        [Display(Name = "Teléfono destinatario")]
        public string TelefonoDestinatario { get; set; }
        [Required]
        [Display(Name = "Nombre destinatario")]
        public string NombreDestinatario { get; set; }
        [Required]
        [Display(Name = "Monto")]
        public decimal Monto { get; set; }
        [Required]
        public DateTime FechaDeRegistro { get; set; }
        [Required]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }
        [Required]
        public bool Estado { get; set; }
        [Required]
        [Display(Name = "Estado")]
        public string EstadoEnProsa { get; set; }

    }
}