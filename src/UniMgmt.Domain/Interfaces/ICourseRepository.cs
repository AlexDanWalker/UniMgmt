using UniMgmt.Domain.Models;

namespace UniMgmt.Domain.Interfaces;

public interface ICourseRepository : IBaseRepository<Course>
{
    Task<IEnumerable<Section>> GetSectionsByCourseAsync(int courseId);
    Task<bool> HasActiveSectionsAsync(int courseId);
}