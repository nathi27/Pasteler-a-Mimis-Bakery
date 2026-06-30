using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.RegistrarCajas;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.RegistrarCajas
{
    public class RegistrarCajasAD : IRegistrarCajasAD
    {
        private readonly Contexto elContexto;

        public RegistrarCajasAD()
        {
            elContexto = new Contexto();
        }

        public int Agregar(CajaDto laCajaParaGuardar)
        {
            CajasEntidad laCajaEntidad = ConvertirADominio(laCajaParaGuardar);
            elContexto.Cajas.Add(laCajaEntidad);
            elContexto.SaveChanges();
            return laCajaEntidad.IdCaja;
        }

        public bool ExisteNombreEnComercio(string nombre, int idComercio)
        {
            bool elResultado = elContexto.Cajas.Any(laCaja => laCaja.Nombre.ToLower() == nombre.ToLower() && laCaja.IdComercio == idComercio);
            return elResultado;
        }

        public bool ExisteTelefonoActivo(string telefono)
        {
            bool elResultado = elContexto.Cajas.Any(laCaja => laCaja.TelefonoSINPE == telefono && laCaja.Estado == true);
            return elResultado;
        }

        private CajasEntidad ConvertirADominio(CajaDto inventarioDto)
        {
            return new CajasEntidad
            {
                IdComercio = inventarioDto.IdComercio,
                Nombre = inventarioDto.Nombre,
                Descripcion = inventarioDto.Descripcion,
                TelefonoSINPE = inventarioDto.TelefonoSINPE,
                FechaDeRegistro = inventarioDto.FechaDeRegistro,
                FechaDeModificacion = inventarioDto.FechaDeModificacion,
                Estado = inventarioDto.Estado
            };
        }
    }
}