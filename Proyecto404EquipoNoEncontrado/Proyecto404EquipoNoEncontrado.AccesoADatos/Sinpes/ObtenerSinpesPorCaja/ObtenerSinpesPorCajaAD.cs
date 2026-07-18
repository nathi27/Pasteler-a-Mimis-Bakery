using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Sinpes.ObtenerSinpesPorCaja;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Sinpes;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Sinpes.ObtenerSinpesPorCaja
{
    public class ObtenerSinpesPorCajaAD : IObtenerSinpesPorCajaAD
    {
        private readonly Contexto _contexto;

        public ObtenerSinpesPorCajaAD()
        {
            _contexto = new Contexto();
        }

        public List<SinpeDto> ObtenerSinpesPorCaja(string telefonoCaja)
        {
            List<SinpeDto> sinpesEnBd = (from sinpe in _contexto.Sinpes
                                         where sinpe.TelefonoDestinatario == telefonoCaja
                                         orderby sinpe.FechaDeRegistro descending
                                         select new SinpeDto
                                         {
                                             IdSinpe = sinpe.IdSinpe,
                                             TelefonoOrigen = sinpe.TelefonoOrigen,
                                             NombreOrigen = sinpe.NombreOrigen,
                                             TelefonoDestinatario = sinpe.TelefonoDestinatario,
                                             NombreDestinatario = sinpe.NombreDestinatario,
                                             Monto = sinpe.Monto,
                                             Descripcion = sinpe.Descripcion,
                                             FechaDeRegistro = sinpe.FechaDeRegistro,
                                             Estado = sinpe.Estado
                                         }).ToList();
            return sinpesEnBd;
        }
    }
}