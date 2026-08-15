// Ubicación: Proyecto404EquipoNoEncontrado.LogicaDeNegocio/Bitacora/RegistrarBitacora/RegistrarBitacoraLN.cs
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.General.Fechas;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.General.Fechas;
using System;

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
            if (string.IsNullOrEmpty(bitacora.StackTrace))
            {
                bitacora.StackTrace = "Sin información de stack trace";
            }

            if (!string.IsNullOrEmpty(bitacora.TablaDeEvento) && bitacora.TablaDeEvento.Length > 20)
            {
                bitacora.TablaDeEvento = bitacora.TablaDeEvento.Substring(0, 20);
            }

            if (!string.IsNullOrEmpty(bitacora.TipoDeEvento) && bitacora.TipoDeEvento.Length > 20)
            {
                bitacora.TipoDeEvento = bitacora.TipoDeEvento.Substring(0, 20);
            }

            if (string.IsNullOrEmpty(bitacora.DescripcionDeEvento))
            {
                bitacora.DescripcionDeEvento = "Evento sin descripción";
            }

            bitacora.FechaDeEvento = _fecha.ObtenerFechaActual();
            int cantidadRegistrosAfectados = _registrarBitacoraAD.Registrar(bitacora);
            return cantidadRegistrosAfectados;
        }
    }
}