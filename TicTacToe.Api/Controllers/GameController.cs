using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicTacToe.Application.DTOs.Games;
using TicTacToe.Application.Interfaces.Services;

namespace TicTacToe.Api.Controllers
{


    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Requires a valid JWT token
    public class GameController : ControllerBase
    {
        private readonly IGameService _gameService;

        public GameController(IGameService gameService)
        {
            _gameService = gameService;
        }

        // GET api/game/{roomCode} -> current state of a game
        [HttpGet("{roomCode}")]
        public async Task<ActionResult<GameDto>> GetGame(string roomCode)
        {
            var game = await _gameService.GetGameAsync(roomCode);
            return Ok(game);
        }
    }
}