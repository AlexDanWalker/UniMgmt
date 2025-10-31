namespace UniMgmt.Domain.Models;

public class Course : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Credits { get; set; }

    // Teacher (1-N)
    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; } = null!;

    // Sections (1-N)
    public ICollection<Section> Sections { get; set; } = new List<Section>();
}