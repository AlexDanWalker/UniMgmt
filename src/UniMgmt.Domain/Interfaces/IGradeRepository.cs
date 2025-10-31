using UniMgmt.Domain.Models;

namespace UniMgmt.Domain.Interfaces;

public interface IGradeRepository : IBaseRepository<Grade>
{
    Task<Grade?> GetByEnrollmentIdAsync(int enrollmentId);
    Task<decimal> GetAverageByCourseAsync(int courseId);
}