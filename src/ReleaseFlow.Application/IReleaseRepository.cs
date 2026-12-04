using ReleaseFlow.Domain;

namespace ReleaseFlow.Application;

public interface IReleaseRepository
{
    bool TryAdd(Release release);
    Release? Find(Guid id);

    // A missing ID returns null without invoking the callback.
    // The callback must run a pure, synchronous domain operation on the supplied current snapshot.
    // The in-memory store checks identity on success and relies on the caller for snapshot provenance.
    ReleaseOutcome? ApplyTransition(Guid id, Func<Release, ReleaseOutcome> transition);
}
