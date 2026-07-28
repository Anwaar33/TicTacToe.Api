namespace TicTacToe.Api.Models;

public class ChatMessage
{
    public string Sender { get; set; } = "";                  // Kis ne message bheja (naam)
    public string Text { get; set; } = "";                    // Message ka matn (text)
    public DateTime Timestamp { get; set; } = DateTime.UtcNow; // Message kab bheja gaya (time)
}