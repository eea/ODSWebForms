using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(ODSForms.Startup))]
namespace ODSForms
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
