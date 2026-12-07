
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        string serverUrl =
            Environment.GetEnvironmentVariable("SERVER_URL")
            ?? "http://localhost:5000";

        int clientId = ReadSetting("CLIENT_ID", "Client ID: ", 1);
        int numberOfMessages = ReadSetting(
            "MESSAGE_COUNT",
            "Number of messages: ",
            5
        );

        Console.WriteLine("==============================");
        Console.WriteLine($"CHAT CLIENT {clientId}");
        Console.WriteLine("==============================");
        Console.WriteLine($"Server: {serverUrl}");
        Console.WriteLine($"Messages: {numberOfMessages}");

        using HttpClient httpClient = new HttpClient
        {
            BaseAddress = new Uri(serverUrl)
        };

        for (int i = 1; i <= numberOfMessages; i++)
        {
            var message = new
            {
                ClientId = clientId,
                Content = $"Message {i} from Client {clientId}"
            };

            bool sent = false;

            // Retry while the server is starting
            for (int attempt = 1; attempt <= 20; attempt++)
            {
                try
                {
                    using HttpResponseMessage response =
                        await httpClient.PostAsJsonAsync("/message", message);

                    response.EnsureSuccessStatusCode();

                    string responseBody =
                        await response.Content.ReadAsStringAsync();

                    Console.WriteLine($"Message {i} sent successfully.");
                    Console.WriteLine($"Server response: {responseBody}");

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

    static int ReadSetting(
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
}










/*-----------------------------------------------------------------------------------
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("==============================");
        Console.WriteLine("       CHAT CLIENT");
        Console.WriteLine("==============================");

        Console.Write("Client ID: ");
        int clientId = int.Parse(Console.ReadLine() ?? "1");

        Console.Write("Number of messages: ");
        int numberOfMessages = int.Parse(Console.ReadLine() ?? "1");

        using HttpClient httpClient = new HttpClient();

        httpClient.BaseAddress = new Uri("http://localhost:5000");

        for (int i = 1; i <= numberOfMessages; i++)
        {
            var message = new
            {
                ClientId = clientId,
                Content = $"Message {i} from Client {clientId}"
            };

            try
            {
                HttpResponseMessage response =
                    await httpClient.PostAsJsonAsync("/message", message);

                response.EnsureSuccessStatusCode();

                string responseBody =
                    await response.Content.ReadAsStringAsync();

                Console.WriteLine($"Message {i} sent successfully.");
                Console.WriteLine($"Server response: {responseBody}");
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error communicating with server: {ex.Message}");
                break;
            }
        }

        Console.WriteLine("\nClient finished sending messages.");
        Console.WriteLine("Press Enter to close.");
        Console.ReadLine();
    }
}*/
