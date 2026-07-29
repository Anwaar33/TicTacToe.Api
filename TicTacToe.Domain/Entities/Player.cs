namespace TicTacToe.Domain.Entities;

public class Player
{
    public int Id { get; set; }                  // Player ki unique pehchaan
    public string Name { get; set; } = "";       // Khiladi ka naam
    public string ConnectionId { get; set; } = ""; // Connect hone par mila pehchaan number
    public string Symbol { get; set; } = "";     // "X" ya "O"

    // Ye batata hai player kis game ka hissa hai
    public int GameId { get; set; }
    public Game? Game { get; set; }
}