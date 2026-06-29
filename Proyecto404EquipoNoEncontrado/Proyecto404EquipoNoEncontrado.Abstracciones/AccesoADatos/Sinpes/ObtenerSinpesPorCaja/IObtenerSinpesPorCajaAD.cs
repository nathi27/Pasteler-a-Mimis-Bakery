using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Sinpes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Sinpes.ObtenerSinpesPorCaja
{
    public interface IObtenerSinpesPorCajaAD
    {
        List<SinpeDto> ObtenerSinpesPorCaja(string telefonoCaja);
    }
}
