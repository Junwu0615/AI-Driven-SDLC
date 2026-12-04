using ReleaseFlow.Domain;

namespace ReleaseFlow.Application;

public sealed class ReleaseApplicationService(IReleaseRepository repository)
{
    public ReleaseApplicationOutcome Create(string? applicationName, string? version)
    {
        ReleaseOutcome outcome;
        do
        {
            outcome = Release.Create(applicationName, version);
        }
        while (outcome is ReleaseOutcome.Success success && !repository.TryAdd(success.Release));

        return MapOutcome(outcome);
    }

    public ReleaseApplicationOutcome Get(Guid id) =>
        repository.Find(id) is { } release
            ? new ReleaseApplicationOutcome.Success(release)
            : new ReleaseApplicationOutcome.NotFound();

    public ReleaseApplicationOutcome Submit(Guid id) =>
        MapOutcome(repository.ApplyTransition(id, release => release.Submit()));

    public ReleaseApplicationOutcome Approve(Guid id) =>
        MapOutcome(repository.ApplyTransition(id, release => release.Approve()));

    public ReleaseApplicationOutcome Reject(Guid id, string? reason) =>
        MapOutcome(repository.ApplyTransition(id, release => release.Reject(reason)));

    private static ReleaseApplicationOutcome MapOutcome(ReleaseOutcome? outcome) =>
        outcome switch
        {
            ReleaseOutcome.Success success => new ReleaseApplicationOutcome.Success(success.Release),
            ReleaseOutcome.ValidationFailure failure =>
                new ReleaseApplicationOutcome.ValidationFailure(failure.Field, failure.Message),
            ReleaseOutcome.InvalidState => new ReleaseApplicationOutcome.InvalidState(),
            null => new ReleaseApplicationOutcome.NotFound(),
            _ => throw new InvalidOperationException("Unexpected domain outcome.")
        };
}
