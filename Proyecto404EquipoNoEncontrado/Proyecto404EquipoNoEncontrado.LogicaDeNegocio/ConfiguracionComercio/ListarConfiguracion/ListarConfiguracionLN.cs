using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.ObtenerNombreComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.ConfiguracionComercio.ListarConfiguracion;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ConfiguracionComercio.ListarConfiguracion;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ConfiguracionComercio.ObtenerEstadoEnProsa;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.ConfiguracionComercio.ObtenerTipoConfiguracionEnProsa;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ConfiguracionComercio;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Comercios.ObtenerNombreComercio;
using Proyecto404EquipoNoEncontrado.AccesoADatos.ConfiguracionComercio.ListarConfiguracion;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.ConfiguracionComercio.ObtenerEstadoEnProsa;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.ConfiguracionComercio.ObtenerTipoConfiguracionEnProsa;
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
        private readonly IObtenerNombreComercioAD _obtenerNombreComercioAD;
        private readonly IObtenerEstadoEnProsaLN _obtenerEstadoEnProsaLN;
        private readonly IObtenerTipoConfiguracionEnProsaLN _obtenerTipoConfiguracionEnProsaLN;

        public ListarConfiguracionLN()
        {
            _listarConfiguracionAD = new ListarConfiguracionAD();
            _obtenerNombreComercioAD = new ObtenerNombreComercioAD();
            _obtenerEstadoEnProsaLN = new ObtenerEstadoEnProsaLN();
            _obtenerTipoConfiguracionEnProsaLN = new ObtenerTipoConfiguracionEnProsaLN();
        }

        public ConfiguracionComercioDto ObtenerConfiguracionPorId(int id)
        {
            ConfiguracionComercioDto configuracionComercio = _listarConfiguracionAD.ObtenerConfiguracionPorId(id);
            if (configuracionComercio == null)
            {
                return null;
            }
            configuracionComercio.NombreComercio = _obtenerNombreComercioAD.ObtenerNombreComercio(configuracionComercio.IdComercio);
            configuracionComercio.EstadoEnProsa = _obtenerEstadoEnProsaLN.ObtenerEstadoEnProsa(configuracionComercio.Estado);
            configuracionComercio.TipoConfiguracionEnProsa = _obtenerTipoConfiguracionEnProsaLN.ObtenerTipoConfiguracionEnProsa(configuracionComercio.TipoConfiguracion);
            configuracionComercio.PorcentajeComision = ObtenerPorcentajeComision(configuracionComercio.Comision);
            return configuracionComercio;
        }

        private string ObtenerPorcentajeComision(int comision)
        {
            string porcentajeComision = comision.ToString() + "%";
            return porcentajeComision;
        }
    }
}