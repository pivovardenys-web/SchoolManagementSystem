namespace SchoolManagementSystem.Models
{
    public class SchoolClass
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int TeacherId { get; set; }
    }
}