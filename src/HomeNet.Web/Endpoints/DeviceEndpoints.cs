using HomeNet.Infrastructure.Panel;

namespace HomeNet.Web.Endpoints;

public sealed record IdentifyDeviceRequest(string? Name, Guid? PersonId);

public sealed record PersonRequest(string Name);

/// <summary>JSON API. Thin on purpose: reading and changing happen in <see cref="PanelQueries"/> and <see cref="PanelCommands"/>.</summary>
public static class DeviceEndpoints
{
    public static IEndpointRouteBuilder MapDeviceEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api");

        api.MapGet("/devices", (PanelQueries queries, CancellationToken ct) => queries.GetDevicesAsync(ct));
        api.MapPost("/devices/{id:guid}/identify", async (Guid id, IdentifyDeviceRequest request, PanelCommands commands, CancellationToken ct) =>
            ToHttp(await commands.IdentifyDeviceAsync(id, request.Name, request.PersonId, ct)));

        api.MapGet("/usage/today", (PanelQueries queries, CancellationToken ct) => queries.GetUsageTodayAsync(ct));

        api.MapGet("/alerts", (PanelQueries queries, CancellationToken ct) => queries.GetOpenAlertsAsync(ct));
        api.MapPost("/alerts/{id:guid}/resolve", async (Guid id, PanelCommands commands, CancellationToken ct) =>
            ToHttp(await commands.ResolveAlertAsync(id, ct)));

        api.MapGet("/people", (PanelQueries queries, CancellationToken ct) => queries.GetPeopleAsync(ct));
        api.MapPost("/people", async (PersonRequest request, PanelCommands commands, CancellationToken ct) =>
        {
            var result = await commands.CreatePersonAsync(request.Name, ct);
            return result.Succeeded ? Results.Created($"/api/people/{result.Id}", new { result.Id }) : ToHttp(result);
        });
        api.MapPut("/people/{id:guid}", async (Guid id, PersonRequest request, PanelCommands commands, CancellationToken ct) =>
            ToHttp(await commands.RenamePersonAsync(id, request.Name, ct)));
        api.MapDelete("/people/{id:guid}", async (Guid id, PanelCommands commands, CancellationToken ct) =>
            ToHttp(await commands.DeletePersonAsync(id, ct)));

        return app;
    }

    private static IResult ToHttp(CommandResult result) => result.Status switch
    {
        CommandStatus.Ok => Results.NoContent(),
        CommandStatus.NotFound => Results.Problem(result.Error, statusCode: StatusCodes.Status404NotFound),
        _ => Results.Problem(result.Error, statusCode: StatusCodes.Status400BadRequest),
    };
}
