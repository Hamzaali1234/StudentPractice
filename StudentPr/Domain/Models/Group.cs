namespace Domain.Models;

public class Group
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int MaxStudents { get; set; }
    public int CourseId { get; set; }
}
