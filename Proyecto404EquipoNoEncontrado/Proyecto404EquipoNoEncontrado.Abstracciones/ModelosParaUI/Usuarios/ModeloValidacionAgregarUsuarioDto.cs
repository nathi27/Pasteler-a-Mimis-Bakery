using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios
{
    public class ModeloValidacionAgregarUsuarioDto : ModeloDeValidacionDto
    {
        public int Id { get; set; }
        public int CantidadDeDatosAgregados { get; set; }
    }
}