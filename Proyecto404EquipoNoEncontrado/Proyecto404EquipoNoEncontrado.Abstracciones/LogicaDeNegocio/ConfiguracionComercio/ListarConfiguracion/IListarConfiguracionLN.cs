using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ConfiguracionComercio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ConfiguracionComercio.ListarConfiguracion
{
    public interface IListarConfiguracionLN
    {
        ConfiguracionComercioDto ObtenerConfiguracionPorId(int id);
    }
}
