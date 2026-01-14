using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Autonotification.Startup))]
namespace Autonotification
{
    public partial class Startup {
        public void Configuration(IAppBuilder app) {
            ConfigureAuth(app);
        }
    }
}
