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

        public void Editar(ComercioEditDTO comercioParaEditar)
        {
            try
            {
                ComercioDto comercioExistente = _obtenerComercioPorIdAD.ObtenerPorId(comercioParaEditar.IdComercio);

                if (comercioExistente == null)
                {
                    throw new Exception("El comercio no existe, por favor verifique la información.");
                }

                string datosAntes = JsonConvert.SerializeObject(comercioExistente);

                if (_existeIdentificacionAD.ExisteIdentificacionEnOtroComercio(
                    comercioExistente.Identificacion,
                    comercioParaEditar.IdComercio))
                {
                    throw new Exception("Ya existe otro comercio con esta identificación.");
                }

                if (string.IsNullOrWhiteSpace(comercioParaEditar.Nombre))
                    throw new Exception("El nombre es obligatorio.");

                if (string.IsNullOrWhiteSpace(comercioParaEditar.Telefono))
                    throw new Exception("El teléfono es obligatorio.");

                if (string.IsNullOrWhiteSpace(comercioParaEditar.CorreoElectronico))
                    throw new Exception("El correo electrónico es obligatorio.");

                if (string.IsNullOrWhiteSpace(comercioParaEditar.Direccion))
                    throw new Exception("La dirección es obligatoria.");

                comercioParaEditar.FechaDeModificacion = _fechas.ObtenerFechaActual();

                _editarComercioAD.Editar(comercioParaEditar); 

                string datosDespues = JsonConvert.SerializeObject(comercioParaEditar);

                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "Comercios",
                    TipoDeEvento = "Editar",
                    DescripcionDeEvento = "Se editó un comercio",
                    DatosAnteriores = datosAntes,
                    DatosPosteriores = datosDespues
                });
            }
            catch (Exception ex)
            {
                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "Comercios",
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