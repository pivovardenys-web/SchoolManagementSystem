namespace SchoolManagementSystem.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public List<int> SubjectIds { get; set; } = new();
    }
}