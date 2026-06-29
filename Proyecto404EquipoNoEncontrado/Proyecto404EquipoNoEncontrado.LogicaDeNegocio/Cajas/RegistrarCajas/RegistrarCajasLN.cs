using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.RegistrarCajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.RegistrarCajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.RegistrarCajas;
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

        public RegistrarCajasLN()
        {
            _registrarCajasAD = new RegistrarCajasAD();
        }

        public int Agregar(CajaDto laCajaParaGuardar)
        {
            try
            {

                if (_registrarCajasAD.ExisteNombreEnComercio(
                    laCajaParaGuardar.Nombre,
                    laCajaParaGuardar.IdComercio))
                {
                    throw new Exception("El nombre de la caja ya está en uso en este comercio.");
                }

                if (_registrarCajasAD.ExisteTelefonoActivo(
                    laCajaParaGuardar.TelefonoSINPE))
                {
                    throw new Exception("El teléfono SINPE ya está en uso por otra caja activa.");
                }

                laCajaParaGuardar.FechaDeRegistro = DateTime.Now;
                laCajaParaGuardar.FechaDeModificacion = null;
                laCajaParaGuardar.Estado = true;

                int idCajaRegistrada = _registrarCajasAD.Agregar(laCajaParaGuardar);

                return idCajaRegistrada;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar la caja: " + ex.Message);
            }
        }
    }
}
