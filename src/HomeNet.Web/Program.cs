using System.Text.Json.Serialization;
using HomeNet.Infrastructure;
using HomeNet.Infrastructure.Configuration;
using HomeNet.Web.Components;
using HomeNet.Web.Endpoints;
using HomeNet.Web.Presentation;

// Local settings and secrets live in .env (see .env.example), never in the repository.
DotEnv.Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHomeNetInfrastructure(builder.Configuration);
builder.Services.ConfigureHttpJsonOptions(json => json.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Blazor Server: pages render on the server and update the browser over one SignalR connection.
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddScoped<IdentifyDialogService>();
builder.Services.AddSingleton<DeviceIcons>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapDeviceEndpoints();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
