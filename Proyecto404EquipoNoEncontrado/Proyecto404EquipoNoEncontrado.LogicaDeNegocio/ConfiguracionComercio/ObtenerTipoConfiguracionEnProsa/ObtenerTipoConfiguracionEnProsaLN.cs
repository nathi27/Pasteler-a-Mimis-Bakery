using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ConfiguracionComercio.ObtenerTipoConfiguracionEnProsa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.ConfiguracionComercio.ObtenerTipoConfiguracionEnProsa
{
    public class ObtenerTipoConfiguracionEnProsaLN : IObtenerTipoConfiguracionEnProsaLN
    {
        public string ObtenerTipoConfiguracionEnProsa(int tipoConfiguracion)
        {
            switch (tipoConfiguracion)
            {
                case 1:
                    return "Plataforma";
                    break;
                case 2:
                    return "Externa";
                    break;
                case 3:
                    return "Ambas";
                    break;
                default:
                    return "Tipo de configuración desconocido";
                    break;
            }
        }
    }
}
