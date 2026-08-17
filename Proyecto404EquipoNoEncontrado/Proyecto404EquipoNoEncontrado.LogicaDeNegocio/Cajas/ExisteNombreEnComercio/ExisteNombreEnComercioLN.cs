using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.ExisteNombreEnComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.ExisteNombreEnComercio;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.ExisteNombreEnComercio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas.ExisteNombreEnComercio
{
    public class ExisteNombreEnComercioLN : IExisteNombreEnComercioLN
    {
        private readonly IExisteNombreEnComercioAD _existeNombreEnComercioAD;

        public ExisteNombreEnComercioLN()
        {
            _existeNombreEnComercioAD = new ExisteNombreEnComercioAD();
        }

        public bool ExisteNombreEnComercio(string nombre, int idComercio, int? idCaja = null)
        {
            bool existeNombre = _existeNombreEnComercioAD.ExisteNombreEnComercio(nombre, idComercio, idCaja);

            return existeNombre;
        }
    }
}
