using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.ConfiguracionComercio.AgregarConfiguracionComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ConfiguracionComercio;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.ConfiguracionComercio.AgregarConfiguracionComercio
{
    public class AgregarConfiguracionComercioAD : IAgregarConfiguracionComercioAD
    {
        private readonly Contexto _contexto;

        public AgregarConfiguracionComercioAD()
        {
            _contexto = new Contexto();
        }

        public int AgregarConfiguracionComercio(ConfiguracionComercioDto configuracionComercioParaGuardar)
        {
            ConfiguracionComercioEntidad configuracionComercioEntidad = MapearADominio(configuracionComercioParaGuardar);
            _contexto.ConfiguracionComercios.Add(configuracionComercioEntidad);
            _contexto.SaveChanges();
            int idConfiguracionComercioAgregada = configuracionComercioEntidad.IdConfiguracion;
            return idConfiguracionComercioAgregada;
        }

        private ConfiguracionComercioEntidad MapearADominio(ConfiguracionComercioDto configuracionComercioParaGuardar)
        {
            return new ConfiguracionComercioEntidad
            {
                IdConfiguracion = configuracionComercioParaGuardar.IdConfiguracion,
                IdComercio = configuracionComercioParaGuardar.IdComercio,
                TipoConfiguracion = configuracionComercioParaGuardar.TipoConfiguracion,
                Comision = configuracionComercioParaGuardar.Comision,
                FechaDeRegistro = configuracionComercioParaGuardar.FechaDeRegistro,
                FechaDeModificacion = configuracionComercioParaGuardar.FechaDeModificacion,
                Estado = configuracionComercioParaGuardar.Estado
            };
        }
    }
}
