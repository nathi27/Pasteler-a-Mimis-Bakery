using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.ObtenerCajasPorComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.ObtenerCajasPorComercio
{
    public class ObtenerCajasPorComercioAD : IObtenerCajasPorComercioAD
    {
        private readonly Contexto elContexto;

        public ObtenerCajasPorComercioAD()
        {
            elContexto = new Contexto();
        }

        public List<CajaDto> ObtenerLasCajasPorComercio(int idComercio)
        {
            List<CajaDto> elResultadoCajas = (from laCaja in elContexto.Cajas
                                              where laCaja.IdComercio == idComercio
                                              select new CajaDto
                                              {
                                                  IdCaja = laCaja.IdCaja,
                                                  IdComercio = laCaja.IdComercio,
                                                  Nombre = laCaja.Nombre,
                                                  Descripcion = laCaja.Descripcion,
                                                  TelefonoSINPE = laCaja.TelefonoSINPE,
                                                  FechaDeRegistro = laCaja.FechaDeRegistro,
                                                  Estado = laCaja.Estado
                                              }).ToList();

            return elResultadoCajas;
        }
    }
}
