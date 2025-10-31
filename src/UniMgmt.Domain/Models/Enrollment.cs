namespace UniMgmt.Domain.Models;

public class Enrollment : BaseEntity
{
    // Student
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    // Section
    public int SectionId { get; set; }
    public Section Section { get; set; } = null!;

    // Grade (1-1)
    public Grade? Grade { get; set; }
}