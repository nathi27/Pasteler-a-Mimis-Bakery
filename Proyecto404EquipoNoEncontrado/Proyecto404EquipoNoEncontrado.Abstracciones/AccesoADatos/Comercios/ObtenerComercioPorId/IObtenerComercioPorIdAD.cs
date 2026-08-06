using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;


namespace Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.ObtenerComercioPorId 
{
    public interface IObtenerComercioPorIdAD  
    {
        ComercioDto ObtenerPorId(int id);
    }
}

