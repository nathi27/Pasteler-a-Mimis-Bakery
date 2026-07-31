using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Proyecto404EquipoNoEncontrado.UI.Identity.Startup))]
namespace Proyecto404EquipoNoEncontrado.UI.Identity
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
