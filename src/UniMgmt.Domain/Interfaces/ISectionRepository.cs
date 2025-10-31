using UniMgmt.Domain.Models;

namespace UniMgmt.Domain.Interfaces;

public interface ISectionRepository : IBaseRepository<Section>
{
    Task<IEnumerable<Section>> GetSectionsByCourseAsync(int courseId);
    Task<bool> HasScheduleConflictAsync(int studentId, TimeSpan start, TimeSpan end, string day);
    Task<int> GetCurrentEnrollmentCountAsync(int sectionId);
}