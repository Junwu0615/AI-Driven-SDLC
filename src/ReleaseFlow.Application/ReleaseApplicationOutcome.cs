using ReleaseFlow.Domain;

namespace ReleaseFlow.Application;

public abstract record ReleaseApplicationOutcome
{
    private ReleaseApplicationOutcome()
    {
    }

    public sealed record Success(Release Release) : ReleaseApplicationOutcome;
    public sealed record ValidationFailure(string Field, string Message) : ReleaseApplicationOutcome;
    public sealed record InvalidState : ReleaseApplicationOutcome;
    public sealed record NotFound : ReleaseApplicationOutcome;
}
