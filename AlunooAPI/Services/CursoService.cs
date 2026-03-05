using AlunooAPI.Entities;
using AlunooAPI.Interfaces.IRepositories;
using AlunooAPI.Interfaces.IServices;

namespace AlunooAPI.Services
{
    public class CursoService : ICursoService
    {
        private readonly ICursoRepository _cursoRepository;

        public CursoService(ICursoRepository cursoRepository)
        {
            _cursoRepository = cursoRepository;
        }

        public Curso Criar(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new Exception("O nome do curso é obrigatório!");

            if (nome.Length > 100)
                throw new Exception("O nome do curso deve ter no máximo 100 caracteres");

            var curso = new Curso
            {
                Nome = nome,
                CreatedAt = DateTime.Now,
            };

            _cursoRepository.Add(curso);

            return curso;
        }

        public List<Curso> Listar()
        {
            return _cursoRepository.GetAll();
        }

        public Curso BuscarPorId(Guid id)
        {
            var curso = _cursoRepository.GetById(id);

            if (curso == null)
                throw new Exception("Curso não encontrado");

            return curso;
        }

    }
}