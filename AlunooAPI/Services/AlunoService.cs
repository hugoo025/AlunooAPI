using AlunooAPI.Entities;
using AlunooAPI.Interfaces.IRepositories;
using AlunooAPI.Interfaces.IServices;

namespace AlunooAPI.Services
{
    public class AlunoService : IAlunoService
    {
        private readonly IAlunoRepository _repository;

        public AlunoService(IAlunoRepository repository)
        {
            _repository = repository;
        }

        public Aluno Matricular(string firstName, string email, Guid cursoId)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new Exception("O nome é obrigatório!");

            if (firstName.Length > 50)
                throw new Exception("O nome deve ter no máximo 50 caracteres!");

            if (!email.EndsWith("@faculdade.edu"))
                throw new Exception("O e-mail deve terminar com @faculdade.edu!");

            var alunoExistente = _repository.GetByEmail(email);
            if (alunoExistente != null)
                throw new Exception("Já existe um aluno cadastrado com este e-mail!");

            if (cursoId == Guid.Empty)
                throw new Exception("O Id do curso é obrigatório!");

            var aluno = new Aluno
            {
                FirstName = firstName,
                Email = email,
                CursoId = cursoId,
                CreatedAt = DateTime.Now
            };

            _repository.Add(aluno);

            return aluno;
        }

        public List<Aluno> Listar()
        {
            return _repository.GetAll();
        }
    }
}
