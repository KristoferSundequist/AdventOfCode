public class Finder
{
    public static int GetStartIndex(long startLength, long index)
    {
        var prevIndex = GetPrevIndex(startLength, index);
        if (prevIndex == index)
        {
            return (int)prevIndex;
        }
        return GetStartIndex(startLength, prevIndex);
    }

    public static long GetPrevIndex(long startLength, long index)
    {
        if (index < startLength)
        {
            return index;
        }
        var step = GetStepsNeeded(startLength, index);
        var stepStartIndex = StepToLength(startLength, step);
        var offset = index - stepStartIndex;
        var prevIndex = step + step - offset - 2;
        //Console.WriteLine($"index: {index}, stepsNeeded: {step}, offset: {offset}, prevIndex: {prevIndex}");
        return prevIndex;
    }

    public static int GetStepsNeeded(long startLength, long index)
    {
        double q = 2 * startLength - 2 * index;
        var x1 = -0.5 + Math.Sqrt(0.5 * 0.5 - q);
        var x2 = -0.5 - Math.Sqrt(0.5 * 0.5 - q);
        return (int)Math.Floor(Math.Max(x1, x2)) + 1;
    }

    public static long StepToLength(long startLength, long step)
    {
        step = step - 1;
        return startLength + (long)Math.Floor(0.5 * (step * step + step));
    }
}