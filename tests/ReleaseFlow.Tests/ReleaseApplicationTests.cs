using ReleaseFlow.Api.Infrastructure;
using ReleaseFlow.Application;
using ReleaseFlow.Domain;

namespace ReleaseFlow.Tests;

public sealed class ReleaseApplicationTests
{
    private const string Reason = " Missing sign-off ";
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);
    private readonly InMemoryReleaseRepository repository = new();

    [Fact]
    public void CreatePersistsDistinctDraftsForDuplicateNameAndVersion()
    {
        var service = new ReleaseApplicationService(repository);
        var first = Snapshot(service.Create("app", "v1"));
        var second = Snapshot(service.Create("app", "v1"));

        Assert.NotEqual(Guid.Empty, first.Id);
        Assert.NotEqual(Guid.Empty, second.Id);
        Assert.NotEqual(first.Id, second.Id);
        foreach (var draft in new[] { first, second })
        {
            Assert.Equal(ReleaseStatus.Draft, draft.Status);
            Assert.Equal("app", draft.ApplicationName);
            Assert.Equal("v1", draft.Version);
            Assert.Null(draft.RejectionReason);
            Assert.Same(draft, Snapshot(service.Get(draft.Id)));
            Assert.Same(draft, repository.Find(draft.Id));
        }
    }

    [Theory]
    [InlineData(null, "v1", "applicationName")]
    [InlineData("app", " ", "version")]
    public void InvalidCreationReturnsFieldFailure(string? app, string? version, string field)
    {
        var service = new ReleaseApplicationService(repository);

        var failure = Assert.IsType<ReleaseApplicationOutcome.ValidationFailure>(service.Create(app, version));

        Assert.Equal(field, failure.Field);
        Assert.False(string.IsNullOrWhiteSpace(failure.Message));
    }

    [Fact]
    public void UnknownIdReturnsNotFoundForReadsAndAllTransitions()
    {
        var service = new ReleaseApplicationService(repository);
        var id = Guid.NewGuid();

        Assert.IsType<ReleaseApplicationOutcome.NotFound>(service.Get(id));
        Assert.IsType<ReleaseApplicationOutcome.NotFound>(service.Submit(id));
        Assert.IsType<ReleaseApplicationOutcome.NotFound>(service.Approve(id));
        Assert.IsType<ReleaseApplicationOutcome.NotFound>(service.Reject(id, Reason));
        Assert.IsType<ReleaseApplicationOutcome.NotFound>(service.Reject(id, null));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SuccessfulTransitionsPersistSnapshotsAndTerminalState(bool approve)
    {
        var service = new ReleaseApplicationService(repository);
        var draft = Snapshot(service.Create("app", "v1"));
        var pending = Snapshot(service.Submit(draft.Id));

        Assert.Equal(ReleaseStatus.PendingApproval, pending.Status);
        Assert.Null(pending.RejectionReason);
        Assert.Same(pending, Snapshot(service.Get(draft.Id)));

        var decision = Snapshot(approve ? service.Approve(draft.Id) : service.Reject(draft.Id, Reason));
        AssertDecision(draft, decision, approve);

        var repeat = approve ? service.Reject(draft.Id, Reason) : service.Approve(draft.Id);
        Assert.IsType<ReleaseApplicationOutcome.InvalidState>(repeat);
        Assert.Same(decision, Snapshot(service.Get(draft.Id)));
    }

    [Fact]
    public void InvalidTransitionsLeaveStoredSnapshotUnchanged()
    {
        var service = new ReleaseApplicationService(repository);
        var draft = Snapshot(service.Create("app", "v1"));
        Assert.IsType<ReleaseApplicationOutcome.InvalidState>(service.Approve(draft.Id));
        Assert.Same(draft, repository.Find(draft.Id));

        var pending = Snapshot(service.Submit(draft.Id));
        var failure = Assert.IsType<ReleaseApplicationOutcome.ValidationFailure>(service.Reject(draft.Id, null));

        Assert.Equal("reason", failure.Field);
        Assert.Same(pending, repository.Find(draft.Id));
        Assert.Same(pending, Snapshot(service.Get(draft.Id)));
    }

    [Fact]
    public void CreationRetriesCollisionWithFreshIdWithoutOverwritingExistingSnapshot()
    {
        var collision = new FirstInsertCollision(repository);
        var service = new ReleaseApplicationService(collision);

        var created = Snapshot(service.Create("app", "v1"));

        var existing = Assert.IsType<Release>(collision.Existing);
        Assert.Equal(2, collision.Attempts);
        Assert.NotEqual(existing.Id, created.Id);
        Assert.Equal(ReleaseStatus.Draft, created.Status);
        Assert.Equal("app", created.ApplicationName);
        Assert.Equal("v1", created.Version);
        Assert.Same(existing, repository.Find(existing.Id));
        Assert.Same(created, repository.Find(created.Id));
    }

    [Fact]
    public async Task CompetingApplicationDecisionsPersistExactlyOneWinner()
    {
        var service = new ReleaseApplicationService(repository);
        var draft = Snapshot(service.Create("app", "v1"));
        Snapshot(service.Submit(draft.Id));
        using var start = new Barrier(2);

        Task<ReleaseApplicationOutcome> Start(Func<ReleaseApplicationOutcome> operation) =>
            Task.Factory.StartNew(() =>
            {
                if (!start.SignalAndWait(Timeout))
                {
                    throw new TimeoutException("Application decisions did not reach the start barrier.");
                }

                return operation();
            }, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);

        var approve = Start(() => service.Approve(draft.Id));
        var reject = Start(() => service.Reject(draft.Id, Reason));
        var outcomes = await Task.WhenAll(approve, reject).WaitAsync(Timeout);

        var approved = outcomes[0] is ReleaseApplicationOutcome.Success;
        var winner = Snapshot(approved ? outcomes[0] : outcomes[1]);
        Assert.IsType<ReleaseApplicationOutcome.InvalidState>(approved ? outcomes[1] : outcomes[0]);
        AssertDecision(draft, winner, approved);
        Assert.Same(winner, Snapshot(service.Get(draft.Id)));
    }

    private static Release Snapshot(ReleaseApplicationOutcome outcome) =>
        Assert.IsType<ReleaseApplicationOutcome.Success>(outcome).Release;

    private static void AssertDecision(Release draft, Release decision, bool approved)
    {
        Assert.Equal(draft.Id, decision.Id);
        Assert.Equal(draft.ApplicationName, decision.ApplicationName);
        Assert.Equal(draft.Version, decision.Version);
        Assert.Equal(approved ? ReleaseStatus.Approved : ReleaseStatus.Rejected, decision.Status);
        Assert.Equal(approved ? null : Reason, decision.RejectionReason);
    }

    private sealed class FirstInsertCollision(InMemoryReleaseRepository repository) : IReleaseRepository
    {
        public Release? Existing { get; private set; }
        public int Attempts { get; private set; }

        public bool TryAdd(Release release)
        {
            Attempts++;
            if (Attempts == 1)
            {
                Existing = Assert.IsType<ReleaseOutcome.Success>(release.Submit()).Release;
                Assert.True(repository.TryAdd(Existing));
            }

            return repository.TryAdd(release);
        }

        public Release? Find(Guid id) => repository.Find(id);

        public ReleaseOutcome? ApplyTransition(Guid id, Func<Release, ReleaseOutcome> transition) =>
            repository.ApplyTransition(id, transition);
    }
}
