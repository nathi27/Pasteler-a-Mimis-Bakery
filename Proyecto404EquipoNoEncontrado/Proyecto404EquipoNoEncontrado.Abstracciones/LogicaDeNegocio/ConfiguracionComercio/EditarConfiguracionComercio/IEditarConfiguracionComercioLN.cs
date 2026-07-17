using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ConfiguracionComercio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ConfiguracionComercio.EditarConfiguracionComercio
{
    public interface IEditarConfiguracionComercioLN
    {
        int Editar(ConfiguracionComercioDto configuracionComercioParaEditar);
    }
}
