using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Sinpes.ObtenerSinpePorId;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Sinpes;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Sinpes.ObtenerSinpePorId
{
    public class ObtenerSinpePorIdAD : IObtenerSinpePorIdAD
    {
        private readonly Contexto _contexto;

        public ObtenerSinpePorIdAD()
        {
            _contexto = new Contexto();
        }

        public SinpeDto ObtenerSinpePorId(int idSinpe)
        {
            SinpeDto sinpeBuscado = (from sinpe in _contexto.Sinpes
                                     where sinpe.IdSinpe == idSinpe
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
                                     }).FirstOrDefault();
            return sinpeBuscado;
        }
    }
}
