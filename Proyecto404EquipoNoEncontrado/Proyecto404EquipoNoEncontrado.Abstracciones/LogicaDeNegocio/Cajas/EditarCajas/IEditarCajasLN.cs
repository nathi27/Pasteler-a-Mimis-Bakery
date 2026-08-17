using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.EditarCajas
{
    public interface IEditarCajasLN
    {
        ModeloResultadoOperacionCajaDto Editar(CajaDto laCajaParaModificar);
    }
}
