namespace AlunooAPI.DTOs
{
    public class CreateAlunoDTO
    {
        public string FirstName { get; set; }
        public string Email { get; set; }
        public Guid CursoId { get; set; }
    }
}
