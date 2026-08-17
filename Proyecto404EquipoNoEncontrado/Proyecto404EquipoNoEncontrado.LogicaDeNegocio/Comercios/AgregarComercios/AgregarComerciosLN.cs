using Newtonsoft.Json;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.AgregarComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Comercios.AgregarComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Comercios.ExisteIdentificacionEnOtroComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.General.Fechas;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Comercios.AgregarComercios;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Comercios.ExisteIdentificacionEnOtroComercio;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.General.Fechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Comercios.AgregarComercios
{
    public class AgregarComerciosLN : IAgregarComerciosLN
    {
        private readonly IAgregarComerciosAD _agregarComerciosAD;
        private readonly IFecha _fechas;
        private readonly IRegistrarBitacoraLN _registrarBitacoraLN;
        private readonly IExisteIdentificacionEnOtroComercioLN _existeIdentificacionEnOtroComercioLN;

        public AgregarComerciosLN()
        {
            _agregarComerciosAD = new AgregarComerciosAD();
            _fechas = new Fechas();
            _registrarBitacoraLN = new RegistrarBitacoraLN();
            _existeIdentificacionEnOtroComercioLN = new ExisteIdentificacionEnOtroComercioLN();
        }

        public ModeloResultadoOperacionComercioDto Agregar(ComercioDto elComercioParaGuardar)
        {
            try
            {
                if (_existeIdentificacionEnOtroComercioLN.ExisteIdentificacionEnOtroComercio(elComercioParaGuardar.Identificacion))
                {
                    return new ModeloResultadoOperacionComercioDto
                    {
                        EsValido = false,
                        MensajeDeValidacion = "La identificación ya existe en otro comercio.",
                        Id = 0,
                        RegistrosAfectados = 0
                    };
                }

                elComercioParaGuardar.FechaDeRegistro = _fechas.ObtenerFechaActual();
                elComercioParaGuardar.Estado = ObtenerElEstado();
                elComercioParaGuardar.FechaDeModificacion = null;

                ModeloResultadoOperacionComercioDto validacionAgregarComercio = new ModeloResultadoOperacionComercioDto
                {
                    EsValido = true,
                    MensajeDeValidacion = "El comercio se agregó correctamente.",
                    Id = _agregarComerciosAD.Agregar(elComercioParaGuardar),
                    RegistrosAfectados = 1
                };

                elComercioParaGuardar.IdComercio = validacionAgregarComercio.Id;
                string datosJson = JsonConvert.SerializeObject(elComercioParaGuardar);

                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "COMERCIOS",
                    TipoDeEvento = "Registrar",
                    DescripcionDeEvento = "Se registró un comercio",
                    DatosAnteriores = null,
                    DatosPosteriores = datosJson
                });

                return validacionAgregarComercio;
            }
            catch (Exception ex)
            {
                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "COMERCIOS",
                    TipoDeEvento = "Error",
                    DescripcionDeEvento = ex.Message,
                    StackTrace = ex.StackTrace,
                    DatosAnteriores = null,
                    DatosPosteriores = null
                });

                throw;
            }
        }

        private bool ObtenerElEstado()
        {
            return true;
        }
    }
}
