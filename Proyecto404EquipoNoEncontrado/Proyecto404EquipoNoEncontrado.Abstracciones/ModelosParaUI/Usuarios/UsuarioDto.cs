using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios
{
    public class UsuarioDto
    {
        public int IdUsuario { get; set; }

        [Required(ErrorMessage = "El nombre del comercio es obligatorio")]
        [Display(Name = "Comercio")]
        public int IdComercio { get; set; }

        [Display(Name = "ID NetUser")]
        public Guid? IdNetUser { get; set; }

        [Required(ErrorMessage = "Los nombres son obligatorios")]
        [StringLength(100, ErrorMessage = "Los nombres no pueden exceder los 100 caracteres, intentelo de nuevo.")]
        [Display(Name = "Nombres")]
        public string Nombres { get; set; }

        [Required(ErrorMessage = "El primer apellido es obligatorio")]
        [StringLength(100, ErrorMessage = "El primer apellido no puede exceder los 100 caracteres, intentelo de nuevo.")]
        [Display(Name = "Primer apellido")]
        public string PrimerApellido { get; set; }

        [StringLength(100, ErrorMessage = "El segundo apellido no puede exceder los 100 caracteres, intentelo de nuevo.")]
        [Display(Name = "Segundo apellido")]
        public string SegundoApellido { get; set; }

        [Required(ErrorMessage = "La identificación es obligatoria")]
        [StringLength(10, ErrorMessage = "La identificación no puede exceder los 10 caracteres, intentelo de nuevo.")]
        [Display(Name = "Identificación")]
        public string Identificacion { get; set; }

        [Required(ErrorMessage = "El correo electrónico es obligatorio")]
        [EmailAddress(ErrorMessage = "El formato del correo electrónico no es válido, por favor intentelo de nuevo ")]
        [StringLength(200, ErrorMessage = "El correo electrónico no puede exceder los 200 caracteres, intentelo de nuevo.")]
        [Display(Name = "Correo electrónico")]
        public string CorreoElectronico { get; set; }

        [Display(Name = "Fecha de registro")]
        public DateTime FechaDeRegistro { get; set; }

        [Display(Name = "Fecha de modificación")]
        public DateTime? FechaDeModificacion { get; set; }

        [Display(Name = "Estado")]
        public bool Estado { get; set; }

        [Display(Name = "Estado")]
        public string EstadoEnProsa { get; set; }

        [Display(Name = "Comercio")]
        public string NombreComercio { get; set; }
    }
}