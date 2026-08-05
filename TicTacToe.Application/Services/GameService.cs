using TicTacToe.Application.DTOs.Games;
using TicTacToe.Application.Interfaces.Repositories;
using TicTacToe.Application.Interfaces.Services;
using TicTacToe.Domain.Entities;

namespace TicTacToe.Application.Services
{
    public class GameService : IGameService
    {
        private readonly IGameRepository _gameRepository;

        // Jeet ki 8 mumkin lines (3 row, 3 column, 2 diagonal)
        private static readonly int[][] Lines = new[]
        {
        new[]{0,1,2}, new[]{3,4,5}, new[]{6,7,8},
        new[]{0,3,6}, new[]{1,4,7}, new[]{2,5,8},
        new[]{0,4,8}, new[]{2,4,6}
    };

        // DI: repository ka interface yahan inject hota hai (EF Core ka naam tak nahi!)
        public GameService(IGameRepository gameRepository)
        {
            _gameRepository = gameRepository;
        }

        public async Task<GameDto> CreateGameAsync(string username, string connectionId)
        {
            var game = new Game
            {
                RoomCode = GenerateRoomCode(),
                Board = "---------",
                CurrentTurn = "X",
                Status = "WaitingForPlayer"
            };

            // Banane wala hamesha "X"
            game.Players.Add(new Player
            {
                Name = username,
                ConnectionId = connectionId,
                Symbol = "X"
            });

            await _gameRepository.AddAsync(game);
            await _gameRepository.SaveChangesAsync();

            return MapToDto(game);
        }

        public async Task<GameDto> JoinGameAsync(string roomCode, string username, string connectionId)
        {
            var game = await _gameRepository.GetByRoomCodeAsync(roomCode)
                ?? throw new KeyNotFoundException("Game not found.");

            if (game.Players.Count >= 2)
                throw new InvalidOperationException("Game is already full.");

            // Join karne wala "O"
            game.Players.Add(new Player
            {
                Name = username,
                ConnectionId = connectionId,
                Symbol = "O"
            });
            game.Status = "InProgress";

            await _gameRepository.SaveChangesAsync();
            return MapToDto(game);
        }

        public async Task<GameDto> MakeMoveAsync(string roomCode, string connectionId, int cell)
        {
            var game = await _gameRepository.GetByRoomCodeAsync(roomCode)
                ?? throw new KeyNotFoundException("Game not found.");

            if (game.Status != "InProgress")
                throw new InvalidOperationException("Game is not in progress.");

            var player = game.Players.FirstOrDefault(p => p.ConnectionId == connectionId)
                ?? throw new InvalidOperationException("You are not a player in this game.");

            if (player.Symbol != game.CurrentTurn)
                throw new InvalidOperationException("It is not your turn.");

            if (cell < 0 || cell > 8)
                throw new InvalidOperationException("Invalid cell.");

            var board = game.Board.ToCharArray();
            if (board[cell] != '-')
                throw new InvalidOperationException("Cell is already taken.");

            // Chaal lagao
            board[cell] = player.Symbol[0];
            game.Board = new string(board);

            // Jeet, draw, ya agli baari?
            if (CheckWin(board, player.Symbol[0], out var line))
            {
                game.Status = "Won";
                game.Winner = player.Symbol;
                game.WinningLine = string.Join(",", line!);
            }
            else if (!board.Contains('-'))
            {
                game.Status = "Draw";
            }
            else
            {
                game.CurrentTurn = game.CurrentTurn == "X" ? "O" : "X";
            }

            await _gameRepository.SaveChangesAsync();
            return MapToDto(game);
        }

        public async Task<ChatMessageDto> SendMessageAsync(string roomCode, string connectionId, string text)
        {
            var game = await _gameRepository.GetByRoomCodeAsync(roomCode)
                ?? throw new KeyNotFoundException("Game not found.");

            var player = game.Players.FirstOrDefault(p => p.ConnectionId == connectionId)
                ?? throw new InvalidOperationException("You are not a player in this game.");

            text = text.Trim();
            if (string.IsNullOrEmpty(text) || text.Length > 200)
                throw new InvalidOperationException("Message must be between 1 and 200 characters.");

            var message = new ChatMessage
            {
                Sender = player.Name,
                Text = text,
                Timestamp = DateTime.UtcNow
            };
            game.Messages.Add(message);
            await _gameRepository.SaveChangesAsync();

            return new ChatMessageDto
            {
                Sender = message.Sender,
                Text = message.Text,
                Timestamp = message.Timestamp
            };
        }

        // ---------- Helper (madadgaar) methods ----------

        private static string GenerateRoomCode()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var random = new Random();
            var code = new char[6];
            for (int i = 0; i < 6; i++)
                code[i] = chars[random.Next(chars.Length)];
            return new string(code);
        }

        private static bool CheckWin(char[] board, char symbol, out int[]? line)
        {
            foreach (var l in Lines)
            {
                if (board[l[0]] == symbol && board[l[1]] == symbol && board[l[2]] == symbol)
                {
                    line = l;
                    return true;
                }
            }
            line = null;
            return false;
        }

        private static GameDto MapToDto(Game game)
        {
            return new GameDto
            {
                RoomCode = game.RoomCode,
                Board = game.Board,
                CurrentTurn = game.CurrentTurn,
                Status = game.Status,
                Winner = game.Winner,
                WinningLine = game.WinningLine,
                Players = game.Players.Select(p => new PlayerDto
                {
                    Name = p.Name,
                    Symbol = p.Symbol
                }).ToList(),
                Messages = game.Messages.Select(m => new ChatMessageDto
                {
                    Sender = m.Sender,
                    Text = m.Text,
                    Timestamp = m.Timestamp
                }).ToList()
            };
        }

        public async Task<GameDto> GetGameAsync(string roomCode)
        {
            // Fetch the game with its players and messages, or fail if not found
            var game = await _gameRepository.GetByRoomCodeAsync(roomCode) ?? throw new KeyNotFoundException("Game not found.");

            return MapToDto(game);
        }
    }
}