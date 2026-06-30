/*using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.VerCajasPorComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas;
using System;
using System.Collections.Generic;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas
{
    public class CajasLN : IObtenerCajasPorComercioLN
    {
        private readonly CaAD laCapaDeAccesoADatos;

        public CajasLN()
        {
            laCapaDeAccesoADatos = new CajasAD();
        }

        public List<CajaDto> ObtenerLasCajasPorComercio(int idComercio)
        {
            List<CajaDto> elResultadoDeCajas = laCapaDeAccesoADatos.ObtenerLasCajasPorComercio(idComercio);

            return elResultadoDeCajas;
        }

        public int Agregar(CajaDto elInventarioParaGuardar)
        {
            if (laCapaDeAccesoADatos.ExisteNombreEnComercio(elInventarioParaGuardar.Nombre, elInventarioParaGuardar.IdComercio))
            {
                throw new Exception("El nombre de la caja ya existe para este comercio.");
            }

            if (laCapaDeAccesoADatos.ExisteTelefonoActivo(elInventarioParaGuardar.TelefonoSINPE))
            {
                throw new Exception("El teléfono SINPE ya se encuentra activo en otra caja.");
            }

            elInventarioParaGuardar.FechaDeRegistro = DateTime.Now;
            elInventarioParaGuardar.Estado = true;

            int idCajaRegistrada = laCapaDeAccesoADatos.Agregar(elInventarioParaGuardar);
            return idCajaRegistrada;
        }

        public CajaDto ObtenerCajaPorId(int idCaja)
        {
            CajaDto elResultadoCaja = laCapaDeAccesoADatos.ObtenerCajaPorId(idCaja);

            return elResultadoCaja;
        }

        public void Editar(CajaDto laCajaParaModificar)
        {
            if (laCapaDeAccesoADatos.ExisteTelefonoActivoEnOtraCaja(laCajaParaModificar.TelefonoSINPE, laCajaParaModificar.IdCaja))
            {
                throw new Exception("El teléfono SINPE ya se encuentra activo en otra caja registrada.");
            }

            laCajaParaModificar.FechaDeModificacion = DateTime.Now;
            laCapaDeAccesoADatos.Editar(laCajaParaModificar);
        }
    }
}*/