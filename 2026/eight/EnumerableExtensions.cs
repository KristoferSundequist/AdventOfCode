public static class EnumerableExtensions
{
    extension(Enumerable)
    {
        public static IEnumerable<long> Range(long start, int count)
        {
            var currentNumber = start;
            for (var i = 0; i < count; i++)
            {
                yield return currentNumber;
                currentNumber++;
            }
        }
    }
}