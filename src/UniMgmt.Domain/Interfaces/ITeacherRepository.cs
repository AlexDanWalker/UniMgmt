using UniMgmt.Domain.Models;

namespace UniMgmt.Domain.Interfaces;

public interface ITeacherRepository : IBaseRepository<Teacher>
{
    Task<IEnumerable<Course>> GetCoursesByTeacherAsync(int teacherId);
}