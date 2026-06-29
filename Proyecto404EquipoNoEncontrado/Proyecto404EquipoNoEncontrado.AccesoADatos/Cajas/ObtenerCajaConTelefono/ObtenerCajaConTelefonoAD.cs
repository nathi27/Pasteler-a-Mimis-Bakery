using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.ObtenerCajaConTelefono;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.ObtenerCajaConTelefono
{
    public class ObtenerCajaConTelefonoAD : IObtenerCajaConTelefonoAD
    {
        private readonly Contexto _contexto;

        public ObtenerCajaConTelefonoAD()
        {
            _contexto = new Contexto();
        }

        public CajaDto Obtener(string telefono)
        {
            CajaDto cajaAsociadaATelefono = (from caja in _contexto.Cajas
                                            where caja.TelefonoSINPE == telefono
                                            select new CajaDto
                                            {
                                                IdCaja = caja.IdCaja,
                                                IdComercio = caja.IdComercio,
                                                Nombre = caja.Nombre,
                                                Descripcion = caja.Descripcion,
                                                TelefonoSINPE = caja.TelefonoSINPE,
                                                FechaDeModificacion = caja.FechaDeModificacion,
                                                Estado = caja.Estado
                                             }).FirstOrDefault();
            return cajaAsociadaATelefono;
        }
    }
}
