using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Bitacora.RegistrarBitacora
{
    public class RegistrarBitacoraAD : IRegistrarBitacoraAD
    {
        private readonly Contexto _contexto;

        public RegistrarBitacoraAD()
        {
            _contexto = new Contexto();
        }

        public int Registrar(BitacoraDto bitacora)
        {
            BitacoraEntidad bitacoraEntidad = MapearADominio(bitacora);
            _contexto.Bitacora.Add(bitacoraEntidad);
            int cantidadRegistrosAfectados = _contexto.SaveChanges();
            return cantidadRegistrosAfectados;
        }

        private BitacoraEntidad MapearADominio(BitacoraDto bitacora)
        {
            return new BitacoraEntidad
            {
                IdEvento = bitacora.IdEvento,
                TablaDeEvento = bitacora.TablaDeEvento,
                TipoDeEvento = bitacora.TipoDeEvento,
                FechaDeEvento = bitacora.FechaDeEvento,
                DescripcionDeEvento = bitacora.DescripcionDeEvento,
                StackTrace = bitacora.StackTrace,
                DatosAnteriores = bitacora.DatosAnteriores,
                DatosPosteriores = bitacora.DatosPosteriores
            };
        }

    }
}
