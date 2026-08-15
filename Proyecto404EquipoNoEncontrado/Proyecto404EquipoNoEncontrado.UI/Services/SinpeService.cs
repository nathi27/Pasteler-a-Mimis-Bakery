using System.Collections.Generic;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Sinpes.ObtenerSinpesPorCaja;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Sinpes.SincronizarSinpe;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Sinpes;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Sinpes.ObtenerSinpesPorCaja;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Sinpes.SincronizarSinpe;

namespace Proyecto404EquipoNoEncontrado.UI.Services
{

    public class SinpeService
    {
        private readonly IObtenerSinpesPorCajaLN _obtenerSinpesPorCajaLN;
        private readonly ISincronizarSinpeLN _sincronizarSinpeLN;

        public SinpeService()
        {
            _obtenerSinpesPorCajaLN = new ObtenerSinpesPorCajaLN();
            _sincronizarSinpeLN = new SincronizarSinpeLN();
        }

        public List<SinpeDto> ObtenerSinpesPorCaja(string telefono)
        {
            return _obtenerSinpesPorCajaLN.ObtenerSinpesPorCaja(telefono);
        }

        public int SincronizarSinpe(int idSinpe)
        {
            return _sincronizarSinpeLN.Sincronizar(idSinpe);
        }
    }
}