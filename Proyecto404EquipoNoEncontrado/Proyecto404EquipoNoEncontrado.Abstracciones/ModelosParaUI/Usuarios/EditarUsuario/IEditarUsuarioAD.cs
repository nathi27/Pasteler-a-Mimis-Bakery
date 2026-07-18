using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.AccesoADatos.Usuarios.EditarUsuario
{
    public interface IEditarUsuarioAbs
    {
        int Editar(UsuarioDto usuario);
        bool ExisteIdentificacionEnOtroUsuario(string identificacion, int idUsuario);
    }
}