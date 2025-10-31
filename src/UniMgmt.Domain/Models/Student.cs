namespace UniMgmt.Domain.Models;

public class Student : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    // Relations
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}