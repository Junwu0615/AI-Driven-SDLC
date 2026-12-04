namespace ReleaseFlow.Domain;

public abstract record ReleaseOutcome
{
    private ReleaseOutcome()
    {
    }

    public sealed record Success(Release Release) : ReleaseOutcome;

    public sealed record ValidationFailure(string Field, string Message) : ReleaseOutcome;

    public sealed record InvalidState : ReleaseOutcome;
}
