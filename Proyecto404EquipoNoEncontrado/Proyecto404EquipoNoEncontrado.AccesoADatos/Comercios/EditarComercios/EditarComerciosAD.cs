using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.EditarComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Comercios.EditarComercios
{
    public class EditarComerciosAD : EditarComerciosBase
    {
        private readonly Contexto _contexto;

        public EditarComerciosAD()
        {
            _contexto = new Contexto();
        }

        public override ComercioDto ObtenerPorId(int id)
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

        public override void Editar(ComercioEditDTO comercioParaEditar)
        {
            ComercioEntidad comercioEnDb = _contexto.Comercios.Find(comercioParaEditar.IdComercio);

            if (comercioEnDb != null)
            {
                comercioEnDb.Nombre = comercioParaEditar.Nombre;
                comercioEnDb.TipoDeComercio = comercioParaEditar.TipoDeComercio;
                comercioEnDb.Telefono = comercioParaEditar.Telefono;
                comercioEnDb.CorreoElectronico = comercioParaEditar.CorreoElectronico;
                comercioEnDb.Direccion = comercioParaEditar.Direccion;
                comercioEnDb.FechaDeModificacion = comercioParaEditar.FechaDeModificacion;
                comercioEnDb.Estado = comercioParaEditar.Estado;

                _contexto.SaveChanges();
            }
        }

        public override bool ExisteIdentificacionEnOtroComercio(string identificacion, int idComercio)
        {
            bool existe = _contexto.Comercios.Any(c => c.Identificacion == identificacion && c.IdComercio != idComercio);
            return existe;
        }
    }
}