using AlunooAPI.DTOs;
using AlunooAPI.Services;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace AlunooAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CursoController : ControllerBase
{
    private readonly CursoService _cursoService;

    public CursoController(CursoService cursoService)
    {
        _cursoService = cursoService;
    }

    [HttpPost]
    public IActionResult Criar([FromBody] CreateCursoDTO dto)
    {
        try
        {
            var curso = _cursoService.Criar(dto.Nome);
            return Ok(curso);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    public IActionResult Listar()
    {
        var cursos = _cursoService.Listar();
        return Ok(cursos);
    }

    [HttpGet("{id}")]
    public IActionResult BuscarPorId(Guid id)
    {
        try
        {
            var curso = _cursoService.BuscarPorId(id);
            return Ok(curso);
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }
}
}