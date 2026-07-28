namespace TicTacToe.Api.Models;

public class Game
{
    public string RoomCode { get; set; } = "";              // Game room ka code (jaise "ABC123")
    public string[] Board { get; set; } = new string[9];    // 9 khaane: "", "X", ya "O"
    public string? PlayerXConnectionId { get; set; }         // Player X ka pehchaan number
    public string? PlayerOConnectionId { get; set; }         // Player O ka pehchaan number
    public string PlayerXName { get; set; } = "";            // Player X ka naam
    public string PlayerOName { get; set; } = "";            // Player O ka naam
    public string CurrentTurn { get; set; } = "X";           // Abhi kis ki baari hai ("X" ya "O")
    public string Status { get; set; } = "WaitingForPlayer"; // Game ki halat
    public string? Winner { get; set; }                      // Kaun jeeta ("X", "O", ya koi nahi)
    public int[]? WinningLine { get; set; }                  // Jeetne wali teen khaanon ki jagah
    public List<ChatMessage> Messages { get; set; } = new(); // Chat ke saare messages
}