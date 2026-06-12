using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(MVCAbroadStudent.Startup))]
namespace MVCAbroadStudent
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
