using AlunooAPI.Entities;

namespace AlunooAPI.Interfaces.IRepositories
{
    public interface IAlunoRepository
    {
        void Add(Aluno aluno);
        List<Aluno> GetAll();
        Aluno GetByEmail(string email);
        Aluno GetById(Guid id);
    }
}