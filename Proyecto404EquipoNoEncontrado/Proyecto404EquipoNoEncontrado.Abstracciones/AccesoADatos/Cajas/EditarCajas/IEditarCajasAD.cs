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
        bool ExisteTelefonoActivoEnOtraCaja(string telefonoSINPE, int idCaja);
        CajaDto ObtenerCajaPorId(int idCaja);
    }
}
