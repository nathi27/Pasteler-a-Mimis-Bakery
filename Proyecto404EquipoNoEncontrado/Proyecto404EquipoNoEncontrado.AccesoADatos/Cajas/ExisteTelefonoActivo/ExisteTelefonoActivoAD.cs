using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.ExisteTelefonoActivo;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.ExisteTelefonoActivo
{
    public class ExisteTelefonoActivoAD : IExisteTelefonoActivoAD
    {
        private readonly Contexto elContexto;

        public ExisteTelefonoActivoAD()
        {
            elContexto = new Contexto();
        }

        public bool ExisteTelefonoActivo(string telefono)
        {
            bool elResultado = elContexto.Cajas.Any(laCaja => 
                laCaja.TelefonoSINPE == telefono && 
                laCaja.Estado == true);
            return elResultado;
        }

        public bool ExisteTelefonoActivo(string telefono, int idCajaAExcluir)
        {
            bool elResultado = elContexto.Cajas.Any(laCaja => 
                laCaja.TelefonoSINPE == telefono && 
                laCaja.Estado == true &&
                laCaja.IdCaja != idCajaAExcluir);
            return elResultado;
        }
    }
}
