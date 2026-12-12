using NUnit.Framework;

[TestFixture]
public class FinderTests
{
    [TestCase(5, 5, 0)]
    [TestCase(5, 12, 5)]
    [TestCase(5, 26, 12)]
    [TestCase(5, 96, 26)]
    public void Finder_GetPrevIndex(long startLength, long index, long expectedPrevIndex)
    {
        Assert.That(Finder.GetPrevIndex(startLength, index), Is.EqualTo(expectedPrevIndex));
    }

    [TestCase(5, 25, 6)]
    [TestCase(5, 26, 7)]
    [TestCase(5, 32, 7)]
    [TestCase(5, 33, 8)]
    [TestCase(5, 5, 1)]
    [TestCase(5, 6, 2)]
    [TestCase(5, 96, 14)]
    public void Finder_GetStep(long startLength, long index, long expectedStep)
    {
        Assert.That(Finder.GetStepsNeeded(startLength, index), Is.EqualTo(expectedStep));
    }

    [TestCase(5, 7, 26)]
    [TestCase(5, 8, 33)]
    [TestCase(5, 1, 5)]
    public void Finder_StepToLength(long startLength, long step, long expectedLength)
    {
        Assert.That(Finder.StepToLength(startLength, step), Is.EqualTo(expectedLength));
    }
}