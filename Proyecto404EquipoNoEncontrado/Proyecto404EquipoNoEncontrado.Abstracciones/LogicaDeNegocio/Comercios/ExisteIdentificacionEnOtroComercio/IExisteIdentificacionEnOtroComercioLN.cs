using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Comercios.ExisteIdentificacionEnOtroComercio
{
    public interface IExisteIdentificacionEnOtroComercioLN
    {
        bool ExisteIdentificacionEnOtroComercio(string identificacion, int? idComercio = null);
    }
}