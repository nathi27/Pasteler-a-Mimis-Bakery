using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.ObtenerCajaConTelefono;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Sinpes.RegistrarSinpe;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.General.Fechas;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Sinpes.RegistrarSinpe;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Sinpes;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.ObtenerCajaConTelefono;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Sinpes.RegistrarSinpe;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.General.Fechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Sinpes.RegistrarSinpe
{
    public class RegistrarSinpeLN : IRegistrarSinpeLN
    {
        private readonly IRegistrarSinpeAD _registrarSinpeAD;
        private readonly IObtenerCajaConTelefonoAD _obtenerCajaConTelefonoAD;
        private readonly IFecha _fecha;

        public RegistrarSinpeLN()
        {
            _registrarSinpeAD = new RegistrarSinpeAD();
            _obtenerCajaConTelefonoAD = new ObtenerCajaConTelefonoAD();
            _fecha = new Fechas();
        }

        public int RegistrarSinpe(SinpeDto sinpeParaGuardar)
        {
            try
            {
                CajaDto cajaAsociadaATelefono = _obtenerCajaConTelefonoAD.Obtener(sinpeParaGuardar.TelefonoDestinatario);

                if(cajaAsociadaATelefono == null)
                {
                    throw new Exception("El teléfono no está asociado a ninguna caja.");
                }

                if (!cajaAsociadaATelefono.Estado)
                {
                    throw new Exception("La caja está inactiva.");
                }


                sinpeParaGuardar.FechaDeRegistro = _fecha.ObtenerFechaActual();
                sinpeParaGuardar.Estado = ObtenerEstado();
                sinpeParaGuardar.NombreDestinatario = cajaAsociadaATelefono.Nombre;
                int cantidadRegistrosAfectados = _registrarSinpeAD.RegistrarSinpe(sinpeParaGuardar);
                return cantidadRegistrosAfectados;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al registrar sinpe: " + ex.Message);
            }
        }

        private bool ObtenerEstado()
        {
            return false;
        }
    }
}
