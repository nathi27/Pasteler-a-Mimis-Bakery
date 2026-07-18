using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.ContarCajasActivasPorComercio
{
    public interface IContarCajasActivasPorComercioLN
    {
        int ContarCajasActivasPorComercio(int idComercio);
    }
}
