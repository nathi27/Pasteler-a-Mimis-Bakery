using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ConfiguracionComercio.ObtenerEstadoEnProsa
{
    public interface IObtenerEstadoEnProsaLN
    {
        string ObtenerEstadoEnProsa(bool estado);
    }
}
