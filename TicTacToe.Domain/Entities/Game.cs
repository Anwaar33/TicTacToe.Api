namespace TicTacToe.Domain.Entities;
public class Game
{
    public int Id { get; set; }                       // Database ki unique pehchaan (Primary Key)
    public string RoomCode { get; set; } = "";        // Game room ka code
    public string Board { get; set; } = "---------";  // 9 akshar: '-' khali, 'X', ya 'O'
    public string CurrentTurn { get; set; } = "X";    // Abhi kis ki baari
    public string Status { get; set; } = "WaitingForPlayer"; // Game ki halat
    public string? Winner { get; set; }               // Kaun jeeta ("X"/"O"/koi nahi)
    public string? WinningLine { get; set; }          // Jeetne wali khaanein, jaise "0,1,2"
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // Game kab bana

    // Rishtey (relationships) — ek game ke andar players aur messages hote hain
    public List<Player> Players { get; set; } = new();
    public List<ChatMessage> Messages { get; set; } = new();
}