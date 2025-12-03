
using System.Diagnostics;

class CancelParallelLoops
{
    public static void Execute()
    {
        var nums = Enumerable.Range(0,100).ToArray();

        long total = 0;

        CancellationTokenSource cts = new CancellationTokenSource();

        ParallelOptions parallelOptions = new ParallelOptions
        {
            CancellationToken = cts.Token,
            MaxDegreeOfParallelism = Environment.ProcessorCount
        };

        Parallel.ForEach(nums, parallelOptions, (i) =>
        {
            System.Console.WriteLine(i);
            Task.Delay(100);
        });
    }
}