using AlunooAPI.Data;
using AlunooAPI.Entities;
using AlunooAPI.Interfaces.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace AlunooAPI.Repositories
{
    public class CursoRepository : ICursoRepository
    {
        private readonly DataContext _context;

        public CursoRepository(DataContext context)
        {
            _context = context;
        }

        public void Add(Curso curso)
        {
            _context.Cursos.Add(curso);
            _context.SaveChanges();
        }

        public List<Curso> GetAll()
        {
            return _context.Cursos
                .Include(c => c.Alunos)
                .ToList();
        }

        public Curso GetById(Guid id)
        {
            return _context.Cursos
                .Include(c => c.Alunos)
                .FirstOrDefault(c => c.Id == id);
        }
    }
}