using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Sinpes.ObtenerSinpePorId;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Sinpes.ObtenerSinpePorId;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Sinpes;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Sinpes.ObtenerSinpePorId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Sinpes.ObtenerSinpePorId
{
    public class ObtenerSinpePorIdLN : IObtenerSinpePorIdLN
    {
        private readonly IObtenerSinpePorIdAD _obtenerSinpePorIdAD;

        public ObtenerSinpePorIdLN()
        {
            _obtenerSinpePorIdAD = new ObtenerSinpePorIdAD();
        }

        public SinpeDto ObtenerSinpePorId(int idSinpe)
        {
            return _obtenerSinpePorIdAD.ObtenerSinpePorId(idSinpe);
        }
    }
}
