using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Sinpes.ObtenerSinpesPorCaja;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Sinpes.ObtenerEstadoEnProsa;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Sinpes.ObtenerSinpesPorCaja;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Sinpes;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Sinpes.ObtenerSinpesPorCaja;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Sinpes.ObtenerEstadoEnProsa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Sinpes.ObtenerSinpesPorCaja
{
    public class ObtenerSinpesPorCajaLN : IObtenerSinpesPorCajaLN
    {
        private readonly IObtenerSinpesPorCajaAD _obtenerSinpesPorCajaAD;
        private readonly IObtenerEstadoEnProsaLN _obtenerEstadoEnProsaLN;

        public ObtenerSinpesPorCajaLN()
        {
            _obtenerSinpesPorCajaAD = new ObtenerSinpesPorCajaAD();
            _obtenerEstadoEnProsaLN =  new ObtenerEstadoEnProsaLN();
        }

        public List<SinpeDto> ObtenerSinpesPorCaja (string telefonoComercio)
        {
            List<SinpeDto> sinpesPorCaja = _obtenerSinpesPorCajaAD.ObtenerSinpesPorCaja(telefonoComercio);

            foreach (SinpeDto item in sinpesPorCaja)
            {
                item.EstadoEnProsa =
                    _obtenerEstadoEnProsaLN.ObtenerEstadoEnProsa(item.Estado);
            }

            return sinpesPorCaja;
        }

    }
}
