using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ConfiguracionComercio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.ConfiguracionComercio.ListarConfiguracion
{
    public interface IListarConfiguracionAD
    {
        ConfiguracionComercioDto ObtenerConfiguracionPorId(int id);
    }
}
