using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Sinpes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Sinpes.ObtenerSinpePorId
{
    public interface IObtenerSinpePorIdAD
    {
        SinpeDto ObtenerSinpePorId(int idSinpe);
    }
}
