using Microsoft.EntityFrameworkCore;
using UniMgmt.Domain.Models;

namespace UniMgmt.Infrastructure.Data;

public class UniMgmtDbContext : DbContext
{
    public UniMgmtDbContext(DbContextOptions<UniMgmtDbContext> options)
        : base(options)
    {
    }

    // DbSets
    public DbSet<Student> Students { get; set; } = null!;
    public DbSet<Teacher> Teachers { get; set; } = null!;
    public DbSet<Course> Courses { get; set; } = null!;
    public DbSet<Section> Sections { get; set; } = null!;
    public DbSet<Enrollment> Enrollments { get; set; } = null!;
    public DbSet<Grade> Grades { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Table names
        modelBuilder.Entity<Student>().ToTable("Students");
        modelBuilder.Entity<Teacher>().ToTable("Teachers");
        modelBuilder.Entity<Course>().ToTable("Courses");
        modelBuilder.Entity<Section>().ToTable("Sections");
        modelBuilder.Entity<Enrollment>().ToTable("Enrollments");
        modelBuilder.Entity<Grade>().ToTable("Grades");

        // RELATIONSHIPS
        // Teacher 1–N Course
        modelBuilder.Entity<Course>()
            .HasOne(c => c.Teacher)
            .WithMany(t => t.Courses)
            .HasForeignKey(c => c.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        // Course 1–N Section
        modelBuilder.Entity<Section>()
            .HasOne(s => s.Course)
            .WithMany(c => c.Sections)
            .HasForeignKey(s => s.CourseId)
            .OnDelete(DeleteBehavior.Cascade);

        // Student N–N Section (via Enrollment)
        modelBuilder.Entity<Enrollment>()
            .HasOne(e => e.Student)
            .WithMany(s => s.Enrollments)
            .HasForeignKey(e => e.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Enrollment>()
            .HasOne(e => e.Section)
            .WithMany(s => s.Enrollments)
            .HasForeignKey(e => e.SectionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Enrollment 1–1 Grade
        modelBuilder.Entity<Grade>()
            .HasOne(g => g.Enrollment)
            .WithOne(e => e.Grade)
            .HasForeignKey<Grade>(g => g.EnrollmentId)
            .OnDelete(DeleteBehavior.Cascade);

        // UNIQUE CONSTRAINTS & VALIDATION RULES
        modelBuilder.Entity<Student>()
            .HasIndex(s => s.Email)
            .IsUnique();

        // Composite Unique Index to avoid duplicate enrollments
        modelBuilder.Entity<Enrollment>()
            .HasIndex(e => new { e.StudentId, e.SectionId })
            .IsUnique();

        // Constraints for Section (optional but useful)
        modelBuilder.Entity<Section>()
            .Property(s => s.MaxCapacity)
            .IsRequired()
            .HasDefaultValue(30);
    }
}
