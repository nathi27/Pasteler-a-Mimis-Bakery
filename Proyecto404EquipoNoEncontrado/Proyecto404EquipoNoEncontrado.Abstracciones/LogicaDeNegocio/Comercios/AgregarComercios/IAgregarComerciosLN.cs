using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Comercios.AgregarComercios
{
    public interface IAgregarComerciosLN
    {
        ModeloResultadoOperacionComercioDto Agregar(ComercioDto elComercioParaGuardar);
    }
}
