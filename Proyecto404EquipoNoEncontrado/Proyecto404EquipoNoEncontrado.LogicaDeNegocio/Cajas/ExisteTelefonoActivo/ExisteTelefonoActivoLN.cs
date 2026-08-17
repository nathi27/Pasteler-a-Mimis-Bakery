using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.ExisteTelefonoActivo;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.ExisteTelefonoActivo;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.ExisteTelefonoActivo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas.ExisteTelefonoActivo
{
    public class ExisteTelefonoActivoLN : IExisteTelefonoActivoLN
    {
        private readonly IExisteTelefonoActivoAD _existeTelefonoActivoAD;

        public ExisteTelefonoActivoLN()
        {
            _existeTelefonoActivoAD = new ExisteTelefonoActivoAD();
        }

        public bool ExisteTelefonoActivo(string telefono, int? idCaja = null)
        {
            bool existeTelefonoActivo = _existeTelefonoActivoAD.ExisteTelefonoActivo(telefono, idCaja);

            return existeTelefonoActivo;
        }
    }
}
