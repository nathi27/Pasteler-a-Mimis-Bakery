using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.ExisteIdentificacionEnOtroComercio;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.ExisteIdentificacionEnOtroComercio;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System.Linq;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Comercios.ExisteIdentificacionEnOtroComercio
{
    public class ExisteIdentificacionEnOtroComercioAD : IExisteIdentificacionEnOtroComercioAD
    {
        private readonly Contexto _contexto;

        public ExisteIdentificacionEnOtroComercioAD()
        {
            _contexto = new Contexto();
        }

        public bool ExisteIdentificacionEnOtroComercio(string identificacion, int? idComercio = null)
        {
            bool existe = _contexto.Comercios.Any(c => c.Identificacion == identificacion && c.IdComercio != idComercio);
            return existe;
        }
    }
}