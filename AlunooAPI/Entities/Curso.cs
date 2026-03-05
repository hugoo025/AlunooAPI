namespace AlunooAPI.Entities
{
    public class Curso : EntityBase
    {
        public string Nome { get; set; }
        public List<Aluno> Alunos { get; set; } = new List<Aluno>();
    }
}
