using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.ObtenerIdComercioPorIdNetUser
{
    public interface IObtenerIdComercioPorIdNetUserAD
    {
        int ObtenerIdComercio(Guid idNetUser);
    }
}
