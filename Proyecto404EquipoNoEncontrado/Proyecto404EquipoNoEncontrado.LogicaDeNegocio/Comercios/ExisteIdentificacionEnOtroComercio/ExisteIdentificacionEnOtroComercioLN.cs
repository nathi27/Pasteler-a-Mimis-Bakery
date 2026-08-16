using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.ExisteIdentificacionEnOtroComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Comercios.ExisteIdentificacionEnOtroComercio;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Comercios.ExisteIdentificacionEnOtroComercio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.ExisteIdentificacionEnOtroComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Comercios.ExisteIdentificacionEnOtroComercio;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Comercios.ExisteIdentificacionEnOtroComercio;
using System;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Comercios.ExisteIdentificacionEnOtroComercio
{
    public class ExisteIdentificacionEnOtroComercioLN : IExisteIdentificacionEnOtroComercioLN
    {
        private readonly IExisteIdentificacionEnOtroComercioAD _existeIdentificacionAD;

        public ExisteIdentificacionEnOtroComercioLN()
        {
            _existeIdentificacionAD = new ExisteIdentificacionEnOtroComercioAD();
        }

        public bool ExisteIdentificacionEnOtroComercio(string identificacion, int? idComercio = null)
        {
            if (string.IsNullOrWhiteSpace(identificacion))
                throw new ArgumentException("La identificación no puede estar vacía.");

            if (idComercio.HasValue && idComercio <= 0)
                throw new ArgumentException("El ID del comercio debe ser mayor a cero.");

            return _existeIdentificacionAD.ExisteIdentificacionEnOtroComercio(
                identificacion,
                idComercio);
        }
    }
}