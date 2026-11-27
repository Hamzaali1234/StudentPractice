namespace Domain.Models;

public class Course
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int DurationWeeks { get; set; }
    public int Price { get; set; }
}
