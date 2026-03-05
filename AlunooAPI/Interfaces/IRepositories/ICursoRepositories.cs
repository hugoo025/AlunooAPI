using AlunooAPI.Entities;

namespace AlunooAPI.Interfaces.IRepositories
{
    public interface ICursoRepository
    {
        void Add(Curso curso);
        List<Curso> GetAll();
        Curso GetById(Guid id);
    }
}
