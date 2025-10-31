namespace UniMgmt.Domain.Models;

public class Section : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string Day { get; set; } = string.Empty;
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string Classroom { get; set; } = string.Empty;
    public int MaxCapacity { get; set; }

    // Course (1-N)
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    // Enrollments (N-N via Enrollment)
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}