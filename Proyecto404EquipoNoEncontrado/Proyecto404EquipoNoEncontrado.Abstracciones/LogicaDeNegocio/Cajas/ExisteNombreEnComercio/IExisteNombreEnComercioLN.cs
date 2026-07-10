using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.ExisteNombreEnComercio
{
    public interface IExisteNombreEnComercioLN
    {
        bool ExisteNombreEnComercio(string nombre, int idComercio);
        bool ExisteNombreEnComercio(string nombre, int idComercio, int idCajaAExcluir);
    }
}
