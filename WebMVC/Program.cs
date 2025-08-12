using DIExample;
using Microsoft.AspNetCore.Hosting;
using Unity;
using Unity.Microsoft.DependencyInjection;


var builder = WebApplication.CreateBuilder(args);
// Use Unity as the service provider
builder.Host.UseUnityServiceProvider();

builder.Services.AddControllersWithViews()
                .AddControllersAsServices(); // Ensure controllers use DI

// Register Unity services
builder.Services.AddSingleton<IUnityContainer>(_ =>
{
    var container = new UnityContainer();
    container.RegisterType<IGreetingService, GreetingService>();
    return container;
});

// Optional: also register with the built-in DI (Unity will resolve them too)
builder.Services.AddTransient<IGreetingService, GreetingService>();

// Add services to the container.
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
