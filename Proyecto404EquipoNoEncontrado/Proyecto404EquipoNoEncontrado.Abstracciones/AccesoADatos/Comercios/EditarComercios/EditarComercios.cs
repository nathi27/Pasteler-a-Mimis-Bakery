using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.EditarComercios
{
    public abstract class EditarComerciosBase  
    {
        public abstract ComercioDto ObtenerPorId(int id);
        public abstract void Editar(ComercioEditDTO comercioParaEditar);
        public abstract bool ExisteIdentificacionEnOtroComercio(string identificacion, int idComercio);
    }
}