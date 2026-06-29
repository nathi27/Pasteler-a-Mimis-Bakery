 using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.VerCajasPorComercio
{
    public interface IObtenerCajasPorComercioLN
    {
        List<CajaDto> ObtenerLasCajasPorComercio(int idComercio);
        
    }
}
