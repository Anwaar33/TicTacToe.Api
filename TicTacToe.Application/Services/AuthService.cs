using TicTacToe.Application.DTOs.Auth;
using TicTacToe.Application.Interfaces.Repositories;
using TicTacToe.Application.Interfaces.Services;
using TicTacToe.Domain.Entities;

namespace TicTacToe.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;

        public AuthService(IUserRepository userRepository, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            // Pehle dekho username pehle se to nahi
            var existing = await _userRepository.GetByUsernameAsync(dto.Username);
            if (existing != null)
                throw new InvalidOperationException("Username is already taken.");

            var user = new User
            {
                Username = dto.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password) // password hash karo
            };

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            var token = _tokenService.CreateToken(user);
            return new AuthResponseDto { Token = token, Username = user.Username };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _userRepository.GetByUsernameAsync(dto.Username)
                ?? throw new InvalidOperationException("Invalid username or password.");

            // Diya hua password, hash se milaao
            bool valid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!valid)
                throw new InvalidOperationException("Invalid username or password.");

            var token = _tokenService.CreateToken(user);
            return new AuthResponseDto { Token = token, Username = user.Username };
        }
    }
}