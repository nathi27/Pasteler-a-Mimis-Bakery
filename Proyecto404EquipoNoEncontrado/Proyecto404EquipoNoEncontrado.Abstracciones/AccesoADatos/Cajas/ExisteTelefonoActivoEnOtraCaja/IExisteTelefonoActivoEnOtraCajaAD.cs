using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.ExisteTelefonoActivoEnOtraCaja
{
    public interface IExisteTelefonoActivoEnOtraCajaAD
    {
        bool ExisteTelefonoActivoEnOtraCaja(string telefono, int idCaja);
    }
}
