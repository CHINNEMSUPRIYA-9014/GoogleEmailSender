using Ninject.Extensions.DependencyInjection;
using Ninject;
using DIExample;

var builder = WebApplication.CreateBuilder(args);
// Replace default DI with Ninject
builder.Host
    .UseServiceProviderFactory(new NinjectServiceProviderFactory())
    .ConfigureContainer<IKernel>(kernel =>
    {
        // Ninject binding
        kernel.Bind<IGreetingService>().To<GreetingService>();
    });

builder.Services.AddControllers();

var app = builder.Build();

app.MapGet("/", (IGreetingService greeter) =>
{
    greeter.Greet(); // This will send email
    return "Ninject DI worked!";
});

app.Run();
