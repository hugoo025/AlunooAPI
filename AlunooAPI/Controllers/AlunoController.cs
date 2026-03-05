using AlunooAPI.DTOs;
using AlunooAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace AlunooAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlunoController : ControllerBase
    {
        private readonly AlunoService _alunoService;

        public AlunoController(AlunoService alunoService)
        {
            _alunoService = alunoService;
        }

        [HttpPost]
        public IActionResult Criar([FromBody] CreateAlunoDTO dto)
        {
            try
            {
                var aluno = _alunoService.Matricular(
                    dto.FirstName,
                    dto.Email,
                    dto.CursoId
                );

                return Ok(aluno);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet]
        public IActionResult Listar()
        {
            var alunos = _alunoService.Listar();
            return Ok(alunos);
        }
    }
}