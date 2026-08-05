using TicTacToe.Domain.Entities;

namespace TicTacToe.Application.Interfaces.Repositories
{
    public interface IGameRepository
    {
        Task<Game?> GetByRoomCodeAsync(string roomCode);  // Room code se game laao
        Task AddAsync(Game game);                          // Naya game database mein daalo
        Task SaveChangesAsync();                            // Tabdeeliyan database mein pakki karo
    }
}


