using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.EditarCajas
{
    public interface IEditarCajasAD
    {
        int Editar(CajaDto cajaParaEditar);
        bool ExisteTelefonoActivoEnOtraCaja(string telefono, int idCaja);
        bool ExisteNombreEnComercio(string nombre, int idComercio, int idCaja);
    }
}
