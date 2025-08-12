using Autofac;
using DIExample;
using Microsoft.Extensions.Configuration;
using System;

var config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();
string appName = config["AppName"];

Console.WriteLine($"App Name: {appName}");
var container = DIContainerConfig.Configure();

using var scope = container.BeginLifetimeScope();

// Resolve only the dependency
var greetingService = scope.Resolve<IGreetingService>();

// Manually construct App with resolved dependency
App app = new App(greetingService);

app.Run();
