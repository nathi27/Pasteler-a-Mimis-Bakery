using Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Cajas.ExisteNombreEnComercio;
using Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Cajas.ExisteNombreEnComercio;
using Proyecto404EquipoNoEncontrado.AccesoADatos.Cajas.ExisteNombreEnComercio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.LogicaDeNegocio.Cajas.ExisteNombreEnComercio
{
    public class ExisteNombreEnComercioLN : IExisteNombreEnComercioLN
    {
        private readonly IExisteNombreEnComercioAD _existeNombreEnComercioAD;

        public ExisteNombreEnComercioLN()
        {
            _existeNombreEnComercioAD = new ExisteNombreEnComercioAD();
        }

        public bool ExisteNombreEnComercio(string nombre, int idComercio)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre no puede estar vacío.");

            if (idComercio <= 0)
                throw new ArgumentException("El ID del comercio debe ser mayor a cero.");

            return _existeNombreEnComercioAD.ExisteNombreEnComercio(nombre, idComercio);
        }

        public bool ExisteNombreEnComercio(string nombre, int idComercio, int idCajaAExcluir)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre no puede estar vacío.");

            if (idComercio <= 0)
                throw new ArgumentException("El ID del comercio debe ser mayor a cero.");

            if (idCajaAExcluir <= 0)
                throw new ArgumentException("El ID de caja a excluir debe ser mayor a cero.");

            return _existeNombreEnComercioAD.ExisteNombreEnComercio(nombre, idComercio, idCajaAExcluir);
        }
    }
}
