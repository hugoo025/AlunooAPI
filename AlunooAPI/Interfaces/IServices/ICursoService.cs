using AlunooAPI.Entities;

namespace AlunooAPI.Interfaces.IServices
{
    public interface ICursoService
    {
        Curso Criar(string nome);
        List<Curso> Listar();
        Curso BuscarPorId(Guid id);
    }
}