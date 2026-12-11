using System.Text.Json.Serialization;
using HomeNet.Infrastructure;
using HomeNet.Infrastructure.Configuration;
using HomeNet.Web.Endpoints;

// Local settings and secrets live in .env (see .env.example), never in the repository.
DotEnv.Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHomeNetInfrastructure(builder.Configuration);
builder.Services.ConfigureHttpJsonOptions(json => json.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

app.MapDeviceEndpoints();

app.Run();
