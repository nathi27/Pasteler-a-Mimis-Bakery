using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Comercios.ObtenerNombreComercio
{
    public interface IObtenerNombreComercioLN
    {
        string ObtenerNombreComercio(int idComercio);
    }
}
