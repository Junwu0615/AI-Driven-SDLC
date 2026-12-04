using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using ReleaseFlow.Api.Infrastructure;
using ReleaseFlow.Application;
using ReleaseFlow.Domain;

namespace ReleaseFlow.Tests;

public sealed class ReleaseHttpTests : IAsyncLifetime
{
    private const string Reason = " Missing sign-off ";
    private readonly RecordingRepository repository = new();
    private KestrelTestHost host = null!;
    private HttpClient Client => host.Client;

    public async Task InitializeAsync() =>
        host = await KestrelTestHost.StartAsync(services => services.AddSingleton<IReleaseRepository>(repository));

    public async Task DisposeAsync()
    {
        if (host is not null)
        {
            await host.DisposeAsync();
        }
    }

    [Fact]
    public async Task CreateDuplicateVersionReturnsDistinctDraftIds()
    {
        var first = await CreateAsync();
        var second = await CreateAsync();
        Assert.NotEqual(first.Id, second.Id);
        Assert.Equal(2, repository.InsertAttempts);
        Assert.Equal(first, await GetAsync(PathFor(first.Id)));
        Assert.Equal(second, await GetAsync(PathFor(second.Id)));
    }

    [Theory]
    [InlineData("""{"version":"1.0"}""", "applicationName")]
    [InlineData("""{"applicationName":"","version":"1.0"}""", "applicationName")]
    [InlineData("""{"applicationName":" ","version":"1.0"}""", "applicationName")]
    [InlineData("""{"applicationName":"ReleaseFlow"}""", "version")]
    [InlineData("""{"applicationName":"ReleaseFlow","version":""}""", "version")]
    [InlineData("""{"applicationName":"ReleaseFlow","version":" "}""", "version")]
    public async Task CreateRejectsMissingEmptyOrBlankFields(string json, string field)
    {
        using var response = await PostAsync("/releases", json);
        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "validation_error", field);
        Assert.Equal(0, repository.InsertAttempts);
    }

    [Fact]
    public async Task GetReturnsSnapshotWithoutMutation()
    {
        var rejected = await InStateAsync("Rejected");
        var current = repository.Find(rejected.Id);
        Assert.Equal(rejected, await GetAsync(PathFor(rejected.Id)));
        Assert.Equal(rejected, await GetAsync(PathFor(rejected.Id)));
        Assert.Same(current, repository.Find(rejected.Id));
    }

    [Fact]
    public async Task SubmitDraftThenGetReturnsPendingApproval()
    {
        var draft = await CreateAsync();
        var expected = draft with { Status = "PendingApproval" };
        Assert.Equal(expected, await TransitionAsync(draft.Id, "submit"));
        Assert.Equal(expected, await GetAsync(PathFor(draft.Id)));
    }

    [Fact]
    public async Task ApprovePendingThenGetReturnsApproved()
    {
        var pending = await InStateAsync("PendingApproval");
        var expected = pending with { Status = "Approved" };
        Assert.Equal(expected, await TransitionAsync(pending.Id, "approve"));
        Assert.Equal(expected, await GetAsync(PathFor(pending.Id)));
    }

    [Fact]
    public async Task RejectPendingThenGetReturnsReason()
    {
        var pending = await InStateAsync("PendingApproval");
        var expected = pending with { Status = "Rejected", RejectionReason = Reason };
        Assert.Equal(expected, await TransitionAsync(pending.Id, "reject"));
        Assert.Equal(expected, await GetAsync(PathFor(pending.Id)));
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("""{"reason":""}""")]
    [InlineData("""{"reason":" "}""")]
    public async Task RejectInvalidReasonKeepsPendingSnapshot(string json)
    {
        var pending = await InStateAsync("PendingApproval");
        using var response = await PostAsync(PathFor(pending.Id) + "/reject", json);
        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "validation_error", "reason");
        Assert.Equal(pending, await GetAsync(PathFor(pending.Id)));
    }

    [Theory]
    [InlineData("Draft", "approve")]
    [InlineData("Draft", "reject")]
    [InlineData("PendingApproval", "submit")]
    [InlineData("Approved", "submit")]
    [InlineData("Approved", "approve")]
    [InlineData("Approved", "reject")]
    [InlineData("Rejected", "submit")]
    [InlineData("Rejected", "approve")]
    [InlineData("Rejected", "reject")]
    public async Task InvalidTransitionsReturnConflictAndPreserveSnapshot(string state, string command)
    {
        var before = await InStateAsync(state);
        using var response = await PostCommandAsync(before.Id, command);
        await AssertProblemAsync(response, HttpStatusCode.Conflict, "invalid_state");
        Assert.Equal(before, await GetAsync(PathFor(before.Id)));
    }

    [Theory]
    [InlineData("")]
    [InlineData("/submit")]
    [InlineData("/approve")]
    [InlineData("/reject")]
    public async Task UnknownReleaseReturnsNotFound(string suffix)
    {
        var path = PathFor(Guid.NewGuid()) + suffix;
        using var response = await SendIdRequestAsync(path, suffix);
        await AssertProblemAsync(response, HttpStatusCode.NotFound, "release_not_found");
    }

    [Theory]
    [InlineData("")]
    [InlineData("/submit")]
    [InlineData("/approve")]
    [InlineData("/reject")]
    public async Task InvalidIdReturnsValidationProblem(string suffix)
    {
        using var response = await SendIdRequestAsync("/releases/not-a-uuid" + suffix, suffix);
        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "validation_error", "id");
    }

    [Theory]
    [InlineData(null, "application/json", 400, "validation_error")]
    [InlineData("{", "application/json", 400, "validation_error")]
    [InlineData("null", "application/json", 400, "validation_error")]
    [InlineData("[]", "application/json", 400, "validation_error")]
    [InlineData("plain text", "text/plain", 415, "unsupported_media_type")]
    public async Task InvalidBodiesReturnProblemDetailsWithoutWriting(string? body, string mediaType, int status, string code)
    {
        using var create = await PostAsync("/releases", body, mediaType);
        var field = status == 400 ? "body" : null;
        await AssertProblemAsync(create, (HttpStatusCode)status, code, field);
        Assert.Equal(0, repository.InsertAttempts);

        var pending = await InStateAsync("PendingApproval");
        using var reject = await PostAsync(PathFor(pending.Id) + "/reject", body, mediaType);
        await AssertProblemAsync(reject, (HttpStatusCode)status, code, field);
        Assert.Equal(pending, await GetAsync(PathFor(pending.Id)));
    }

    [Fact]
    public async Task SeparateHostsDoNotShareReleaseData()
    {
        await using var firstHost = await KestrelTestHost.StartAsync();
        await using var otherHost = await KestrelTestHost.StartAsync();

        using var created = await firstHost.Client.PostAsJsonAsync("/releases",
            new { applicationName = "ReleaseFlow", version = "1.0" });
        var draft = await ReadReleaseAsync(created, HttpStatusCode.Created);
        var path = PathFor(draft.Id);
        using var response = await otherHost.Client.GetAsync(path);
        await AssertProblemAsync(response, HttpStatusCode.NotFound, "release_not_found");
        using var found = await firstHost.Client.GetAsync(path);
        Assert.Equal(draft, await ReadReleaseAsync(found, HttpStatusCode.OK));
    }

    private async Task<ReleaseBody> InStateAsync(string status)
    {
        var draft = await CreateAsync();
        if (status == "Draft")
        {
            return draft;
        }

        var pending = await TransitionAsync(draft.Id, "submit");
        return status switch
        {
            "PendingApproval" => pending,
            "Approved" => await TransitionAsync(draft.Id, "approve"),
            "Rejected" => await TransitionAsync(draft.Id, "reject"),
            _ => throw new ArgumentOutOfRangeException(nameof(status))
        };
    }

    private async Task<ReleaseBody> CreateAsync()
    {
        using var response = await Client.PostAsJsonAsync("/releases", new { applicationName = "ReleaseFlow", version = "1.0" });
        var draft = await ReadReleaseAsync(response, HttpStatusCode.Created);
        Assert.NotEqual(Guid.Empty, draft.Id);
        Assert.Equal(PathFor(draft.Id), response.Headers.Location?.OriginalString);
        Assert.Equal(new ReleaseBody(draft.Id, "ReleaseFlow", "1.0", "Draft", null), draft);
        return draft;
    }

    private async Task<ReleaseBody> GetAsync(string path)
    {
        using var response = await Client.GetAsync(path);
        return await ReadReleaseAsync(response, HttpStatusCode.OK);
    }

    private async Task<ReleaseBody> TransitionAsync(Guid id, string command)
    {
        using var response = await PostCommandAsync(id, command);
        return await ReadReleaseAsync(response, HttpStatusCode.OK);
    }

    private Task<HttpResponseMessage> PostCommandAsync(Guid id, string command) =>
        command == "reject"
            ? Client.PostAsJsonAsync(PathFor(id) + "/reject", new { reason = Reason })
            : PostAsync(PathFor(id) + "/" + command, null);

    private Task<HttpResponseMessage> SendIdRequestAsync(string path, string suffix) => suffix switch
    {
        "" => Client.GetAsync(path),
        "/reject" => Client.PostAsJsonAsync(path, new { reason = Reason }),
        _ => PostAsync(path, null)
    };

    private async Task<HttpResponseMessage> PostAsync(string path, string? body, string mediaType = "application/json")
    {
        using var content = body is null ? null : new StringContent(body, Encoding.UTF8, mediaType);
        return await Client.PostAsync(path, content);
    }

    private static string PathFor(Guid id) => $"/releases/{id}";

    private static async Task<ReleaseBody> ReadReleaseAsync(HttpResponseMessage response, HttpStatusCode status)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(new[] { "applicationName", "id", "rejectionReason", "status", "version" },
            json.EnumerateObject().Select(property => property.Name).Order(StringComparer.Ordinal));
        return new ReleaseBody(json.GetProperty("id").GetGuid(), json.GetProperty("applicationName").GetString(),
            json.GetProperty("version").GetString(), json.GetProperty("status").GetString(),
            json.GetProperty("rejectionReason").GetString());
    }

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code,
        string? field = null)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.False(string.IsNullOrWhiteSpace(problem.GetProperty("type").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(problem.GetProperty("title").GetString()));
        Assert.Equal((int)status, problem.GetProperty("status").GetInt32());
        Assert.Equal(code, problem.GetProperty("code").GetString());
        if (field is not null)
        {
            var messages = problem.GetProperty("errors").GetProperty(field);
            Assert.NotEqual(0, messages.GetArrayLength());
            Assert.All(messages.EnumerateArray(), message => Assert.False(string.IsNullOrWhiteSpace(message.GetString())));
        }
    }

    private sealed record ReleaseBody(Guid Id, string? ApplicationName, string? Version, string? Status, string? RejectionReason);

    private sealed class RecordingRepository : IReleaseRepository
    {
        private readonly InMemoryReleaseRepository inner = new();
        private int insertAttempts;
        public int InsertAttempts => Volatile.Read(ref insertAttempts);

        public bool TryAdd(Release release)
        {
            Interlocked.Increment(ref insertAttempts);
            return inner.TryAdd(release);
        }

        public Release? Find(Guid id) => inner.Find(id);

        public ReleaseOutcome? ApplyTransition(Guid id, Func<Release, ReleaseOutcome> transition) =>
            inner.ApplyTransition(id, transition);
    }
}
