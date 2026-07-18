using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.AgregarComercios
{
    public interface IAgregarComerciosAD
    {
        int Agregar(ComercioDto elComercioParaGuardar);
        bool ExisteComercio(string identificacion);
    }
}
