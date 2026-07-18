using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Usuarios.EditarUsuario
{
    public interface IEditarUsuarioLN
    {
        int Editar(UsuarioDto usuario);
    }
}