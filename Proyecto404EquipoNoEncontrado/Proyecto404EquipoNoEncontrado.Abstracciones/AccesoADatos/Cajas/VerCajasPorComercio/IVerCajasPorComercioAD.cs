using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.VerCajasPorComercio
{
    public interface IVerCajasPorComercioAD
    {
        List<CajaDto> ObtenerLasCajasPorComercio(int idComercio);
        int Agregar(CajaDto elInventarioParaGuardar);
        bool ExisteNombreEnComercio(string nombre, int idComercio);
        bool ExisteTelefonoActivo(string telefono);
        CajaDto ObtenerCajaPorId(int idCaja);
        void Editar(CajaDto laCajaParaModificar);
        bool ExisteTelefonoActivoEnOtraCaja(string telefono, int idCaja);
    }
}

