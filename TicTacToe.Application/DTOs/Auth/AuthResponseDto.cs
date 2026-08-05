namespace TicTacToe.Application.DTOs.Auth
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = "";      // JWT token (concert wala "pass")
        public string Username { get; set; } = "";   // Kis ka token hai
    }
}