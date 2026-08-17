using Newtonsoft.Json;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.RegistrarCajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.RegistrarCajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.ExisteTelefonoActivo;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.ExisteNombreEnComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.RegistrarCajas;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas.ExisteTelefonoActivo;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas.ExisteNombreEnComercio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.General.Fechas;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.General.Fechas;


namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas.RegistrarCajas
{

    public class RegistrarCajasLN : IRegistrarCajasLN
    {
        private readonly IRegistrarCajasAD _registrarCajasAD;
        private readonly IRegistrarBitacoraLN _registrarBitacoraLN;
        private readonly IExisteTelefonoActivoLN _existeTelefonoActivoLN;
        private readonly IExisteNombreEnComercioLN _existeNombreEnComercioLN;
        private readonly IFecha _fecha;

        public RegistrarCajasLN()
        {
            _registrarCajasAD = new RegistrarCajasAD();
            _registrarBitacoraLN = new RegistrarBitacoraLN();
            _existeTelefonoActivoLN = new ExisteTelefonoActivoLN();
            _existeNombreEnComercioLN = new ExisteNombreEnComercioLN();
            _fecha = new Fechas();
        }

        public ModeloResultadoOperacionCajaDto Agregar(CajaDto laCajaParaGuardar)
        {
            try
            {
                if (_existeNombreEnComercioLN.ExisteNombreEnComercio(
                    laCajaParaGuardar.Nombre,
                    laCajaParaGuardar.IdComercio))
                {
                    return new ModeloResultadoOperacionCajaDto
                    {
                        EsValido = false,
                        MensajeDeValidacion = "El nombre de la caja ya está en uso en este comercio.",
                        Id = 0,
                        RegistrosAfectados = 0
                    };
                }

                if (_existeTelefonoActivoLN.ExisteTelefonoActivo(
                    laCajaParaGuardar.TelefonoSINPE))
                {
                    return new ModeloResultadoOperacionCajaDto
                    {
                        EsValido = false,
                        MensajeDeValidacion = "El teléfono SINPE ya está en uso por otra caja.",
                        Id = 0,
                        RegistrosAfectados = 0
                    };
                }

                laCajaParaGuardar.FechaDeRegistro = _fecha.ObtenerFechaActual();
                laCajaParaGuardar.FechaDeModificacion = null;
                laCajaParaGuardar.Estado = true;

                ModeloResultadoOperacionCajaDto validacionRegistrarCaja = new ModeloResultadoOperacionCajaDto
                {
                    EsValido = true,
                    MensajeDeValidacion = "Caja registrada exitosamente.",
                    Id = _registrarCajasAD.Agregar(laCajaParaGuardar),
                    RegistrosAfectados = 1
                };

                laCajaParaGuardar.IdCaja = validacionRegistrarCaja.Id;
                string datosJson = JsonConvert.SerializeObject(laCajaParaGuardar);

                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "CAJAS",
                    TipoDeEvento = "Registrar",
                    DescripcionDeEvento = "Se registró una nueva caja",
                    DatosAnteriores = null,
                    DatosPosteriores = datosJson
                });

                return validacionRegistrarCaja;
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
