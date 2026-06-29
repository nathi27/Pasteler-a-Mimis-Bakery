using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.EditarComercios
{
    public interface IEditarComerciosAD
    {
        ComercioDto ObtenerPorId(int id);

        void Editar(ComercioEditDTO comercioParaEditar);

        bool ExisteIdentificacionEnOtroComercio(string identificacion, int idComercio);
    }
}