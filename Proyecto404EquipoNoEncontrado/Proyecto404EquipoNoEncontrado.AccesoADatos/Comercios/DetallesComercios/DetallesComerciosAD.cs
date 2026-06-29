using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.DetallesComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Comercios.DetallesComercios
{
    public class DetallesComerciosAD : IDetallesComerciosAD
    {
        private readonly Contexto _contexto;
        public DetallesComerciosAD()
        {
            _contexto = new Contexto();
        }
        public ComercioDto ObtenerPorId(int id)
        {
            ComercioDto elComercio = (from c in _contexto.Comercios
                                      where c.IdComercio == id
                                      select new ComercioDto
                                      {
                                          IdComercio = c.IdComercio,
                                          Identificacion = c.Identificacion,
                                          TipoIdentificacion = c.TipoIdentificacion,
                                          Nombre = c.Nombre,
                                          TipoDeComercio = c.TipoDeComercio,
                                          Telefono = c.Telefono,
                                          CorreoElectronico = c.CorreoElectronico,
                                          Direccion = c.Direccion,
                                          FechaDeRegistro = c.FechaDeRegistro,
                                          FechaDeModificacion = c.FechaDeModificacion,
                                          Estado = c.Estado
                                      }).FirstOrDefault();

            return elComercio;
        }
    }
}

