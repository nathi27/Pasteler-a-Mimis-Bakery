using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.VerCajasPorComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Cajas;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System.Collections.Generic;
using System.Linq;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas
{
    public class CajasAD : IVerCajasPorComercioAD
    {
        private readonly Contexto elContexto;

        public CajasAD()
        {
            elContexto = new Contexto();
        }

        public List<CajaDto> ObtenerLasCajasPorComercio(int idComercio)
        {
            List<CajaDto> elResultadoCajas = (from laCaja in elContexto.Cajas
                                              where laCaja.IdComercio == idComercio
                                              select new CajaDto
                                              {
                                                  IdCaja = laCaja.IdCaja,
                                                  IdComercio = laCaja.IdComercio,
                                                  Nombre = laCaja.Nombre,
                                                  Descripcion = laCaja.Descripcion,
                                                  TelefonoSINPE = laCaja.TelefonoSINPE,
                                                  FechaDeRegistro = laCaja.FechaDeRegistro,
                                                  FechaDeModificacion = laCaja.FechaDeModificacion,
                                                  Estado = laCaja.Estado
                                              }).ToList();

            return elResultadoCajas;
        }

        public CajaDto ObtenerCajaPorId(int idCaja)
        {
            CajaDto elResultadoCaja = (from laCaja in elContexto.Cajas
                                       where laCaja.IdCaja == idCaja
                                       select new CajaDto
                                       {
                                           IdCaja = laCaja.IdCaja,
                                           IdComercio = laCaja.IdComercio,
                                           Nombre = laCaja.Nombre,
                                           Descripcion = laCaja.Descripcion,
                                           TelefonoSINPE = laCaja.TelefonoSINPE,
                                           FechaDeRegistro = laCaja.FechaDeRegistro,
                                           FechaDeModificacion = laCaja.FechaDeModificacion,
                                           Estado = laCaja.Estado
                                       }).FirstOrDefault();

            return elResultadoCaja;
        }

        public int Agregar(CajaDto elInventarioParaGuardar)
        {
            CajasEntidad inventarioEntidad = ConvertirADominio(elInventarioParaGuardar);
            elContexto.Cajas.Add(inventarioEntidad);
            elContexto.SaveChanges();

            return inventarioEntidad.IdCaja;
        }

        public void Editar(CajaDto laCajaParaModificar)
        {
            CajasEntidad laCajaEnBaseDeDatos = elContexto.Cajas.Find(laCajaParaModificar.IdCaja);

            if (laCajaEnBaseDeDatos != null)
            {
                laCajaEnBaseDeDatos.Nombre = laCajaParaModificar.Nombre;
                laCajaEnBaseDeDatos.Descripcion = laCajaParaModificar.Descripcion;
                laCajaEnBaseDeDatos.TelefonoSINPE = laCajaParaModificar.TelefonoSINPE;
                laCajaEnBaseDeDatos.FechaDeModificacion = laCajaParaModificar.FechaDeModificacion;
                laCajaEnBaseDeDatos.Estado = laCajaParaModificar.Estado;

                elContexto.SaveChanges();
            }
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

        public bool ExisteTelefonoActivoEnOtraCaja(string telefono, int idCaja)
        {
            bool elResultado = elContexto.Cajas.Any(laCaja => laCaja.TelefonoSINPE == telefono && laCaja.Estado == true && laCaja.IdCaja != idCaja);
            return elResultado;
        }
    }
}