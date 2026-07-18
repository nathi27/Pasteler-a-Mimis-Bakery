using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Sinpes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Sinpes.ObtenerSinpePorId
{
    public interface IObtenerSinpePorIdLN
    {
        SinpeDto ObtenerSinpePorId(int idSinpe);
    }
}
