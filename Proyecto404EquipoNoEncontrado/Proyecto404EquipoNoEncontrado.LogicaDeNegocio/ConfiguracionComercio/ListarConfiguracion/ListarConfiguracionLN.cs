using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.ConfiguracionComercio.ListarConfiguracion;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ConfiguracionComercio.ListarConfiguracion;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ConfiguracionComercio;
using Proyecto404EquipoNoEncontrado.AccesoADatos.ConfiguracionComercio.ListarConfiguracion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.ConfiguracionComercio.ListarConfiguracion
{
    public class ListarConfiguracionLN : IListarConfiguracionLN
    {
        private readonly IListarConfiguracionAD _listarConfiguracionAD;

        public ListarConfiguracionLN()
        {
            _listarConfiguracionAD = new ListarConfiguracionAD();
        }

        public ConfiguracionComercioDto ObtenerConfiguracionPorId(int id)
        {
            ConfiguracionComercioDto configuracionComercio = _listarConfiguracionAD.ObtenerConfiguracionPorId(id);
            if (configuracionComercio == null)
            {
                return null;
            }
            return configuracionComercio;
        }
    }
}
