using Newtonsoft.Json;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.EditarCajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.EditarCajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.ObtenerCajaPorId;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.ExisteTelefonoActivo;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.ExisteNombreEnComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.ContarCajasActivasPorComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.EditarCajas;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas.ObtenerCajaPorId;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas.ExisteTelefonoActivo;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas.ExisteNombreEnComercio;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas.ContarCajasActivasPorComercio;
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
        private readonly IExisteTelefonoActivoLN _existeTelefonoActivoLN;
        private readonly IExisteNombreEnComercioLN _existeNombreEnComercioLN;
        private readonly IContarCajasActivasPorComercioLN _contarCajasActivasPorComercioLN;

        public EditarCajasLN()
        {
            _editarCajasAD = new EditarCajasAD();
            _registrarBitacoraLN = new RegistrarBitacoraLN();
            _obtenerCajaPorId = new ObtenerCajaPorIdLN();
            _existeTelefonoActivoLN = new ExisteTelefonoActivoLN();
            _existeNombreEnComercioLN = new ExisteNombreEnComercioLN();
            _contarCajasActivasPorComercioLN = new ContarCajasActivasPorComercioLN();
        }

        public int Editar(CajaDto laCajaParaModificar)
        {
            try
            {
                CajaDto cajaActual = _obtenerCajaPorId.ObtenerCajaPorId(laCajaParaModificar.IdCaja);

                if (cajaActual == null)
                    throw new Exception("La caja no existe.");

                string datosAntes = JsonConvert.SerializeObject(cajaActual);

                if (_existeNombreEnComercioLN.ExisteNombreEnComercio(
                    laCajaParaModificar.Nombre,
                    laCajaParaModificar.IdComercio,
                    laCajaParaModificar.IdCaja))
                {
                    throw new Exception("El nombre de la caja ya está en uso en este comercio.");
                }

                if (_existeTelefonoActivoLN.ExisteTelefonoActivo(
                    laCajaParaModificar.TelefonoSINPE,
                    laCajaParaModificar.IdCaja))
                {
                    throw new Exception("El teléfono SINPE ya se encuentra activo en otra caja registrada.");
                }

                if (cajaActual.Estado && !laCajaParaModificar.Estado)
                {
                    int cantidadCajasActivas = _contarCajasActivasPorComercioLN
                        .ContarCajasActivasPorComercio(laCajaParaModificar.IdComercio);

                    if (cantidadCajasActivas <= 1)
                    {
                        throw new Exception("El comercio debe tener al menos una caja activa para recibir dinero.");
                    }
                }

                laCajaParaModificar.FechaDeModificacion = DateTime.Now;
                int cantidadRegistrosAfectados = _editarCajasAD.Editar(laCajaParaModificar);

                string datosDespues = JsonConvert.SerializeObject(laCajaParaModificar);

                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "Cajas",
                    TipoDeEvento = "Editar",
                    DescripcionDeEvento = "Se editó una caja",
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
                    TablaDeEvento = "Cajas",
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