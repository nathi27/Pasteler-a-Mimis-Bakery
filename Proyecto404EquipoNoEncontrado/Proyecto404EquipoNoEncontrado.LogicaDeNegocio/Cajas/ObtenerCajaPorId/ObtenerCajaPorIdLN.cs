using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.ObtenerCajaPorId;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.ObtenerCajaPorId;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.ObtenerCajaPorId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas.ObtenerCajaPorId
{
    public class ObtenerCajaPorIdLN : IObtenerCajaPorIdLN
    {
        private readonly IObtenerCajaPorIdAD _obtenerCajaPorIdAD;

        public ObtenerCajaPorIdLN()
        {
            _obtenerCajaPorIdAD = new ObtenerCajaPorIdAD();
        }

        public CajaDto ObtenerCajaPorId(int id)
        {
            CajaDto cajaBuscada = _obtenerCajaPorIdAD.ObtenerCajaPorId(id);
            return cajaBuscada;
        }
    }
}
