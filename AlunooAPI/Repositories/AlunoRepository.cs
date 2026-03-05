using AlunooAPI.Data;
using AlunooAPI.Entities;
using AlunooAPI.Interfaces.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace AlunooAPI.Repositories
{
    public class AlunoRepository : IAlunoRepository
    {
        private readonly DataContext _context;

        public AlunoRepository(DataContext context)
        {
            _context = context;
        }

        public void Add(Aluno aluno)
        {
            _context.Alunos.Add(aluno);
            _context.SaveChanges();
        }

        public List<Aluno> GetAll()
        {
            return _context.Alunos
                .Include(a => a.Curso)
                .Where(a => a.RemovedAt == null)
                .ToList();
        }

        public Aluno GetByEmail(string email)
        {
            return _context.Alunos
                .Include(a => a.Curso)
                .FirstOrDefault(a => a.Email == email && a.RemovedAt == null);
        }

        public Aluno GetById(Guid id)
        {
            return _context.Alunos
                .Include(a => a.Curso)
                .FirstOrDefault(a => a.Id == id && a.RemovedAt == null);
        }
    }
}