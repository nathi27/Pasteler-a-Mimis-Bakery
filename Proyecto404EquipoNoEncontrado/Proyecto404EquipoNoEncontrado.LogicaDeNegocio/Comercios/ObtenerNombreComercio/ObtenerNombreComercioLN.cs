using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.ObtenerNombreComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Comercios.ObtenerNombreComercio;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Comercios.ObtenerNombreComercio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Comercios.ObtenerNombreComercio
{
    public class ObtenerNombreComercioLN : IObtenerNombreComercioLN
    {
        private readonly IObtenerNombreComercioAD _obtenerNombreComercioAD;

        public ObtenerNombreComercioLN()
        {
            _obtenerNombreComercioAD = new ObtenerNombreComercioAD();
        }

        public string ObtenerNombreComercio(int idComercio)
        {
            return _obtenerNombreComercioAD.ObtenerNombreComercio(idComercio);
        }
    }
}
