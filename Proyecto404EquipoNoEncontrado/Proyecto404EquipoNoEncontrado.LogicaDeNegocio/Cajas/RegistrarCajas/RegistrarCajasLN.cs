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


namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas.RegistrarCajas
{

    public class RegistrarCajasLN : IRegistrarCajasLN
    {
        private readonly IRegistrarCajasAD _registrarCajasAD;
        private readonly IRegistrarBitacoraLN _registrarBitacoraLN;
        private readonly IExisteTelefonoActivoLN _existeTelefonoActivoLN;
        private readonly IExisteNombreEnComercioLN _existeNombreEnComercioLN;

        public RegistrarCajasLN()
        {
            _registrarCajasAD = new RegistrarCajasAD();
            _registrarBitacoraLN = new RegistrarBitacoraLN();
            _existeTelefonoActivoLN = new ExisteTelefonoActivoLN();
            _existeNombreEnComercioLN = new ExisteNombreEnComercioLN();
        }

        public int Agregar(CajaDto laCajaParaGuardar)
        {
            try
            {
                if (_existeNombreEnComercioLN.ExisteNombreEnComercio(
                    laCajaParaGuardar.Nombre,
                    laCajaParaGuardar.IdComercio))
                {
                    throw new Exception("El nombre de la caja ya está en uso en este comercio.");
                }

                if (_existeTelefonoActivoLN.ExisteTelefonoActivo(
                    laCajaParaGuardar.TelefonoSINPE))
                {
                    throw new Exception("El teléfono SINPE ya está en uso por otra caja activa.");
                }

                laCajaParaGuardar.FechaDeRegistro = DateTime.Now;
                laCajaParaGuardar.FechaDeModificacion = null;
                laCajaParaGuardar.Estado = true;

                int idCajaRegistrada = _registrarCajasAD.Agregar(laCajaParaGuardar);

                string datosJson = JsonConvert.SerializeObject(laCajaParaGuardar);

                _registrarBitacoraLN.Registrar(new BitacoraDto
                {
                    TablaDeEvento = "Cajas",
                    TipoDeEvento = "Registrar",
                    DescripcionDeEvento = "Se registró una nueva caja",
                    DatosAnteriores = datosJson,
                    DatosPosteriores = null
                });

                return idCajaRegistrada;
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

                throw new Exception("Error al agregar la caja: " + ex.Message);
            }
        }
    }

}
