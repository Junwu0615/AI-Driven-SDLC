using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Xunit.Abstractions;

namespace ReleaseFlow.Tests;

public sealed class ReleaseConcurrencyHttpTests(ITestOutputHelper output)
{
    [Fact]
    public async Task ConcurrentDecisionRequestsReturnOneConflict()
    {
        await using var host = await KestrelTestHost.StartAsync();
        var client = host.Client;
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var token = deadline.Token;
        using var created = await client.PostAsJsonAsync("/releases", new { applicationName = "demo", version = "1" }, token);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var path = Assert.IsType<Uri>(created.Headers.Location).OriginalString;
        using var submitted = await client.PostAsync(path + "/submit", null, token);
        Assert.Equal(HttpStatusCode.OK, submitted.StatusCode);
        var pending = (await submitted.Content.ReadFromJsonAsync<JsonObject>(token))!;
        Assert.Equal("PendingApproval", (string?)pending["status"]);

        const string reason = " Missing sign-off ";
        var start = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        async Task<(HttpStatusCode Status, JsonObject Body)> DecideAsync(string command)
        {
            await start.Task.WaitAsync(token);
            using var response = command == "approve"
                ? await client.PostAsync(path + "/approve", null, token)
                : await client.PostAsJsonAsync(path + "/reject", new { reason }, token);
            return (response.StatusCode, (await response.Content.ReadFromJsonAsync<JsonObject>(token))!);
        }

        var approve = DecideAsync("approve");
        var reject = DecideAsync("reject");
        start.SetResult();
        var decisions = await Task.WhenAll(approve, reject).WaitAsync(token);

        var winner = Assert.Single(decisions, decision => decision.Status == HttpStatusCode.OK);
        var loser = Assert.Single(decisions, decision => decision.Status == HttpStatusCode.Conflict);
        Assert.Equal("invalid_state", (string?)loser.Body["code"]);
        var approved = decisions[0].Status == HttpStatusCode.OK;
        var expected = pending.DeepClone().AsObject();
        expected["status"] = approved ? "Approved" : "Rejected";
        expected["rejectionReason"] = approved ? null : reason;
        Assert.True(JsonNode.DeepEquals(expected, winner.Body));

        using var retrieved = await client.GetAsync(path, token);
        Assert.Equal(HttpStatusCode.OK, retrieved.StatusCode);
        Assert.True(JsonNode.DeepEquals(winner.Body, await retrieved.Content.ReadFromJsonAsync<JsonObject>(token)));
        output.WriteLine($"Approve {(int)decisions[0].Status}, Reject {(int)decisions[1].Status}, GET matched {expected["status"]}.");
    }
}
