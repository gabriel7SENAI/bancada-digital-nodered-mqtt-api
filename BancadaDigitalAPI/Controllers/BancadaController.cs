using BancadaDigitalAPI.Data;
using BancadaDigitalAPI.Models;
using BancadaDigitalAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BancadaDigitalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BancadaController : ControllerBase
{
    private readonly BancadaState _estadoGlobal;
    private readonly AppDbContext _db;

    public BancadaController(BancadaState estadoGlobal, AppDbContext db)
    {
        _estadoGlobal = estadoGlobal;
        _db = db;
    }

    [HttpGet("atual")]
    public ActionResult<EstadoBancada> GetAtual()
    {
        return Ok(_estadoGlobal.Atual);
    }

    [HttpGet("historico")]
    public async Task<ActionResult<IEnumerable<RegistroBancada>>> GetHistorico()
    {
        var dados = await _db.Historico.OrderByDescending(r => r.DataHora).Take(50).ToListAsync();
        return Ok(dados);
    }
}
