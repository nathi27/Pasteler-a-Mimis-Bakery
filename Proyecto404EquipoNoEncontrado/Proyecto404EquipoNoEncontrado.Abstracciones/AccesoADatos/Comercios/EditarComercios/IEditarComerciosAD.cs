using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.EditarComercios
{
    public interface IEditarComerciosAD
    {
        int Editar(ComercioDto comercioParaEditar);
    }
}