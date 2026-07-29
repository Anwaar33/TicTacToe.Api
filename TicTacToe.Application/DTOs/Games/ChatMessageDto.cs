namespace TicTacToe.Application.DTOs.Games;

public class ChatMessageDto
{
    public string Sender { get; set; } = "";      // Kis ne bheja
    public string Text { get; set; } = "";        // Message
    public DateTime Timestamp { get; set; }        // Kab bheja
}