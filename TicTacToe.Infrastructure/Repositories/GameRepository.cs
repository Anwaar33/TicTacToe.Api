using Microsoft.EntityFrameworkCore;
using TicTacToe.Application.Interfaces.Repositories;
using TicTacToe.Domain.Entities;
using TicTacToe.Infrastructure.Data;

namespace TicTacToe.Infrastructure.Repositories;

public class GameRepository : IGameRepository
{
    private readonly AppDbContext _context;

    // DI ke zariye AppDbContext yahan "inject" hota hai
    public GameRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Game?> GetByRoomCodeAsync(string roomCode)
    {
        return await _context.Games
            .Include(g => g.Players)    // game ke saath uske players bhi laao
            .Include(g => g.Messages)   // aur chat messages bhi
            .FirstOrDefaultAsync(g => g.RoomCode == roomCode);
    }

    public async Task AddAsync(Game game)
    {
        await _context.Games.AddAsync(game);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}