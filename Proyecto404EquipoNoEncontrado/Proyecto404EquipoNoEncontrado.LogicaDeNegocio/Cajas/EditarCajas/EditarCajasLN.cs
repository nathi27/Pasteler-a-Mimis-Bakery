using Newtonsoft.Json;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.EditarCajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.EditarCajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.ObtenerCajaPorId;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.EditarCajas;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas.ObtenerCajaPorId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas.EditarCajas
{
    public class EditarCajasLN : IEditarCajasLN
    {

        private readonly IEditarCajasAD _editarCajasAD;
        private readonly IRegistrarBitacoraLN _registrarBitacoraLN;
        private readonly IObtenerCajaPorIdLN _obtenerCajaPorId;

        public EditarCajasLN()
        {
            _editarCajasAD = new EditarCajasAD();
            _registrarBitacoraLN = new RegistrarBitacoraLN();
            _obtenerCajaPorId = new ObtenerCajaPorIdLN();
        }

        public int Editar(CajaDto laCajaParaModificar)
        {
            try
            {
                CajaDto cajaActual = _obtenerCajaPorId.ObtenerCajaPorId(laCajaParaModificar.IdCaja);

                if (cajaActual == null)
                    throw new Exception("La caja no existe.");

                string datosAntes = JsonConvert.SerializeObject(cajaActual);

                if (_editarCajasAD.ExisteNombreEnComercio(
                    laCajaParaModificar.Nombre,
                    laCajaParaModificar.IdComercio,
                    laCajaParaModificar.IdCaja))
                {
                    throw new Exception("El nombre de la caja ya está en uso en este comercio.");
                }
                else if (_editarCajasAD.ExisteTelefonoActivoEnOtraCaja(
                    laCajaParaModificar.TelefonoSINPE,
                    laCajaParaModificar.IdCaja))
                {
                    throw new Exception("El teléfono SINPE ya se encuentra activo en otra caja registrada.");
                }

                laCajaParaModificar.FechaDeModificacion = DateTime.Now;
                int cantidadRegistrosAfectados = _editarCajasAD.Editar(laCajaParaModificar);

                string datosDespues = JsonConvert.SerializeObject(laCajaParaModificar);

                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "Cajas",
                    TipoDeEvento = "Editar",
                    DescripcionDeEvento = "Se editó una caja",
                    DatosAnteriores = datosAntes,
                    DatosPosteriores = datosDespues
                });

                return cantidadRegistrosAfectados;
            }
            catch (Exception ex)
            {
                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "Cajas",
                    TipoDeEvento = "Error",
                    DescripcionDeEvento = ex.Message,
                    StackTrace = "",
                    DatosAnteriores = null,
                    DatosPosteriores = null
                });

                throw;
            }
        }
    }
}