using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.ConfiguracionComercio.EditarConfiguracionComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.ConfiguracionComercio;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.ConfiguracionComercio.EditarConfiguracionComercio
{
    public class EditarConfiguracionComercioAD : IEditarConfiguracionComercioAD
    {
        private readonly Contexto _contexto;

        public EditarConfiguracionComercioAD()
        {
            _contexto = new Contexto();
        }

        public int Editar(ConfiguracionComercioDto configuracionComercioParaEditar)
        {
            ConfiguracionComercioEntidad configuracionExistente = _contexto.ConfiguracionComercios.Where(configuracionEnBd => configuracionEnBd.IdComercio == configuracionComercioParaEditar.IdComercio).FirstOrDefault();

            if (configuracionExistente != null)
            {
                configuracionExistente.TipoConfiguracion = configuracionComercioParaEditar.TipoConfiguracion;
                configuracionExistente.Comision = configuracionComercioParaEditar.Comision;
                configuracionExistente.FechaDeModificacion = configuracionComercioParaEditar.FechaDeModificacion;
                configuracionExistente.Estado = configuracionComercioParaEditar.Estado;
                int cantidadRegistrosAfectados = _contexto.SaveChanges();
                return cantidadRegistrosAfectados;
            }
            return 0;
        }
    }
}