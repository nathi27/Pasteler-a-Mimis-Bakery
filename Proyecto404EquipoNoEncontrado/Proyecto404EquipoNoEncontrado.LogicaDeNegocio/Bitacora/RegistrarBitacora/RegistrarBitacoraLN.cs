using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.General.Fechas;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.General.Fechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Bitacora.RegistrarBitacora
{
    public class RegistrarBitacoraLN : IRegistrarBitacoraLN
    {
        private readonly IRegistrarBitacoraAD _registrarBitacoraAD;
        private readonly IFecha _fecha;

        public RegistrarBitacoraLN() 
        {
            _registrarBitacoraAD = new RegistrarBitacoraAD();
            _fecha = new Fechas();
        }

        public int Registrar(BitacoraDto bitacora)
        {
            if (bitacora.StackTrace == null)
                bitacora.StackTrace = "";

            bitacora.FechaDeEvento = _fecha.ObtenerFechaActual();
            int cantidadRegistrosAfectados = _registrarBitacoraAD.Registrar(bitacora);
            return cantidadRegistrosAfectados;
        }
    }
}
