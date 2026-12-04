using ReleaseFlow.Api.Infrastructure;
using ReleaseFlow.Application;
using ReleaseFlow.Domain;

namespace ReleaseFlow.Tests;

public sealed class InMemoryReleaseRepositoryTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);
    private const string Reason = "Missing sign-off";
    private readonly IReleaseRepository repository = new InMemoryReleaseRepository();

    private static Release Snapshot(ReleaseOutcome? outcome) =>
        Assert.IsType<ReleaseOutcome.Success>(outcome).Release;

    private static Release Draft() => Snapshot(Release.Create("app", "v1"));

    private Release AddPending()
    {
        var draft = Draft();
        Assert.True(repository.TryAdd(draft));
        return Snapshot(repository.ApplyTransition(draft.Id, release => release.Submit()));
    }

    [Fact]
    public void DuplicateIdCannotReplaceExistingSnapshot()
    {
        var draft = Draft();
        Assert.True(repository.TryAdd(draft));
        Assert.False(repository.TryAdd(Snapshot(draft.Submit())));
        Assert.Same(draft, repository.Find(draft.Id));
    }

    [Fact]
    public void MissingIdSkipsTransition()
    {
        var id = Guid.NewGuid();
        Assert.Null(repository.Find(id));
        Assert.Null(repository.ApplyTransition(id, _ => throw new InvalidOperationException()));
    }

    [Fact]
    public void FailedTransitionsPreserveSnapshot()
    {
        var pending = AddPending();
        Assert.IsType<ReleaseOutcome.ValidationFailure>(repository.ApplyTransition(pending.Id, r => r.Reject(" ")));
        Assert.Same(pending, repository.Find(pending.Id));
        Assert.IsType<ReleaseOutcome.InvalidState>(repository.ApplyTransition(pending.Id, r => r.Submit()));
        Assert.Same(pending, repository.Find(pending.Id));
    }

    [Fact]
    public void TransitionCannotPublishForeignIdentity()
    {
        var pending = AddPending();
        var foreign = Draft();
        Assert.Throws<InvalidOperationException>(() =>
            repository.ApplyTransition(pending.Id, _ => new ReleaseOutcome.Success(foreign)));
        Assert.Same(pending, repository.Find(pending.Id));
        Assert.Null(repository.Find(foreign.Id));
    }

    [Fact]
    public void CallbackContractViolationCanRepublishAnOlderSameIdSnapshot()
    {
        var pending = AddPending();
        var approved = Snapshot(repository.ApplyTransition(pending.Id, release => release.Approve()));
        Assert.Equal(ReleaseStatus.Approved, approved.Status);

        // Characterize the current boundary when an internal caller ignores the supplied snapshot.
        var stale = repository.ApplyTransition(pending.Id, _ => new ReleaseOutcome.Success(pending));
        Assert.Same(pending, Snapshot(stale));
        Assert.Same(pending, repository.Find(pending.Id));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FirstDecisionIsFinal(bool approveFirst)
    {
        var pending = AddPending();
        var winner = Snapshot(repository.ApplyTransition(pending.Id,
            r => approveFirst ? r.Approve() : r.Reject(Reason)));
        Assert.IsType<ReleaseOutcome.InvalidState>(repository.ApplyTransition(pending.Id,
            r => approveFirst ? r.Reject(Reason) : r.Approve()));
        AssertDecision(pending, winner, approveFirst);
        Assert.Same(winner, repository.Find(pending.Id));
    }

    [Fact]
    public async Task CompetingDecisionsPublishOneCompleteSnapshot()
    {
        var pending = AddPending();
        using var start = new Barrier(3);
        Task<T> Start<T>(Func<T> action) => Task.Factory.StartNew(() =>
        {
            if (!start.SignalAndWait(Timeout))
            {
                throw new TimeoutException("Repository race participants did not reach the start barrier.");
            }

            return action();
        }, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);

        var approve = Start(() => repository.ApplyTransition(pending.Id, r => r.Approve()));
        var reject = Start(() => repository.ApplyTransition(pending.Id, r => r.Reject(Reason)));
        var reader = Start(() => Enumerable.Range(0, 128).Select(_ => repository.Find(pending.Id)).ToArray());
        await Task.WhenAll(approve, reject, reader).WaitAsync(Timeout);

        var approved = await approve is ReleaseOutcome.Success;
        var winner = Snapshot(approved ? await approve : await reject);
        Assert.IsType<ReleaseOutcome.InvalidState>(approved ? await reject : await approve);
        AssertDecision(pending, winner, approved);
        Assert.Same(winner, repository.Find(pending.Id));
        Assert.All(await reader, observed => Assert.True(ReferenceEquals(observed, pending) || ReferenceEquals(observed, winner)));
    }

    private static void AssertDecision(Release pending, Release winner, bool approved)
    {
        Assert.Equal(pending.Id, winner.Id);
        Assert.Equal(pending.ApplicationName, winner.ApplicationName);
        Assert.Equal(pending.Version, winner.Version);
        Assert.Equal(approved ? ReleaseStatus.Approved : ReleaseStatus.Rejected, winner.Status);
        Assert.Equal(approved ? null : Reason, winner.RejectionReason);
    }
}
