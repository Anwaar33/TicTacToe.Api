namespace TicTacToe.Domain.Entities;


public class ChatMessage
{
    public int Id { get; set; }                          // Message ki unique pehchaan
    public string Sender { get; set; } = "";             // Kis ne bheja
    public string Text { get; set; } = "";               // Message ka matn
    public DateTime Timestamp { get; set; } = DateTime.UtcNow; // Kab bheja

    // Ye batata hai message kis game ka hai
    public int GameId { get; set; }
    public Game? Game { get; set; }
}