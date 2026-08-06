using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.ObtenerComercioPorId; 
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System.Linq;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Comercios.ObtenerComercioPorId  
{
    public class ObtenerComercioPorIdAD : IObtenerComercioPorIdAD 
    {
        private readonly Contexto _contexto;

        public ObtenerComercioPorIdAD()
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
