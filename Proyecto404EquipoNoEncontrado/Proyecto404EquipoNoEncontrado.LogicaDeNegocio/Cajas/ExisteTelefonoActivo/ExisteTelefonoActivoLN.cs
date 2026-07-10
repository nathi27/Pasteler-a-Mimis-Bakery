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

        public bool ExisteTelefonoActivo(string telefono)
        {
            if (string.IsNullOrWhiteSpace(telefono))
                throw new ArgumentException("El teléfono no puede estar vacío.");

            return _existeTelefonoActivoAD.ExisteTelefonoActivo(telefono);
        }

        public bool ExisteTelefonoActivo(string telefono, int idCajaAExcluir)
        {
            if (string.IsNullOrWhiteSpace(telefono))
                throw new ArgumentException("El teléfono no puede estar vacío.");

            if (idCajaAExcluir <= 0)
                throw new ArgumentException("El ID de caja a excluir debe ser mayor a cero.");

            return _existeTelefonoActivoAD.ExisteTelefonoActivo(telefono, idCajaAExcluir);
        }
    }
}
