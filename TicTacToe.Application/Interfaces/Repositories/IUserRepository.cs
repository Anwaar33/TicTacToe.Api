using TicTacToe.Domain.Entities;

namespace TicTacToe.Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);   // Username se user laao (login ke liye)
        Task AddAsync(User user);                           // Naya user daalo (register ke liye)
        Task SaveChangesAsync();
    }

}

