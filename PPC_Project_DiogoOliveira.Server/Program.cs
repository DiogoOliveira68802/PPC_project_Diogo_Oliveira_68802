
var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// Endpoint to check if the server is running
app.MapGet("/", () =>
{
    return Results.Ok("PPC Chat Server is running!");
});

// Endpoint to receive messages from clients
app.MapPost("/message", (ChatMessage message) =>
{
    Console.WriteLine(
        $"Received message from Client {message.ClientId}: {message.Content}"
    );

    return Results.Ok(new
    {
        Status = "Received",
        ClientId = message.ClientId,
        Content = message.Content
    });
});

// Start server
app.Run("http://0.0.0.0:5000");

// Message structure
public record ChatMessage(
    int ClientId,
    string Content
);
