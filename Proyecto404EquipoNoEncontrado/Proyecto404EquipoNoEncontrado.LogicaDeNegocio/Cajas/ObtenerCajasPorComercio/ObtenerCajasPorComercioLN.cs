using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.ObtenerCajasPorComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.VerCajasPorComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.ObtenerCajasPorComercio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas.ObtenerCajasPorComercio
{
    public class ObtenerCajasPorComercioLN : IObtenerCajasPorComercioLN
    {
        private readonly IObtenerCajasPorComercioAD _obtenerCajasPorComercioAD;

        public ObtenerCajasPorComercioLN()
        {
            _obtenerCajasPorComercioAD = new ObtenerCajasPorComercioAD();
        }

        public List<CajaDto> ObtenerLasCajasPorComercio(int idComercio)
        {
            List<CajaDto> elResultadoDeCajas = _obtenerCajasPorComercioAD.ObtenerLasCajasPorComercio(idComercio);

            foreach (CajaDto c in elResultadoDeCajas)
            {
                c.EstadoEnProsa = ObtenerEstadoEnProsa(c.Estado);
            }

            return elResultadoDeCajas;
        }

        private string ObtenerEstadoEnProsa(bool estado)
        {
            switch (estado)
            {
                case false:
                    return "Inactivo";
                case true:
                    return "Activo";
                default:
                    return "Desconocido";
            }
        }
    }
}
