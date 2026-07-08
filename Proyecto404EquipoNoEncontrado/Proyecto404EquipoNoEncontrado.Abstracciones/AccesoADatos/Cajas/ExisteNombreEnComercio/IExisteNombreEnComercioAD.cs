using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.ExisteNombreEnComercio
{
    public interface IExisteNombreEnComercioAD
    {
        bool ExisteNombreEnComercio(string nombre, int idComercio);
        bool ExisteNombreEnComercio(string nombre, int idComercio, int idCajaAExcluir);
    }
}
