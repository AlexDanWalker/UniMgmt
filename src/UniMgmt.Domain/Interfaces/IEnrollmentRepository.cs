using UniMgmt.Domain.Models;

namespace UniMgmt.Domain.Interfaces;

public interface IEnrollmentRepository : IBaseRepository<Enrollment>
{
    Task<IEnumerable<Enrollment>> GetByStudentIdAsync(int studentId);
    Task<IEnumerable<Student>> GetStudentsByCourseAsync(int courseId);
    Task<bool> ExistsAsync(int studentId, int sectionId);
}