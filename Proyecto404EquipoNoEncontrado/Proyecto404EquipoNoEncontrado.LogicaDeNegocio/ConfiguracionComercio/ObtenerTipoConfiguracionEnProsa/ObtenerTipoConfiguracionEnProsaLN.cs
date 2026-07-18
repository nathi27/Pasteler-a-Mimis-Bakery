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
                case 2:
                    return "Externa";
                case 3:
                    return "Ambas";
                default:
                    return "Tipo de configuración desconocido";
            }
        }
    }
}
