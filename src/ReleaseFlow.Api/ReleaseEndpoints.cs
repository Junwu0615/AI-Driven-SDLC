using System.Text.Json;
using Microsoft.AspNetCore.Http.Features;
using ReleaseFlow.Application;

namespace ReleaseFlow.Api;

internal static class ReleaseEndpoints
{
    internal sealed record CreateRequest(string? ApplicationName, string? Version);
    internal sealed record RejectRequest(string? Reason);
    internal sealed record ReleaseResponse(Guid Id, string ApplicationName, string Version, string Status, string? RejectionReason);

    public static void Map(RouteGroupBuilder group)
    {
        group.MapPost("", (HttpRequest request, ReleaseApplicationService service) =>
            ReadBody<CreateRequest>(request, body => Respond(service.Create(body.ApplicationName, body.Version), created: true)))
            .WithName("CreateRelease")
            .DescribeJsonBody<CreateRequest>()
            .Produces<ReleaseResponse>(201)
            .ProducesProblem(400)
            .ProducesProblem(415);
        group.MapGet("/{id}", (string id, ReleaseApplicationService service) => WithId(id, service.Get))
            .WithName("GetRelease")
            .Produces<ReleaseResponse>()
            .ProducesProblem(400)
            .ProducesProblem(404);
        group.MapPost("/{id}/submit", (string id, ReleaseApplicationService service) => WithId(id, service.Submit))
            .WithName("SubmitRelease")
            .Produces<ReleaseResponse>()
            .ProducesProblem(400)
            .ProducesProblem(404)
            .ProducesProblem(409);
        group.MapPost("/{id}/approve", (string id, ReleaseApplicationService service) => WithId(id, service.Approve))
            .WithName("ApproveRelease")
            .Produces<ReleaseResponse>()
            .ProducesProblem(400)
            .ProducesProblem(404)
            .ProducesProblem(409);
        group.MapPost("/{id}/reject", Reject)
            .WithName("RejectRelease")
            .DescribeJsonBody<RejectRequest>()
            .Produces<ReleaseResponse>()
            .ProducesProblem(400)
            .ProducesProblem(404)
            .ProducesProblem(409)
            .ProducesProblem(415);
    }

    private static Task<IResult> Reject(string id, HttpRequest request, ReleaseApplicationService service) =>
        Guid.TryParse(id, out var parsed)
            ? ReadBody<RejectRequest>(request, body => Respond(service.Reject(parsed, body.Reason)))
            : Task.FromResult(InvalidId());

    private static IResult WithId(string id, Func<Guid, ReleaseApplicationOutcome> action) =>
        Guid.TryParse(id, out var parsed) ? Respond(action(parsed)) : InvalidId();

    private static IResult InvalidId() => Validation("id", "A valid release ID is required.");

    private static async Task<IResult> ReadBody<T>(HttpRequest request, Func<T, IResult> handle) where T : class
    {
        if (request.HttpContext.Features.Get<IHttpRequestBodyDetectionFeature>()?.CanHaveBody == false)
            return Validation("body", "A JSON object is required.");

        if (!request.HasJsonContentType())
            return Problem(415, "unsupported_media_type", "A JSON media type is required.");

        T? body;
        try
        {
            body = await request.ReadFromJsonAsync<T>(request.HttpContext.RequestAborted);
        }
        catch (JsonException)
        {
            return Validation("body", "The request must contain a valid JSON object.");
        }
        catch (InvalidOperationException)
        {
            return Problem(415, "unsupported_media_type", "The JSON character encoding is unsupported.");
        }

        return body is null ? Validation("body", "A JSON object is required.") : handle(body);
    }

    private static IResult Respond(ReleaseApplicationOutcome outcome, bool created = false)
    {
        if (outcome is ReleaseApplicationOutcome.Success(var release))
        {
            var dto = new ReleaseResponse(release.Id, release.ApplicationName, release.Version,
                release.Status.ToString(), release.RejectionReason);
            return created ? Results.Created($"/releases/{dto.Id}", dto) : Results.Ok(dto);
        }

        return outcome switch
        {
            ReleaseApplicationOutcome.ValidationFailure failure => Validation(failure.Field, failure.Message),
            ReleaseApplicationOutcome.NotFound => Problem(404, "release_not_found", "Release not found."),
            ReleaseApplicationOutcome.InvalidState => Problem(409, "invalid_state", "The release cannot perform this transition."),
            _ => throw new InvalidOperationException("Unexpected application outcome.")
        };
    }

    private static IResult Validation(string field, string message) =>
        Problem(400, "validation_error", "Request validation failed.",
            new Dictionary<string, string[]> { [field] = [message] });

    private static IResult Problem(int status, string code, string title, Dictionary<string, string[]>? errors = null)
    {
        var extensions = new Dictionary<string, object?> { ["code"] = code };
        if (errors is not null)
            extensions["errors"] = errors;

        return Results.Problem(statusCode: status, type: "about:blank", title: title, extensions: extensions);
    }
}
