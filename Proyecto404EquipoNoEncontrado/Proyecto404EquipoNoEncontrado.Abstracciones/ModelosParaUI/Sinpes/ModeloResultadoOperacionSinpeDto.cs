using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Sinpes
{
    public class ModeloResultadoOperacionSinpeDto : ModeloDeValidacionDto
    {
        public int Id { get; set; }
        public int RegistrosAfectados { get; set; }
    }
}