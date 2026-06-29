using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios
{
    public class ComercioDto
    {
        public int IdComercio { get; set; }

        [Required(ErrorMessage = "La identificación es obligatoria")]
        [Display(Name = "Identificación")]
        public string Identificacion { get; set; }

        [Required(ErrorMessage = "El tipo de identificación es obligatorio")]
        [Display(Name = "Tipo de identificación")]
        public int TipoIdentificacion { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; }

        [Required]
        [Display(Name = "Tipo de comercio")]
        public int TipoDeComercio { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "El correo electrónico es obligatorio")]
        [Display(Name = "Correo electrónico")]
        public string CorreoElectronico { get; set; }

        [Required(ErrorMessage = "La dirección es obligatoria")]
        [Display(Name = "Dirección")]
        public string Direccion { get; set; }

        [Required]
        [DisplayName("Fecha de registro")]
        public DateTime FechaDeRegistro { get; set; }

        [Required]
        [DisplayName("Fecha de modificación")]
        public DateTime? FechaDeModificacion { get; set; }

        [Required]
        [DisplayName("Estado")]
        public bool Estado { get; set; }


    }
}
