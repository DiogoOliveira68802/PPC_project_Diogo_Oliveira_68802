
using System;
using System.Globalization;
using System.IO;
using System.Text;

public static class CsvResultLogger
{
    private static readonly object FileLock = new();

    public static void Save(
        string runId,
        int clientId,
        string content,
        string mode,
        int work,
        double p,
        int threads,
        double processingTimeMs,
        long checksum)
    {
        string filePath =
            Environment.GetEnvironmentVariable("RESULTS_PATH")
            ?? Path.Combine(
                AppContext.BaseDirectory,
                "results.csv"
            );

        string? directory = Path.GetDirectoryName(filePath);

        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        lock (FileLock)
        {
            bool needsHeader =
                !File.Exists(filePath) ||
                new FileInfo(filePath).Length == 0;

            using StreamWriter writer = new StreamWriter(
                filePath,
                append: true,
                encoding: new UTF8Encoding(false)
            );

            if (needsHeader)
            {
                writer.WriteLine(
                    "TimestampUtc,RunId,ClientId,Content,Mode," +
                    "Work,P,Threads,ProcessingTimeMs,Checksum"
                );
            }

            string timestamp = DateTimeOffset.UtcNow.ToString(
                "O",
                CultureInfo.InvariantCulture
            );

            writer.WriteLine(
                $"{Escape(timestamp)}," +
                $"{Escape(runId)}," +
                $"{clientId}," +
                $"{Escape(content)}," +
                $"{Escape(mode)}," +
                $"{work}," +
                $"{p.ToString(CultureInfo.InvariantCulture)}," +
                $"{threads}," +
                $"{processingTimeMs.ToString(CultureInfo.InvariantCulture)}," +
                $"{checksum}"
            );
        }
    }

    private static string Escape(string value)
    {
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}
