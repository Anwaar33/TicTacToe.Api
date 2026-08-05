using TicTacToe.Application.DTOs.Games;

namespace TicTacToe.Application.Interfaces.Services
{
    public interface IGameService
    {
        Task<GameDto> CreateGameAsync(string username, string connectionId);
        Task<GameDto> JoinGameAsync(string roomCode, string username, string connectionId);
        Task<GameDto> MakeMoveAsync(string roomCode, string connectionId, int cell);
        Task<ChatMessageDto> SendMessageAsync(string roomCode, string connectionId, string text);
        Task<GameDto> GetGameAsync(string roomCode);
    }
}
