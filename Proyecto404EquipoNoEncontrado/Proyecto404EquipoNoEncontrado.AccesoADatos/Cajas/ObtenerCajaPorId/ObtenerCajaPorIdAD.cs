using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.ObtenerCajaPorId;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.ObtenerCajaPorId
{
    public class ObtenerCajaPorIdAD : IObtenerCajaPorIdAD
    {
        private readonly Contexto _contexto;

        public ObtenerCajaPorIdAD()
        {
            _contexto = new Contexto();
        }

        public CajaDto ObtenerCajaPorId (int id)
        {
            CajaDto cajaBuscada = (from caja in _contexto.Cajas
                                   where caja.IdCaja == id
                                   select new CajaDto
                                   {
                                       IdCaja = caja.IdCaja,
                                       IdComercio = caja.IdComercio,
                                       Nombre =  caja.Nombre,
                                       Descripcion = caja.Descripcion,
                                       TelefonoSINPE = caja.TelefonoSINPE,
                                       FechaDeModificacion = caja.FechaDeModificacion,
                                       Estado = caja.Estado
                                   }).FirstOrDefault();
            return cajaBuscada;
        }
    }
}
