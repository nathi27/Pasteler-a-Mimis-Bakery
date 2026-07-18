using Newtonsoft.Json;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Sinpes.SincronizarSinpe;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Sinpes.ObtenerSinpePorId;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Sinpes.SincronizarSinpe;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Sinpes;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Sinpes.SincronizarSinpe;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Sinpes.ObtenerSinpePorId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Sinpes.SincronizarSinpe
{
    public class SincronizarSinpeLN : ISincronizarSinpeLN
    {
        private readonly ISincronizarSinpeAD _sincronizarSinpeAD;
        private readonly IObtenerSinpePorIdLN _obtenerSinpePorIdLN;
        private readonly IRegistrarBitacoraLN _registrarBitacoraLN;

        public SincronizarSinpeLN()
        {
            _sincronizarSinpeAD = new SincronizarSinpeAD();
            _obtenerSinpePorIdLN = new ObtenerSinpePorIdLN();
            _registrarBitacoraLN = new RegistrarBitacoraLN();
        }

        public int Sincronizar(int idSinpe)
        {
            try
            {
                SinpeDto sinpeActual = _obtenerSinpePorIdLN.ObtenerSinpePorId(idSinpe);

                if (sinpeActual == null)
                    throw new Exception("El SINPE no existe.");

                if (sinpeActual.Estado)
                    throw new Exception("El SINPE ya fue sincronizado previamente.");

                string datosAntes = JsonConvert.SerializeObject(sinpeActual);

                int cantidadRegistrosAfectados = _sincronizarSinpeAD.Sincronizar(idSinpe);

                if (cantidadRegistrosAfectados <= 0)
                    throw new Exception("No se pudo sincronizar el SINPE en la base de datos.");

                sinpeActual.Estado = true;
                string datosDespues = JsonConvert.SerializeObject(sinpeActual);

                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "Sinpe",
                    TipoDeEvento = "Editar",
                    DescripcionDeEvento = "Se sincronizó un pago SINPE",
                    StackTrace = "",
                    DatosAnteriores = datosAntes,
                    DatosPosteriores = datosDespues
                });

                return cantidadRegistrosAfectados;
            }
            catch (Exception ex)
            {
                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "Sinpe",
                    TipoDeEvento = "Error",
                    DescripcionDeEvento = ex.Message,
                    StackTrace = ex.StackTrace,
                    DatosAnteriores = null,
                    DatosPosteriores = null
                });

                throw;
            }
        }
    }
}
