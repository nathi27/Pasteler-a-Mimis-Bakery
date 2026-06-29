using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.EditarCajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.EditarCajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.EditarCajas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.EditarCajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.EditarCajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.EditarCajas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas.EditarCajas
{
    public class EditarCajasLN : IEditarCajasLN
    {

        private readonly IEditarCajasAD _editarCajasAD;

        public EditarCajasLN()
        {
            _editarCajasAD = new EditarCajasAD();
        }

        public int Editar(CajaDto laCajaParaModificar)
        {
            if (_editarCajasAD.ExisteNombreEnComercio(
                laCajaParaModificar.Nombre,
                laCajaParaModificar.IdComercio,
                laCajaParaModificar.IdCaja))
            {
                throw new Exception("El nombre de la caja ya está en uso en este comercio.");
            }
            else if (_editarCajasAD.ExisteTelefonoActivoEnOtraCaja(
                laCajaParaModificar.TelefonoSINPE,
                laCajaParaModificar.IdCaja))
            {
                throw new Exception("El teléfono SINPE ya se encuentra activo en otra caja registrada.");
            }

            laCajaParaModificar.FechaDeModificacion = DateTime.Now;
            int cantidadRegistrosAfectados = _editarCajasAD.Editar(laCajaParaModificar);

            return cantidadRegistrosAfectados;
        }
    }
}