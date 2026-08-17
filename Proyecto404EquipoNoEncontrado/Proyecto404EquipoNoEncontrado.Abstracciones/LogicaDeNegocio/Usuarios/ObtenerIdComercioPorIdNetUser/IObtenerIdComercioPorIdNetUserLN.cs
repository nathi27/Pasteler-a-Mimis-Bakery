using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Usuarios.ObtenerIdComercioPorIdNetUser
{
    public interface IObtenerIdComercioPorIdNetUserLN
    {
        int ObtenerIdComercio(string idNetUser);
    }
}
