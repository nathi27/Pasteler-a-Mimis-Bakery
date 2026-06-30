using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Sinpes.ObtenerEstadoEnProsa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Sinpes.ObtenerEstadoEnProsa
{
    public class ObtenerEstadoEnProsaLN : IObtenerEstadoEnProsaLN
    {
        public string ObtenerEstadoEnProsa(bool estado)
        {
            switch (estado)
            {
                case true:
                    return "Sincronizado";
                    break;
                case false:
                    return "No sincronizado";
                    break;
                default:
                    return "Estado desconocido";
                    break;
            }
        }
    }
}
