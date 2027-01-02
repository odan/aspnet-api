namespace Demo.Tests;

using NLog.Targets;

public static class MemoryTargetExtensions
{
    public static void ShouldHaveMessage(this MemoryTarget target, string messageTemplate)
    {
        target.Logs.Should().Contain(messageTemplate);
    }
}
