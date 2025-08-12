using DIExample;

var builder = WebApplication.CreateBuilder(args);
// Default DI registration
builder.Services.AddScoped<IGreetingService, GreetingService>();

builder.Services.AddControllers();

var app = builder.Build();

app.MapGet("/", (IGreetingService greeter) =>
{
    greeter.Greet();
    return "Default .NET DI worked!";
});

app.Run();
