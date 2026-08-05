using TicTacToe.Domain.Entities;

namespace TicTacToe.Application.Interfaces.Services
{
    public interface ITokenService
    {
        string CreateToken(User user);
    }
}
