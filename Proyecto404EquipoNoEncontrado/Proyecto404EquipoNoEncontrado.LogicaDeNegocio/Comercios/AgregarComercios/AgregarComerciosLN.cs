using Newtonsoft.Json;
using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.AgregarComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Bitacora.RegistrarBitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Comercios.AgregarComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.General.Fechas;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Bitacora;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Comercios.AgregarComercios;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Bitacora.RegistrarBitacora;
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

        public AgregarComerciosLN()
        {
            _agregarComerciosAD = new AgregarComerciosAD();
            _fechas = new Fechas();
            _registrarBitacoraLN = new RegistrarBitacoraLN();
        }

        public int Agregar(ComercioDto elComercioParaGuardar)
        {
            if (_agregarComerciosAD.ExisteComercio(elComercioParaGuardar.Identificacion))
            {
                throw new Exception("Ya existe un comercio registrado con esa identificación.");
            }

            try
            {
                elComercioParaGuardar.FechaDeRegistro = _fechas.ObtenerFechaActual();
                elComercioParaGuardar.Estado = ObtenerElEstado();
                elComercioParaGuardar.FechaDeModificacion = null;

                int cantidadDeDatosAfectados = _agregarComerciosAD.Agregar(elComercioParaGuardar);

                string datosJson = JsonConvert.SerializeObject(elComercioParaGuardar);

                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "Comercios",
                    TipoDeEvento = "Registrar",
                    DescripcionDeEvento = "Se registró un comercio",
                    DatosAnteriores = datosJson,
                    DatosPosteriores = null
                });

                return cantidadDeDatosAfectados;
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

        private bool ObtenerElEstado()
        {
            return true;
        }
    }
}
