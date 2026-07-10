using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.ExisteNombreEnComercio;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.ExisteNombreEnComercio
{
    public class ExisteNombreEnComercioAD : IExisteNombreEnComercioAD
    {
        private readonly Contexto elContexto;

        public ExisteNombreEnComercioAD()
        {
            elContexto = new Contexto();
        }

        public bool ExisteNombreEnComercio(string nombre, int idComercio)
        {
            bool elResultado = elContexto.Cajas.Any(laCaja => 
                laCaja.Nombre.ToLower() == nombre.ToLower() && 
                laCaja.IdComercio == idComercio);
            return elResultado;
        }

        public bool ExisteNombreEnComercio(string nombre, int idComercio, int idCajaAExcluir)
        {
            bool elResultado = elContexto.Cajas.Any(laCaja => 
                laCaja.Nombre.ToLower() == nombre.ToLower() && 
                laCaja.IdComercio == idComercio &&
                laCaja.IdCaja != idCajaAExcluir);
            return elResultado;
        }
    }
}
