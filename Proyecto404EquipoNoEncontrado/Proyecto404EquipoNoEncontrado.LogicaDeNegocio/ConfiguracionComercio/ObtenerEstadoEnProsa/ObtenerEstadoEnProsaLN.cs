using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ConfiguracionComercio.ObtenerEstadoEnProsa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.ConfiguracionComercio.ObtenerEstadoEnProsa
{
    public class ObtenerEstadoEnProsaLN : IObtenerEstadoEnProsaLN
    {
        public string ObtenerEstadoEnProsa(bool estado)
        {
            switch (estado)
            {
                case true:
                    return "Activo";
                    break;
                case false:
                    return "Inactivo";
                    break;
                default:
                    return "Estado desconocido";
                    break;
            }
        }
    }
}
