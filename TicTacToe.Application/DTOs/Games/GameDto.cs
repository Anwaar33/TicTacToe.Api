namespace TicTacToe.Application.DTOs.Games;

public class GameDto
{
    public string RoomCode { get; set; } = "";                 // Room ka code
    public string Board { get; set; } = "";                    // 9 khaanon ki halat
    public string CurrentTurn { get; set; } = "";              // Kis ki baari
    public string Status { get; set; } = "";                   // Game ki halat
    public string? Winner { get; set; }                        // Kaun jeeta
    public string? WinningLine { get; set; }                   // Jeetne wali line
    public List<PlayerDto> Players { get; set; } = new();      // Khiladi (safe shakal mein)
    public List<ChatMessageDto> Messages { get; set; } = new(); // Chat (safe shakal mein)
}