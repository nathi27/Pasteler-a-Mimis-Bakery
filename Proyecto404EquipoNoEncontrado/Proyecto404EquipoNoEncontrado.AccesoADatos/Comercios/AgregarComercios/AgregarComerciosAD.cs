using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.AgregarComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Comercios.AgregarComercios
{
    public class AgregarComerciosAD : IAgregarComerciosAD
    {
        private readonly Contexto elContexto;

        public AgregarComerciosAD()
        {
            elContexto = new Contexto();
        }

        public int Agregar(ComercioDto elComercioParaGuardar)
        {
            ComercioEntidad comercioEntidad =
                ConvertirADominio(elComercioParaGuardar);

            elContexto.Comercios.Add(comercioEntidad);
            elContexto.SaveChanges();

            int idDelComercioAgregado = comercioEntidad.IdComercio;

            return idDelComercioAgregado;
        }

        private ComercioEntidad ConvertirADominio(ComercioDto comercioDto)
        {
            return new ComercioEntidad
            {
                Identificacion = comercioDto.Identificacion,
                TipoIdentificacion = comercioDto.TipoIdentificacion,
                Nombre = comercioDto.Nombre,
                TipoDeComercio = comercioDto.TipoDeComercio,
                Telefono = comercioDto.Telefono,
                CorreoElectronico = comercioDto.CorreoElectronico,
                Direccion = comercioDto.Direccion,
                FechaDeModificacion = comercioDto.FechaDeModificacion,
                FechaDeRegistro = comercioDto.FechaDeRegistro,
                Estado = true
            };
        }
    }
}
