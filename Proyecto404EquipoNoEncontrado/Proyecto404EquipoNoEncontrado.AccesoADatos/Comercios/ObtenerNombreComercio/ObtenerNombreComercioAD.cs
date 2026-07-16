using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.ObtenerNombreComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Comercios.ObtenerNombreComercio
{
    public class ObtenerNombreComercioAD : IObtenerNombreComercioAD
    {
        private readonly Contexto _contexto;

        public ObtenerNombreComercioAD()
        {
            _contexto = new Contexto();
        }

        public string ObtenerNombreComercio(int idComercio)
        {
            string nombreComercio = _contexto.Comercios.FirstOrDefault(comercio => comercio.IdComercio == idComercio).Nombre;
            return nombreComercio;
        }
    }
}
