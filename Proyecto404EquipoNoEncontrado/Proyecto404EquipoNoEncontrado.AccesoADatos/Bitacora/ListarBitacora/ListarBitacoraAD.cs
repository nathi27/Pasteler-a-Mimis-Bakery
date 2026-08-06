using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Bitacora.ListarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Bitacora.ListarBitacora
{
    public class ListarBitacoraAD : IListarBitacoraAD
    {
        private readonly Contexto _contexto;

        public ListarBitacoraAD()
        {
            _contexto = new Contexto();
        }

        public List<BitacoraDto> Obtener()
        {
            List<BitacoraDto> bitacora = (from bitacoraEnDb in _contexto.Bitacora
                                          orderby bitacoraEnDb.IdEvento descending
                                          select new  BitacoraDto
                                          {
                                              IdEvento = bitacoraEnDb.IdEvento,
                                              TablaDeEvento = bitacoraEnDb.TablaDeEvento,
                                              TipoDeEvento = bitacoraEnDb.TipoDeEvento,
                                              FechaDeEvento = bitacoraEnDb.FechaDeEvento,
                                              DescripcionDeEvento = bitacoraEnDb.DescripcionDeEvento,
                                              StackTrace = bitacoraEnDb.StackTrace,
                                              DatosAnteriores = bitacoraEnDb.DatosAnteriores,
                                              DatosPosteriores = bitacoraEnDb.DatosPosteriores
                                          }).ToList(); ;
            return bitacora;
        }
    }
}
