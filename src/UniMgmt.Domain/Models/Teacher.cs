namespace UniMgmt.Domain.Models;

public class Teacher : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;

    // Relations
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}