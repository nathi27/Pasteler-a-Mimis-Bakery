using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.ObtenerComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Comercios.ObtenerComercios
{
    public class ObtenerComerciosAD : IObtenerComerciosAD
    {
        private readonly Contexto elContexto;

        public ObtenerComerciosAD()
        {
            elContexto = new Contexto();
        }

        public List<ComercioDto> ObtenerComercios()
        {
            List<ComercioDto> losComerciosEnBaseDeDatos = (from elComercio in elContexto.Comercios
                                                           select new ComercioDto
                                                           {
                                                               IdComercio = elComercio.IdComercio,
                                                               Identificacion = elComercio.Identificacion,
                                                               TipoIdentificacion = elComercio.TipoIdentificacion,
                                                               Nombre = elComercio.Nombre,
                                                               TipoDeComercio = elComercio.TipoDeComercio,
                                                               Telefono = elComercio.Telefono,
                                                               CorreoElectronico = elComercio.CorreoElectronico,
                                                               Direccion = elComercio.Direccion,
                                                               FechaDeRegistro = elComercio.FechaDeRegistro,
                                                               FechaDeModificacion = elComercio.FechaDeModificacion,
                                                               Estado = elComercio.Estado
                                                           }).ToList();
            return losComerciosEnBaseDeDatos;
        }
    }
}
