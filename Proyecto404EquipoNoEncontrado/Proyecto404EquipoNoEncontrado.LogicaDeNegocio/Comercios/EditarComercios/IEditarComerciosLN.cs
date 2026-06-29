using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Comercios.EditarComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Comercios.EditarComercios;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.General.Fechas;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Comercios;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Comercios.EditarComercios;
using Proyecto404EquipoNoEncontrado.LogicaDeNegocio.General.Fechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Comercios.EditarComercios
{
    public class EditarComerciosLN : IEditarComerciosLN
    {
        private readonly IEditarComerciosAD _editarComerciosAD;
        private readonly IFecha _fechas;

        public EditarComerciosLN()
        {
            _editarComerciosAD = new EditarComerciosAD();
            _fechas = new Fechas();
        }

        public ComercioDto ObtenerPorId(int id)
        {
            return _editarComerciosAD.ObtenerPorId(id);
        }

        public void Editar(ComercioEditDTO comercioParaEditar)
        {
            ComercioDto comercioExistente = _editarComerciosAD.ObtenerPorId(comercioParaEditar.IdComercio);

            if (comercioExistente == null)
            {
                throw new Exception("El comercio no existe, por favor verifique la información.");
            }
            if (_editarComerciosAD.ExisteIdentificacionEnOtroComercio(comercioExistente.Identificacion, comercioParaEditar.IdComercio))
            {
                throw new Exception("Ya existe otro comercio con esta identificación, por favor verifique la identificación.");
            }
            if (string.IsNullOrWhiteSpace(comercioParaEditar.Nombre))
                throw new Exception("El nombre es obligatorio, por favor ingrese su nombre.");
            if (string.IsNullOrWhiteSpace(comercioParaEditar.Telefono))
                throw new Exception("El número de teléfono es obligatorio, por favor ingrese su número de teléfono.");
            if (string.IsNullOrWhiteSpace(comercioParaEditar.CorreoElectronico))
                throw new Exception("El correo electrónico es obligatorio, por favor ingrese su correo electrónico.");
            if (string.IsNullOrWhiteSpace(comercioParaEditar.Direccion))
                throw new Exception("La dirección es obligatoria, por favor ingrese su dirección.");
            comercioParaEditar.FechaDeModificacion = _fechas.ObtenerFechaActual();

            _editarComerciosAD.Editar(comercioParaEditar);
        }
    }
}