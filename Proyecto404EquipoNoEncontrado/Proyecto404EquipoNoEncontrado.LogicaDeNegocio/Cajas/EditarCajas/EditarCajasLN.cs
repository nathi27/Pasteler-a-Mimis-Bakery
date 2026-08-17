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
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.General.Fechas;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.General.Fechas;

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
        private readonly IFecha _fecha;

        public EditarCajasLN()
        {
            _editarCajasAD = new EditarCajasAD();
            _registrarBitacoraLN = new RegistrarBitacoraLN();
            _obtenerCajaPorId = new ObtenerCajaPorIdLN();
            _existeTelefonoActivoLN = new ExisteTelefonoActivoLN();
            _existeNombreEnComercioLN = new ExisteNombreEnComercioLN();
            _contarCajasActivasPorComercioLN = new ContarCajasActivasPorComercioLN();
            _fecha = new Fechas();
        }

        public ModeloResultadoOperacionCajaDto Editar(CajaDto laCajaParaModificar)
        {
            try
            {
                CajaDto cajaActual = _obtenerCajaPorId.ObtenerCajaPorId(laCajaParaModificar.IdCaja);

                if (cajaActual == null)
                {
                    return new ModeloResultadoOperacionCajaDto
                    {
                        EsValido = false,
                        MensajeDeValidacion = "La caja que intenta modificar no existe.",
                        Id = cajaActual.IdCaja,
                        RegistrosAfectados = 0,
                    };
                }

                string datosAntes = JsonConvert.SerializeObject(cajaActual);

                if (_existeNombreEnComercioLN.ExisteNombreEnComercio(
                    laCajaParaModificar.Nombre,
                    laCajaParaModificar.IdComercio,
                    laCajaParaModificar.IdCaja))
                {
                    return new ModeloResultadoOperacionCajaDto
                    {
                        EsValido = false,
                        MensajeDeValidacion = "Ya existe una caja con el mismo nombre en este comercio.",
                        Id = laCajaParaModificar.IdCaja,
                        RegistrosAfectados = 0,
                    };
                }

                if (_existeTelefonoActivoLN.ExisteTelefonoActivo(
                    laCajaParaModificar.TelefonoSINPE,
                    laCajaParaModificar.IdCaja))
                {
                    return new ModeloResultadoOperacionCajaDto
                    {
                        EsValido = false,
                        MensajeDeValidacion = "Ya existe una caja con el mismo número de teléfono activo.",
                        Id = laCajaParaModificar.IdCaja,
                        RegistrosAfectados = 0,
                    };
                }

                if (cajaActual.Estado && !laCajaParaModificar.Estado)
                {
                    int cantidadCajasActivas = _contarCajasActivasPorComercioLN
                        .ContarCajasActivasPorComercio(laCajaParaModificar.IdComercio);

                    if (cantidadCajasActivas <= 1)
                    {
                        return new ModeloResultadoOperacionCajaDto
                        {
                            EsValido = false,
                            MensajeDeValidacion = "No se puede desactivar la caja porque el comercio necesita al menos 1 caja activa.",
                            Id = laCajaParaModificar.IdCaja,
                            RegistrosAfectados = 0,
                        };
                    }
                }

                laCajaParaModificar.FechaDeModificacion = _fecha.ObtenerFechaActual();

                ModeloResultadoOperacionCajaDto validacionEditarCaja = new ModeloResultadoOperacionCajaDto
                {
                    EsValido = true,
                    MensajeDeValidacion = "La caja se ha modificado correctamente.",
                    Id = laCajaParaModificar.IdCaja,
                    RegistrosAfectados = _editarCajasAD.Editar(laCajaParaModificar),
                };

                string datosDespues = JsonConvert.SerializeObject(laCajaParaModificar);

                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "CAJAS",
                    TipoDeEvento = "Editar",
                    DescripcionDeEvento = "Se editó una caja",
                    StackTrace = "",
                    DatosAnteriores = datosAntes,
                    DatosPosteriores = datosDespues
                });

                return validacionEditarCaja;
            }
            catch (Exception ex)
            {
                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "CAJAS",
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