using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Comercios.ObtenerComercioPorId;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Comercios.ObtenerComercioPorId;
using System;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Comercios.ObtenerComercioPorId
{
    public class ObtenerComercioPorIdLN : IObtenerComercioPorIdLN
    {
        private readonly ObtenerComercioPorIdAD _obtenerComercioPorIdAD;

        public ObtenerComercioPorIdLN()
        {
            _obtenerComercioPorIdAD = new ObtenerComercioPorIdAD();
        }

        public ComercioDto ObtenerPorId(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del comercio debe ser mayor a cero.");

            return _obtenerComercioPorIdAD.ObtenerPorId(id);
        }
    }
}