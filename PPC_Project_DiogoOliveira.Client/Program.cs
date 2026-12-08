
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Globalization;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        string serverUrl =
            Environment.GetEnvironmentVariable("SERVER_URL")
            ?? "http://localhost:5000";

        // Read experimental parameters
        int clientId = ReadIntSetting("CLIENT_ID", "Client ID: ", 1);

        int numberOfMessages = ReadIntSetting(
            "MESSAGE_COUNT",
            "Number of messages: ",
            5
        );

        int work = ReadIntSetting(
            "WORK",
            "Work per message: ",
            1000
        );

        double p = ReadDoubleSetting(
            "P",
            "Parallelizable proportion (0-1): ",
            0.5
        );

        int threads = ReadIntSetting(
            "THREADS",
            "Number of processing threads: ",
            1
        );

        string mode = ReadStringSetting(
            "MODE",
            "Execution mode (sequential/parallel): ",
            "parallel"
        ).ToLowerInvariant();

        string runId = ReadStringSetting(
            "RUN_ID",
            "Experiment ID: ",
            DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")
        );

        // Validate parameters
        if (clientId < 1 || numberOfMessages < 1 || work < 1 ||
            threads < 1 || p < 0 || p > 1 || !double.IsFinite(p))
        {
            Console.WriteLine("Invalid experimental parameters.");
            return;
        }

        if (mode != "sequential" && mode != "parallel")
        {
            Console.WriteLine("Mode must be sequential or parallel.");
            return;
        }

        Console.WriteLine("==============================");
        Console.WriteLine($"CHAT CLIENT {clientId}");
        Console.WriteLine("==============================");
        Console.WriteLine($"Server: {serverUrl}");
        Console.WriteLine($"Messages: {numberOfMessages}");
        Console.WriteLine($"Work: {work}");
        Console.WriteLine($"P: {p}");
        Console.WriteLine($"Threads: {threads}");
        Console.WriteLine($"Mode: {mode}");
        Console.WriteLine($"Experiment ID: {runId}");

        using HttpClient httpClient = new HttpClient
        {
            BaseAddress = new Uri(serverUrl)
        };

        for (int i = 1; i <= numberOfMessages; i++)
        {
            var message = new
            {
                RunId = runId,
                ClientId = clientId,
                Content = $"Message {i} from Client {clientId}",
                Work = work,
                P = p,
                Threads = threads,
                Mode = mode,
            };

            bool sent = false;

            // Retry while the server is starting
            for (int attempt = 1; attempt <= 20; attempt++)
            {
                try
                {
                    using HttpResponseMessage response =
                        await httpClient.PostAsJsonAsync(
                            "/message",
                            message
                        );

                    response.EnsureSuccessStatusCode();

                    string responseBody =
                        await response.Content.ReadAsStringAsync();

                    Console.WriteLine(
                        $"Message {i} processed successfully."
                    );

                    Console.WriteLine(
                        $"Server response: {responseBody}"
                    );

                    sent = true;
                    break;
                }
                catch (HttpRequestException ex)
                {
                    if (attempt == 20)
                    {
                        Console.WriteLine(
                            $"Could not contact server: {ex.Message}"
                        );
                        return;
                    }

                    Console.WriteLine("Server not ready. Retrying...");
                    await Task.Delay(1000);
                }
            }

            if (!sent)
                return;
        }

        Console.WriteLine("\nClient finished sending messages.");
    }

    static int ReadIntSetting(
        string environmentVariable,
        string prompt,
        int defaultValue)
    {
        string? configuredValue =
            Environment.GetEnvironmentVariable(environmentVariable);

        if (int.TryParse(configuredValue, out int configuredNumber))
            return configuredNumber;

        Console.Write(prompt);

        string? input = Console.ReadLine();

        return int.TryParse(input, out int value)
            ? value
            : defaultValue;
    }

    static double ReadDoubleSetting(
        string environmentVariable,
        string prompt,
        double defaultValue)
    {
        string? configuredValue =
            Environment.GetEnvironmentVariable(environmentVariable);

        if (double.TryParse(
            configuredValue,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out double configuredNumber))
        {
            return configuredNumber;
        }

        Console.Write(prompt);

        string? input = Console.ReadLine();

        return double.TryParse(
            input,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out double value)
            ? value
            : defaultValue;
    }

    static string ReadStringSetting(
        string environmentVariable,
        string prompt,
        string defaultValue)
    {
        string? configuredValue =
            Environment.GetEnvironmentVariable(environmentVariable);

        if (!string.IsNullOrWhiteSpace(configuredValue))
            return configuredValue.Trim();

        Console.Write(prompt);

        string? input = Console.ReadLine();

        return string.IsNullOrWhiteSpace(input)
            ? defaultValue
            : input.Trim();
    }
}
