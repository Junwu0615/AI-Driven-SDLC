using ReleaseFlow.Domain;

namespace ReleaseFlow.Application;

public interface IReleaseRepository
{
    bool TryAdd(Release release);
    Release? Find(Guid id);

    // A missing ID returns null without evaluating the synchronous domain operation.
    ReleaseOutcome? ApplyTransition(Guid id, Func<Release, ReleaseOutcome> transition);
}
