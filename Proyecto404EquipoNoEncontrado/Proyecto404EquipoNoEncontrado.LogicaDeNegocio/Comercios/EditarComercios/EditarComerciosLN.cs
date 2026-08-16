using Newtonsoft.Json;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.EditarComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.ExisteIdentificacionEnOtroComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.ObtenerComercioPorId;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Comercios.EditarComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.General.Fechas;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Comercios.EditarComercio;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Comercios.ExisteIdentificacionEnOtroComercio;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Comercios.ObtenerComercioPorId;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.General.Fechas;
using System;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Comercios.EditarComercios
{
    public class EditarComercioLN : IEditarComerciosLN  
    {
        private readonly IEditarComerciosAD _editarComercioAD;
        private readonly IObtenerComercioPorIdAD _obtenerComercioPorIdAD;
        private readonly IExisteIdentificacionEnOtroComercioAD _existeIdentificacionAD;
        private readonly IFecha _fechas;
        private readonly IRegistrarBitacoraLN _registrarBitacoraLN;

        public EditarComercioLN()
        {
            _editarComercioAD = new EditarComerciosAD();
            _obtenerComercioPorIdAD = new ObtenerComercioPorIdAD();
            _existeIdentificacionAD = new ExisteIdentificacionEnOtroComercioAD();
            _fechas = new Fechas();
            _registrarBitacoraLN = new RegistrarBitacoraLN();
        }

        public ModeloResultadoOperacionComercioDto Editar(ComercioDto comercioParaEditar)
        {
            try
            {
                ComercioDto comercioExistente = _obtenerComercioPorIdAD.ObtenerPorId(comercioParaEditar.IdComercio);

                if (comercioExistente == null)
                {
                    return new ModeloResultadoOperacionComercioDto
                    {
                        EsValido = false,
                        MensajeDeValidacion = "El ID de comercio no existe.",
                        Id = comercioParaEditar.IdComercio,
                        RegistrosAfectados = 0
                    };
                }

                string datosAntes = JsonConvert.SerializeObject(comercioExistente);

                if (_existeIdentificacionAD.ExisteIdentificacionEnOtroComercio(
                    comercioParaEditar.Identificacion,
                    comercioParaEditar.IdComercio))
                {
                    return new ModeloResultadoOperacionComercioDto
                    {
                        EsValido = false,
                        MensajeDeValidacion = "La Identificación ya existe en otro comercio.",
                        Id = comercioParaEditar.IdComercio,
                        RegistrosAfectados = 0
                    };
                }

                comercioParaEditar.FechaDeModificacion = _fechas.ObtenerFechaActual();

                ModeloResultadoOperacionComercioDto validacionEditarComercio = new ModeloResultadoOperacionComercioDto
                {
                    EsValido=true,
                    MensajeDeValidacion = "Comercio editado correctamente.",
                    Id = comercioParaEditar.IdComercio,
                    RegistrosAfectados = _editarComercioAD.Editar(comercioParaEditar)
                };

                string datosDespues = JsonConvert.SerializeObject(comercioParaEditar);

                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "Comercios",
                    TipoDeEvento = "Editar",
                    DescripcionDeEvento = "Se editó un comercio",
                    DatosAnteriores = datosAntes,
                    DatosPosteriores = datosDespues
                });

                return validacionEditarComercio;
            }
            catch (Exception ex)
            {
                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "Comercios",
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