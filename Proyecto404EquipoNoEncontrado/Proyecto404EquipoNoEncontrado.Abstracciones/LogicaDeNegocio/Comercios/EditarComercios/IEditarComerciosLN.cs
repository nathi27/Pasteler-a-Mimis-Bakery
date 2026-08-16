using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Comercios.EditarComercios
{
    public interface IEditarComerciosLN
    {
        ModeloResultadoOperacionComercioDto Editar(ComercioDto comercioParaEditar);
    }
}