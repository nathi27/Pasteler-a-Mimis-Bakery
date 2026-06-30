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

        public int Editar(CajaDto cajaParaEditar)
        {
            CajasEntidad cajaExistente = elContexto.Cajas.Where(cajaEnBd => cajaEnBd.IdCaja == cajaParaEditar.IdCaja).FirstOrDefault();

            if (cajaExistente != null)
            {
                cajaExistente.IdComercio = cajaParaEditar.IdComercio;
                cajaExistente.Nombre = cajaParaEditar.Nombre;
                cajaExistente.Descripcion = cajaParaEditar.Descripcion;
                cajaExistente.TelefonoSINPE = cajaParaEditar.TelefonoSINPE;
                cajaExistente.FechaDeModificacion = cajaParaEditar.FechaDeModificacion;
                cajaExistente.Estado = cajaParaEditar.Estado;
                int cantidadRegistrosAfectados = elContexto.SaveChanges();
                return cantidadRegistrosAfectados;
            }
            return 0;
        }

        public bool ExisteTelefonoActivoEnOtraCaja(string telefono, int idCaja)
        {
            bool elResultado = elContexto.Cajas.Any(laCaja => laCaja.TelefonoSINPE == telefono && laCaja.Estado == true && laCaja.IdCaja != idCaja);
            return elResultado;
        }

        public bool ExisteNombreEnComercio(string nombre, int idComercio, int idCaja)
        {
            bool elResultado = elContexto.Cajas.Any(laCaja => laCaja.Nombre.ToLower() == nombre.ToLower() && laCaja.IdComercio == idComercio && laCaja.IdCaja != idCaja);
            return elResultado;
        }
    }
}