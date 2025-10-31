using UniMgmt.Domain.Models;

namespace UniMgmt.Domain.Interfaces;

public interface IStudentRepository : IBaseRepository<Student>
{
    Task<IEnumerable<Course>> GetEnrolledCoursesAsync(int studentId);
    Task<bool> IsEnrolledInSectionAsync(int studentId, int sectionId);
}