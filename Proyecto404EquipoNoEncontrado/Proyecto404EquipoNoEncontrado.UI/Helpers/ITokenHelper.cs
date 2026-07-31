using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto404EquipoNoEncontrado.UI.Helpers
{
    public interface ITokenHelper
    {
        string GenerateToken(
            string userId,
            string username,
            string[] roles);
    }
}
