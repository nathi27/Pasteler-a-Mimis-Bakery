using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Comercios.ObtenerComercioPorId
{
    public interface IObtenerComercioPorIdLN
    {
        ComercioDto ObtenerPorId(int id);
    }
}