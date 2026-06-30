using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.RegistrarCajas
{
    public interface IRegistrarCajasAD
    {
        int Agregar(CajaDto laCajadaParaGuardar);

        bool ExisteNombreEnComercio(string nombre, int idComercio);

        bool ExisteTelefonoActivo(string telefono);
    }
}
