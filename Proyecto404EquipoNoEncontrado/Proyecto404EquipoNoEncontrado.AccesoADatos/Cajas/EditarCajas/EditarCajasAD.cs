using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.EditarCajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.EditarCajas
{
    public class EditarCajasAD : IEditarCajasAD
    {
        private readonly Contexto elContexto;

        public EditarCajasAD()
        {
            elContexto = new Contexto();
        }

        public CajaDto ObtenerCajaPorId(int idCaja)
        {
            CajaDto elResultadoCaja = (from laCaja in elContexto.Cajas
                                       where laCaja.IdCaja == idCaja
                                       select new CajaDto
                                       {
                                           IdCaja = laCaja.IdCaja,
                                           IdComercio = laCaja.IdComercio,
                                           Nombre = laCaja.Nombre,
                                           Descripcion = laCaja.Descripcion,
                                           TelefonoSINPE = laCaja.TelefonoSINPE,
                                           FechaDeRegistro = laCaja.FechaDeRegistro,
                                           FechaDeModificacion = laCaja.FechaDeModificacion,
                                           Estado = laCaja.Estado
                                       }).FirstOrDefault();

            return elResultadoCaja;
        }

        public void Editar(CajaDto laCajaParaModificar)
        {
            CajasEntidad laCajaEnBaseDeDatos = elContexto.Cajas.Find(laCajaParaModificar.IdCaja);

            if (laCajaEnBaseDeDatos != null)
            {
                laCajaEnBaseDeDatos.Nombre = laCajaParaModificar.Nombre;
                laCajaEnBaseDeDatos.Descripcion = laCajaParaModificar.Descripcion;
                laCajaEnBaseDeDatos.TelefonoSINPE = laCajaParaModificar.TelefonoSINPE;
                laCajaEnBaseDeDatos.FechaDeModificacion = laCajaParaModificar.FechaDeModificacion;
                laCajaEnBaseDeDatos.Estado = laCajaParaModificar.Estado;

                elContexto.SaveChanges();
            }
        }

        public bool ExisteTelefonoActivoEnOtraCaja(string telefono, int idCaja)
        {
            bool elResultado = elContexto.Cajas.Any(laCaja => laCaja.TelefonoSINPE == telefono && laCaja.Estado == true && laCaja.IdCaja != idCaja);
            return elResultado;
        }
    }
}