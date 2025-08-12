using DIExample;
using Unity;

namespace WebMVC
{
    public class Startup
    {
        public void ConfigureContainer(IUnityContainer container)
        {
            container.RegisterType<IGreetingService, GreetingService>();
        }
    }
    
}
