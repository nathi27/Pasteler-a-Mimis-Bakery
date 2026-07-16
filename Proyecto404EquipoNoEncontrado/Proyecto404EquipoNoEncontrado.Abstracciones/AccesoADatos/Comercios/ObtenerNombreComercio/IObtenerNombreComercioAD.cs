using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.ObtenerNombreComercio
{
    public interface IObtenerNombreComercioAD
    {
        string ObtenerNombreComercio(int idComercio);
    }
}
