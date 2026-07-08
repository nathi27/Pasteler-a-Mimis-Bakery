using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.ExisteTelefonoActivo
{
    public interface IExisteTelefonoActivoLN
    {
        bool ExisteTelefonoActivo(string telefono);
        bool ExisteTelefonoActivo(string telefono, int idCajaAExcluir);
    }
}
