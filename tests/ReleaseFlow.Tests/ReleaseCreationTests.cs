using ReleaseFlow.Domain;

namespace ReleaseFlow.Tests;

public sealed class ReleaseCreationTests
{
    [Fact]
    public void CreateReturnsDraftWithGeneratedIdAndUnchangedInput()
    {
        var outcome = Release.Create(" ReleaseFlow ", " build/main+42 ");

        var success = Assert.IsType<ReleaseOutcome.Success>(outcome);
        var release = success.Release;
        Assert.NotEqual(Guid.Empty, release.Id);
        Assert.Equal(" ReleaseFlow ", release.ApplicationName);
        Assert.Equal(" build/main+42 ", release.Version);
        Assert.Equal(ReleaseStatus.Draft, release.Status);
        Assert.Null(release.RejectionReason);
    }

    [Fact]
    public void CreateAllowsDuplicateApplicationNameAndVersion()
    {
        var first = Assert.IsType<ReleaseOutcome.Success>(Release.Create("ReleaseFlow", "1.0"));
        var second = Assert.IsType<ReleaseOutcome.Success>(Release.Create("ReleaseFlow", "1.0"));

        Assert.NotEqual(first.Release.Id, second.Release.Id);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \t\n")]
    public void CreateRejectsMissingOrBlankApplicationName(string? applicationName)
    {
        var outcome = Release.Create(applicationName, "1.0");

        var failure = Assert.IsType<ReleaseOutcome.ValidationFailure>(outcome);
        Assert.Equal("applicationName", failure.Field);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \t\n")]
    public void CreateRejectsMissingOrBlankVersion(string? version)
    {
        var outcome = Release.Create("ReleaseFlow", version);

        var failure = Assert.IsType<ReleaseOutcome.ValidationFailure>(outcome);
        Assert.Equal("version", failure.Field);
    }

    [Fact]
    public void ReleaseSnapshotExposesOnlyReadOnlyProperties()
    {
        var type = typeof(Release);

        Assert.True(type.IsSealed);
        Assert.Empty(type.GetConstructors());
        Assert.All(type.GetProperties(), property => Assert.False(property.CanWrite));
    }
}
