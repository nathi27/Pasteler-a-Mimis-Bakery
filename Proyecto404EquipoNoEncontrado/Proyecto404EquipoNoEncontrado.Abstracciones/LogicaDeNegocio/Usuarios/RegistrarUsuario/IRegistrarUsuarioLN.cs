using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;

using Proyecto404EquipoNoEncontrado.Abstracciones.ModelosParaUI.Usuarios;

namespace Proyecto404EquipoNoEncontrado.Abstracciones.LogicaDeNegocio.Usuarios.RegistrarUsuario
{
    public interface IRegistrarUsuarioLN
    {
        int Registrar(UsuarioDto usuario);
    }
}
