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

        public int Agregar(CajaDto elInventarioParaGuardar)
        {
            try
            {
                elInventarioParaGuardar.FechaDeRegistro = DateTime.Now;
                elInventarioParaGuardar.Estado = true;
                int idCajaRegistrada = _registrarCajasAD.Agregar(elInventarioParaGuardar);

                return idCajaRegistrada;
            }
            catch (Exception ex)
            {
                // Manejar la excepción según sea necesario, por ejemplo, registrarla o lanzarla nuevamente
                throw new Exception("Error al agregar la caja: " + ex.Message);
            }
        }

    }
}
