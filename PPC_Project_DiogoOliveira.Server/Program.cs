
using System;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// Endpoint to check if the server is running
app.MapGet("/", () =>
{
    return Results.Ok("PPC Chat Server is running!");
});

// Endpoint to receive and process messages
app.MapPost("/message", (ChatMessage message) =>
{
    // Validate parameters
    if (message.Work < 1)
        return Results.BadRequest("Work must be at least 1.");

    if (!double.IsFinite(message.P) ||
        message.P < 0 ||
        message.P > 1)
        return Results.BadRequest("P must be between 0 and 1.");

    if (message.Threads < 1)
        return Results.BadRequest("Threads must be at least 1.");

    bool sequential = string.Equals(
        message.Mode,
        "sequential",
        StringComparison.OrdinalIgnoreCase
    );

    bool parallel = string.Equals(
        message.Mode,
        "parallel",
        StringComparison.OrdinalIgnoreCase
    );

    if (!sequential && !parallel)
        return Results.BadRequest(
            "Mode must be 'sequential' or 'parallel'."
        );

    // Measure processing time
    Stopwatch stopwatch = Stopwatch.StartNew();

    long checksum;

    if (sequential)
    {
        checksum = MessageProcessor.ProcessSequential(
            message.Work
        );
    }
    else
    {
        checksum = MessageProcessor.ProcessParallel(
            message.Work,
            message.P,
            message.Threads
        );
    }

    stopwatch.Stop();

    double processingTime = stopwatch.Elapsed.TotalMilliseconds;

    string modeName = sequential ? "Sequential" : "Parallel";

    // Save processing result to CSV
    CsvResultLogger.Save(
        message.RunId,
        message.ClientId,
        message.Content,
        modeName,
        message.Work,
        message.P,
        message.Threads,
        processingTime,
        checksum
    );

    // Log message and processing results
    Console.WriteLine(
        $"Received message from Client {message.ClientId}: {message.Content}"
    );

    Console.WriteLine(
        $"Mode: {modeName} | " +
        $"Work: {message.Work} | " +
        $"P: {message.P} | " +
        $"Threads: {message.Threads} | " +
        $"Time: {processingTime:F2} ms | " +
        $"Checksum: {checksum}"
    );

    // Return processing results
    return Results.Ok(new
    {
        Status = "Processed",
        ClientId = message.ClientId,
        Content = message.Content,
        Mode = modeName,
        Work = message.Work,
        P = message.P,
        Threads = message.Threads,
        ProcessingTimeMs = processingTime,
        Checksum = checksum
    });
});

// Start server
app.Run("http://0.0.0.0:5000");

// Structure of an incoming message
public record ChatMessage
{
    public string RunId { get; init; } = "";

    public int ClientId { get; init; }

    public string Content { get; init; } = "";

    public int Work { get; init; } = 1000;

    public double P { get; init; } = 0.5;

    public int Threads { get; init; } = 1;

    public string Mode { get; init; } = "parallel";
}
