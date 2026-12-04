namespace ReleaseFlow.Domain;

public sealed class Release
{
    private Release(Guid id, string applicationName, string version, ReleaseStatus status, string? rejectionReason)
    {
        Id = id;
        ApplicationName = applicationName;
        Version = version;
        Status = status;
        RejectionReason = rejectionReason;
    }

    public Guid Id { get; }
    public string ApplicationName { get; }
    public string Version { get; }
    public ReleaseStatus Status { get; }
    public string? RejectionReason { get; }

    public static ReleaseOutcome Create(string? applicationName, string? version)
    {
        if (string.IsNullOrWhiteSpace(applicationName))
        {
            return new ReleaseOutcome.ValidationFailure(nameof(applicationName), "Application name is required.");
        }

        if (string.IsNullOrWhiteSpace(version))
        {
            return new ReleaseOutcome.ValidationFailure(nameof(version), "Version is required.");
        }

        return new ReleaseOutcome.Success(
            new Release(Guid.NewGuid(), applicationName, version, ReleaseStatus.Draft, null));
    }

    public ReleaseOutcome Submit() =>
        Transition(ReleaseStatus.Draft, ReleaseStatus.PendingApproval);

    public ReleaseOutcome Approve() =>
        Transition(ReleaseStatus.PendingApproval, ReleaseStatus.Approved);

    public ReleaseOutcome Reject(string? reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            return new ReleaseOutcome.ValidationFailure(nameof(reason), "Rejection reason is required.");
        }

        return Transition(ReleaseStatus.PendingApproval, ReleaseStatus.Rejected, reason);
    }

    private ReleaseOutcome Transition(ReleaseStatus requiredStatus, ReleaseStatus nextStatus, string? reason = null) =>
        Status == requiredStatus
            ? new ReleaseOutcome.Success(new Release(Id, ApplicationName, Version, nextStatus, reason))
            : new ReleaseOutcome.InvalidState();
}
