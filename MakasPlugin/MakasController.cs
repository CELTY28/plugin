using AssettoServer.Server;
using Microsoft.AspNetCore.Mvc;

namespace MakasPlugin;

[ApiController]
public class MakasController : ControllerBase
{
    private readonly MakasService _makas;

    public MakasController(MakasService makas)
    {
        _makas = makas;
    }

    [HttpGet("/makas/leaderboard")]
    public IActionResult Leaderboard()
    {
        var top = _makas.GetTop(50).Select(t => new { guid = t.guid, name = t.name, points = t.points });
        return Ok(top);
    }
}
