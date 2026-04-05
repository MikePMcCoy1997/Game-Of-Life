// GameOfLife.Api/Controllers/BoardsController.cs
using GameOfLife.Api.Models.Dtos.Requests;
using GameOfLife.Api.Models.Dtos.Responses;
using GameOfLife.Core.Interfaces;
using GameOfLife.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class BoardsController : ControllerBase
{
    private readonly IGameOfLifeService _gameOfLife;
    private readonly BoardRepository _boardRepo;

    public BoardsController(IGameOfLifeService gameOfLife, BoardRepository boardRepo)
    {
        _gameOfLife = gameOfLife;
        _boardRepo = boardRepo;
    }

    [HttpPost]
    public async Task<IActionResult> CreateBoard([FromBody] CreateBoardRequest request)
    {
        // Model validation is performed by FluentValidation + API behavior
        if (request == null)
            return BadRequest(new { message = "Request body is required." });

        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var id = await _boardRepo.CreateAsync(request.Cells);

        var response = new BoardResponse { Id = id, Cells = request.Cells };

        return Ok(response);
    }

    [HttpGet("{id}/next")]
    public async Task<IActionResult> GetNext(Guid id)
    {
        var board = await _boardRepo.GetAsync(id);

        if (board == null)
            return NotFound();

        var next = _gameOfLife.GetNextState(board);

        return Ok(new BoardResponse { Id = id, Cells = next });
    }

    [HttpGet("{id}/future")]
    public async Task<IActionResult> GetFuture(Guid id, [FromQuery] int n)
    {
        if (n < 0)
            return BadRequest(new { message = "N must be >= 0." });

        var board = await _boardRepo.GetAsync(id);

        if (board == null)
            return NotFound();

        var result = _gameOfLife.GetNthState(board, n);

        return Ok(new BoardResponse { Id = id, Cells = result });
    }

    [HttpGet("{id}/final")]
    public async Task<IActionResult> GetFinal(Guid id)
    {
        var board = await _boardRepo.GetAsync(id);

        if (board == null)
            return NotFound();

        var result = _gameOfLife.GetFinalState(board);
        return Ok(new BoardResponse { Id = id, Cells = result });
    }
}
