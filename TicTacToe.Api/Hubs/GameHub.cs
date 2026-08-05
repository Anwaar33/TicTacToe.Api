using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using TicTacToe.Application.Interfaces.Services;

namespace TicTacToe.Api.Hubs
{
    [Authorize] // Only logged-in users (valid JWT) can connect
    public class GameHub : Hub
    {
        private readonly IGameService _gameService;

        public GameHub(IGameService gameService)
        {
            _gameService = gameService;
        }

        // Player creates a new game and becomes "X"
        public async Task CreateGame()
        {
            try
            {
                var username = Context.User?.Identity?.Name ?? "Unknown";
                var game = await _gameService.CreateGameAsync(username, Context.ConnectionId);

                // Put this connection into a group named after the room code
                await Groups.AddToGroupAsync(Context.ConnectionId, game.RoomCode);

                // Tell the caller their game was created
                await Clients.Caller.SendAsync("GameCreated", game);
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", ex.Message);
            }
        }

        // Player joins an existing game and becomes "O"
        public async Task JoinGame(string roomCode)
        {
            try
            {
                var username = Context.User?.Identity?.Name ?? "Unknown";
                var game = await _gameService.JoinGameAsync(roomCode, username, Context.ConnectionId);

                await Groups.AddToGroupAsync(Context.ConnectionId, roomCode);

                // Notify both players in the room that the game updated
                await Clients.Group(roomCode).SendAsync("GameUpdated", game);
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", ex.Message);
            }
        }

        // Player makes a move on a cell (0-8)
        public async Task MakeMove(string roomCode, int cell)
        {
            try
            {
                var game = await _gameService.MakeMoveAsync(roomCode, Context.ConnectionId, cell);

                // Broadcast the new board to both players
                await Clients.Group(roomCode).SendAsync("GameUpdated", game);
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", ex.Message);
            }
        }

        // Player sends a chat message to the other player
        public async Task SendMessage(string roomCode, string text)
        {
            try
            {
                var message = await _gameService.SendMessageAsync(roomCode, Context.ConnectionId, text);

                await Clients.Group(roomCode).SendAsync("MessageReceived", message);
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", ex.Message);
            }
        }
    }
}