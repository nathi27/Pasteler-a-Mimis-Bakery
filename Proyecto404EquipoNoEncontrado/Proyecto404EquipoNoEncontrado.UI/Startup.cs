using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Proyecto404EquipoNoEncontrado.UI.Startup))]
namespace Proyecto404EquipoNoEncontrado.UI
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
