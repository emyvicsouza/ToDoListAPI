namespace ToDoList.Models.Entities
{
    public class Usuario
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHaah { get; set; } = string.Empty;

        public ICollection<Tarefa> Tarefa { get; set; } = new List<Tarefa>();
    }
}
