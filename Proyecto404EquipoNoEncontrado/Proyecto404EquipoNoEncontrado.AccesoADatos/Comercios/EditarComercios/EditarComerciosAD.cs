using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.EditarComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Entidades;

namespace Proyecto404EquipoNoEncontrado.AccesoADatos.Comercios.EditarComercio
{
    public class EditarComerciosAD : IEditarComerciosAD
    {
        private readonly Contexto _contexto;

        public EditarComerciosAD()
        {
            _contexto = new Contexto();
        }

        public int Editar(ComercioDto comercioParaEditar)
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
                int cantidadRegistrosEditados = _contexto.SaveChanges();
                return cantidadRegistrosEditados;
            }
            else 
            {
                return 0;
            }
        }
    }
}