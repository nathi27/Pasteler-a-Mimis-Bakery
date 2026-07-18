using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.ConfiguracionComercio.ObtenerConfiguracionPorIdComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ConfiguracionComercio;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.ConfiguracionComercio.ObtenerConfiguracionPorIdComercio
{
    public class ObtenerConfiguracionPorIdComercioAD : IObtenerConfiguracionPorIdComercioAD
    {
        private readonly Contexto _contexto;

        public ObtenerConfiguracionPorIdComercioAD()
        {
            _contexto = new Contexto();
        }

        public ConfiguracionComercioDto ObtenerConfiguracionPorId(int id)
        {
            ConfiguracionComercioDto configuracionComercio = (from configuracion in _contexto.ConfiguracionComercios
                                                              where configuracion.IdComercio == id
                                                              select new ConfiguracionComercioDto
                                                              {
                                                                  IdConfiguracion = configuracion.IdConfiguracion,
                                                                  IdComercio = configuracion.IdComercio,
                                                                  TipoConfiguracion = configuracion.TipoConfiguracion,
                                                                  Comision = configuracion.Comision,
                                                                  FechaDeRegistro = configuracion.FechaDeRegistro,
                                                                  FechaDeModificacion = configuracion.FechaDeModificacion,
                                                                  Estado = configuracion.Estado
                                                              }).FirstOrDefault();
            return configuracionComercio;
        }
    }
}
