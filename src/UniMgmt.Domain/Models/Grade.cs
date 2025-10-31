using UniMgmt.Domain.Enums;

namespace UniMgmt.Domain.Models;

public class Grade : BaseEntity
{
    public decimal Score { get; set; }
    public GradeStatus Status { get; set; }

    // Enrollment (1-1)
    public int EnrollmentId { get; set; }
    public Enrollment Enrollment { get; set; } = null!;
}