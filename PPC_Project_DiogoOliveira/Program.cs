using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.Clear();

            Console.WriteLine("======================================");
            Console.WriteLine("       CHAT PARALLELISM BENCHMARK");
            Console.WriteLine("======================================");

            int clients = ReadInt("Number of simulated clients: ", 1);
            int messages = ReadInt("Total number of messages: ", 1);
            int work = ReadInt("Work per message (iterations): ", 1000);
            double p = ReadDouble("Parallelizable proportion (0.5 - 0.9): ", 0.5);
            int threads = ReadInt("Number of threads: ", 1);

            if (p < 0 || p > 1)
            {
                Console.WriteLine("P must be between 0 and 1.");
                Console.WriteLine("Press Enter to try again...");
                Console.ReadLine();
                continue;
            }

            Console.WriteLine("\nChoose execution mode:");
            Console.WriteLine("1 - Sequential");
            Console.WriteLine("2 - Parallel");

            int mode = ReadInt("Mode: ", 1);

            if (mode != 1 && mode != 2)
            {
                Console.WriteLine("Invalid mode.");
                Console.WriteLine("Press Enter to try again...");
                Console.ReadLine();
                continue;
            }

            int[] clientMessages = GenerateMessages(clients, messages);

            Console.WriteLine("\nStarting benchmark...\n");

            Stopwatch stopwatch = Stopwatch.StartNew();

            long result;

            if (mode == 1)
            {
                result = RunSequential(messages, work);
            }
            else
            {
                result = RunParallel(messages, work, p, threads);
            }

            stopwatch.Stop();

            double elapsedMs = stopwatch.Elapsed.TotalMilliseconds;
            double throughput = messages / stopwatch.Elapsed.TotalSeconds;

            Console.WriteLine("========== RESULTS ==========");
            Console.WriteLine($"Clients:             {clients}");
            Console.WriteLine($"Messages:            {messages}");
            Console.WriteLine($"Work per message:    {work}");
            Console.WriteLine($"Parallel fraction P: {p}");
            Console.WriteLine($"Threads:             {threads}");
            Console.WriteLine($"Execution mode:      {(mode == 1 ? "Sequential" : "Parallel")}");
            Console.WriteLine($"Execution time:      {elapsedMs:F2} ms");
            Console.WriteLine($"Throughput:          {throughput:F2} messages/sec");
            Console.WriteLine($"Result checksum:     {result}");
            Console.WriteLine("============================");

            SaveResult(
                clients,
                messages,
                work,
                p,
                threads,
                mode,
                elapsedMs,
                throughput
            );

            Console.WriteLine("\nResults saved to results.csv");

            Console.WriteLine("\nWhat would you like to do?");
            Console.WriteLine("1 - Run another simulation");
            Console.WriteLine("2 - Exit");

            int choice = ReadInt("Choice: ", 1);

            if (choice == 2)
            {
                running = false;
            }
        }

        Console.WriteLine("\nBenchmark finished. Press Enter to close.");
        Console.ReadLine();
    }


    // Simulates the distribution of messages between clients
    static int[] GenerateMessages(int clients, int messages)
    {
        int[] distribution = new int[clients];

        for (int i = 0; i < messages; i++)
        {
            int clientId = i % clients;
            distribution[clientId]++;
        }

        return distribution;
    }

    // Sequential execution
    static long RunSequential(int messages, int work)
    {
        long totalResult = 0;

        for (int i = 0; i < messages; i++)
        {
            totalResult += ComputeWork(work);
        }

        return totalResult;
    }

    // Parallel execution
    static long RunParallel(
        int messages,
        int work,
        double p,
        int threads)
    {
        long totalResult = 0;

        int sequentialWork = (int)(work * (1.0 - p));
        int parallelWork = work - sequentialWork;

        ParallelOptions options = new ParallelOptions
        {
            MaxDegreeOfParallelism = threads
        };

        for (int message = 0; message < messages; message++)
        {
            // Sequential part
            long sequentialResult = ComputeWork(sequentialWork);

            // Parallelizable part
            long parallelResult = 0;

            Parallel.For(
                0,
                parallelWork,
                options,
                () => 0L,

                (i, state, localResult) =>
                {
                    return localResult + ComputeUnit(i);
                },

                localResult =>
                {
                    System.Threading.Interlocked.Add(
                        ref parallelResult,
                        localResult
                    );
                }
            );

            totalResult += sequentialResult + parallelResult;
        }

        return totalResult;
    }

    // Simulates CPU-intensive work
    static long ComputeWork(int iterations)
    {
        long result = 0;

        for (int i = 0; i < iterations; i++)
        {
            result += ComputeUnit(i);
        }

        return result;
    }

    // One unit of computational work
    static long ComputeUnit(int value)
    {
        long x = value + 1;

        for (int i = 0; i < 100; i++)
        {
            x = (x * 31 + i) % 1000000007;
        }

        return x;
    }

    // Save measurements to CSV
    static void SaveResult(
        int clients,
        int messages,
        int work,
        double p,
        int threads,
        int mode,
        double elapsedMs,
        double throughput)
    {
        string file = "results.csv";

        bool fileExists = File.Exists(file);

        using (StreamWriter writer = new StreamWriter(file, true))
        {
            if (!fileExists)
            {
                writer.WriteLine(
                    "Clients,Messages,Work,P,Threads,Mode,TimeMs,Throughput"
                );
            }

            writer.WriteLine(
                $"{clients},{messages},{work},{p},{threads}," +
                $"{(mode == 1 ? "Sequential" : "Parallel")}," +
                $"{elapsedMs:F2},{throughput:F2}"
            );
        }
    }

    static int ReadInt(string message, int defaultValue)
    {
        Console.Write(message);

        string? input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
            return defaultValue;

        return int.TryParse(input, out int value)
            ? value
            : defaultValue;
    }

    static double ReadDouble(string message, double defaultValue)
    {
        Console.Write(message);

        string? input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
            return defaultValue;

        return double.TryParse(
            input,
            System.Globalization.CultureInfo.InvariantCulture,
            out double value
        )
            ? value
            : defaultValue;
    }
}