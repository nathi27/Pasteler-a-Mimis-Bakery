using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.ExisteIdentificacionEnOtroComercio
{
    public interface IExisteIdentificacionEnOtroComercioAD
    {
        bool ExisteIdentificacionEnOtroComercio(string identificacion, int? idComercio = null);
    }
}