using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios
{
    public class UsuarioDto
    {
        public int IdUsuario { get; set; }
        public int IdComercio { get; set; }
        public Guid? IdNetUser { get; set; }
        [Required(ErrorMessage = "El campo Nombres es obligatorio.")]
        [Display(Name = "Nombres")]
        public string Nombres { get; set; }
        [Required(ErrorMessage = "El campo Primer Apellido es obligatorio.")]
        [Display(Name = "Primer apellido")]
        public string PrimerApellido { get; set; }
        [Required(ErrorMessage = "El campo Segundo Apellido es obligatorio.")]
        [Display(Name = "Segundo apellido")]
        public string SegundoApellido { get; set; }
        [Required(ErrorMessage = "El campo Identificación es obligatorio.")]
        [Display(Name = "Identificación")]
        public string Identificacion { get; set; }
        [Required(ErrorMessage = "El campo Correo Electrónico es obligatorio.")]
        [Display(Name = "Correo electrónico")]
        public string CorreoElectronico { get; set; }
        [Display(Name = "Fecha de registro")]
        public DateTime FechaDeRegistro { get; set; }
        [Display(Name = "Fecha de modificación")]
        public DateTime? FechaDeModificacion { get; set; }
        public bool Estado { get; set; }
        [Display(Name = "Estado")]
        public string EstadoEnProsa { get; set; }
    }
}