using ReleaseFlow.Application;
using ReleaseFlow.Domain;

namespace ReleaseFlow.Api.Infrastructure;

public sealed class InMemoryReleaseRepository : IReleaseRepository
{
    private readonly Lock gate = new();
    private readonly Dictionary<Guid, Release> releases = new();

    public bool TryAdd(Release release)
    {
        lock (gate)
        {
            return releases.TryAdd(release.Id, release);
        }
    }

    public Release? Find(Guid id)
    {
        lock (gate)
        {
            return releases.GetValueOrDefault(id);
        }
    }

    public ReleaseOutcome? ApplyTransition(Guid id, Func<Release, ReleaseOutcome> transition)
    {
        lock (gate)
        {
            if (!releases.TryGetValue(id, out var current))
            {
                return null;
            }

            var outcome = transition(current);
            if (outcome is ReleaseOutcome.Success success)
            {
                if (success.Release.Id != id)
                {
                    throw new InvalidOperationException("A transition must preserve the release ID.");
                }

                releases[id] = success.Release;
            }

            return outcome;
        }
    }
}
