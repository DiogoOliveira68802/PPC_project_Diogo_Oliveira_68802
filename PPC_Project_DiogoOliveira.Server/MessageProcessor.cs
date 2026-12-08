
using System;
using System.Threading;
using System.Threading.Tasks;

public static class MessageProcessor
{
    // Sequential execution: processes the entire workload
    public static long ProcessSequential(int work)
    {
        ValidateWork(work);

        return ComputeRange(0, work);
    }

    // Parallel execution: separates sequential and parallelizable work
    public static long ProcessParallel(
        int work,
        double p,
        int threads)
    {
        ValidateWork(work);

        if (p < 0 || p > 1 || !double.IsFinite(p))
            throw new ArgumentOutOfRangeException(
                nameof(p),
                "P must be between 0 and 1."
            );

        if (threads < 1)
            throw new ArgumentOutOfRangeException(
                nameof(threads),
                "Number of threads must be at least 1."
            );

        // Calculate how much work belongs to each part
        int sequentialWork = (int)(work * (1.0 - p));

        // Sequential part
        long sequentialResult = ComputeRange(
            0,
            sequentialWork
        );

        // Parallelizable part
        long parallelResult = 0;

        int parallelStart = sequentialWork;

        if (parallelStart < work)
        {
            ParallelOptions options = new ParallelOptions
            {
                MaxDegreeOfParallelism = threads
            };

            Parallel.For(
                parallelStart,
                work,
                options,
                () => 0L,

                (i, state, localResult) =>
                {
                    return localResult + ComputeUnit(i);
                },

                localResult =>
                {
                    Interlocked.Add(
                        ref parallelResult,
                        localResult
                    );
                }
            );
        }

        return sequentialResult + parallelResult;
    }

    // Performs calculations for a specific range
    private static long ComputeRange(int start, int end)
    {
        long result = 0;

        for (int i = start; i < end; i++)
        {
            result += ComputeUnit(i);
        }

        return result;
    }

    // One unit of computational work
    private static long ComputeUnit(int value)
    {
        long x = value + 1;

        for (int i = 0; i < 100; i++)
        {
            x = (x * 31 + i) % 1000000007;
        }

        return x;
    }

    private static void ValidateWork(int work)
    {
        if (work < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(work),
                "Work must be at least 1."
            );
        }
    }
}
