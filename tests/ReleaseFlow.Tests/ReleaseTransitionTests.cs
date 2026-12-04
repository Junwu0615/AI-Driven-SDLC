using ReleaseFlow.Domain;

namespace ReleaseFlow.Tests;

public sealed class ReleaseTransitionTests
{
    private const string ApplicationName = "ReleaseFlow";
    private const string Version = "build/main+42";
    private const string ExistingReason = " First review reason ";
    private const string RequestedReason = " Follow-up review reason ";

    public enum Command
    {
        Submit,
        Approve,
        Reject
    }

    [Theory]
    [InlineData(ReleaseStatus.Draft, Command.Submit, ReleaseStatus.PendingApproval)]
    [InlineData(ReleaseStatus.Draft, Command.Approve, null)]
    [InlineData(ReleaseStatus.Draft, Command.Reject, null)]
    [InlineData(ReleaseStatus.PendingApproval, Command.Submit, null)]
    [InlineData(ReleaseStatus.PendingApproval, Command.Approve, ReleaseStatus.Approved)]
    [InlineData(ReleaseStatus.PendingApproval, Command.Reject, ReleaseStatus.Rejected)]
    [InlineData(ReleaseStatus.Approved, Command.Submit, null)]
    [InlineData(ReleaseStatus.Approved, Command.Approve, null)]
    [InlineData(ReleaseStatus.Approved, Command.Reject, null)]
    [InlineData(ReleaseStatus.Rejected, Command.Submit, null)]
    [InlineData(ReleaseStatus.Rejected, Command.Approve, null)]
    [InlineData(ReleaseStatus.Rejected, Command.Reject, null)]
    public void TransitionEnforcesLifecycle(
        ReleaseStatus currentStatus, Command command, ReleaseStatus? expectedStatus)
    {
        var release = CreateSnapshot(currentStatus);
        var originalId = release.Id;

        var outcome = command switch
        {
            Command.Submit => release.Submit(),
            Command.Approve => release.Approve(),
            Command.Reject => release.Reject(RequestedReason),
            _ => throw new ArgumentOutOfRangeException(nameof(command))
        };

        if (expectedStatus is { } nextStatus)
        {
            var next = Assert.IsType<ReleaseOutcome.Success>(outcome).Release;
            Assert.NotSame(release, next);
            AssertSnapshot(next, originalId, nextStatus,
                nextStatus == ReleaseStatus.Rejected ? RequestedReason : null);
        }
        else
        {
            Assert.IsType<ReleaseOutcome.InvalidState>(outcome);
        }

        AssertSnapshot(release, originalId, currentStatus,
            currentStatus == ReleaseStatus.Rejected ? ExistingReason : null);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \t\n")]
    public void RejectRequiresNonBlankReason(string? reason)
    {
        var release = CreateSnapshot(ReleaseStatus.PendingApproval);
        var originalId = release.Id;

        var outcome = release.Reject(reason);

        var failure = Assert.IsType<ReleaseOutcome.ValidationFailure>(outcome);
        Assert.Equal("reason", failure.Field);
        AssertSnapshot(release, originalId, ReleaseStatus.PendingApproval, null);
    }

    [Fact]
    public void RejectValidatesReasonBeforeCheckingState()
    {
        var draft = CreateSnapshot(ReleaseStatus.Draft);
        var originalId = draft.Id;

        var outcome = draft.Reject(null);

        var failure = Assert.IsType<ReleaseOutcome.ValidationFailure>(outcome);
        Assert.Equal("reason", failure.Field);
        AssertSnapshot(draft, originalId, ReleaseStatus.Draft, null);
    }

    private static Release CreateSnapshot(ReleaseStatus status)
    {
        var draft = Assert.IsType<ReleaseOutcome.Success>(Release.Create(ApplicationName, Version)).Release;
        if (status == ReleaseStatus.Draft)
        {
            return draft;
        }

        var pending = Assert.IsType<ReleaseOutcome.Success>(draft.Submit()).Release;
        return status switch
        {
            ReleaseStatus.PendingApproval => pending,
            ReleaseStatus.Approved => Assert.IsType<ReleaseOutcome.Success>(pending.Approve()).Release,
            ReleaseStatus.Rejected => Assert.IsType<ReleaseOutcome.Success>(pending.Reject(ExistingReason)).Release,
            _ => throw new ArgumentOutOfRangeException(nameof(status))
        };
    }

    private static void AssertSnapshot(Release release, Guid id, ReleaseStatus status, string? reason)
    {
        Assert.Equal(id, release.Id);
        Assert.Equal(ApplicationName, release.ApplicationName);
        Assert.Equal(Version, release.Version);
        Assert.Equal(status, release.Status);
        Assert.Equal(reason, release.RejectionReason);
    }
}
