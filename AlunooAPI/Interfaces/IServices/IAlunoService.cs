using AlunooAPI.Entities;

namespace AlunooAPI.Interfaces.IServices
{
    public interface IAlunoService
    {
        Aluno Matricular(string firstName, string email, Guid cursoId);
        List<Aluno> Listar();
    }
}