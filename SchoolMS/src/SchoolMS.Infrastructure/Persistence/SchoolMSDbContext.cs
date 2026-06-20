using Microsoft.EntityFrameworkCore;
using SchoolMS.Application.Common.Interfaces;
using SchoolMS.Domain.Common;
using SchoolMS.Domain.Entities.Academic;
using SchoolMS.Domain.Entities.Attendance;
using SchoolMS.Domain.Entities.Auth;
using SchoolMS.Domain.Entities.Examination;
using SchoolMS.Domain.Entities.Fees;
using SchoolMS.Domain.Entities.Student;
using SchoolMS.Domain.Entities.Teacher;

namespace SchoolMS.Infrastructure.Persistence;

public class SchoolMSDbContext : DbContext, IApplicationDbContext
{
    private readonly ICurrentUserService _currentUser;

    public SchoolMSDbContext(DbContextOptions<SchoolMSDbContext> options, ICurrentUserService currentUser)
        : base(options) => _currentUser = currentUser;

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<AcademicYear> AcademicYears => Set<AcademicYear>();
    public DbSet<Class> Classes => Set<Class>();
    public DbSet<Section> Sections => Set<Section>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<ClassSubject> ClassSubjects => Set<ClassSubject>();

    public DbSet<StudentEntity> Students => Set<StudentEntity>();
    public DbSet<StudentDocument> StudentDocuments => Set<StudentDocument>();

    public DbSet<TeacherEntity> Teachers => Set<TeacherEntity>();
    public DbSet<TeacherSubject> TeacherSubjects => Set<TeacherSubject>();

    public DbSet<StudentAttendance> StudentAttendances => Set<StudentAttendance>();
    public DbSet<TeacherAttendance> TeacherAttendances => Set<TeacherAttendance>();

    public DbSet<FeeStructure> FeeStructures => Set<FeeStructure>();
    public DbSet<FeePayment> FeePayments => Set<FeePayment>();

    public DbSet<Exam> Exams => Set<Exam>();
    public DbSet<ExamSubject> ExamSubjects => Set<ExamSubject>();
    public DbSet<StudentMark> StudentMarks => Set<StudentMark>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Composite keys
        modelBuilder.Entity<UserRole>().HasKey(ur => new { ur.UserId, ur.RoleId });
        modelBuilder.Entity<RolePermission>().HasKey(rp => new { rp.RoleId, rp.PermissionId });
        modelBuilder.Entity<ClassSubject>().HasKey(cs => new { cs.ClassId, cs.SubjectId });
        modelBuilder.Entity<TeacherSubject>().HasKey(ts => new { ts.TeacherId, ts.SubjectId, ts.ClassId });

        // Global soft-delete filters
        modelBuilder.Entity<User>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<AcademicYear>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Class>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Section>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Subject>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<StudentEntity>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<TeacherEntity>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<FeeStructure>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Exam>().HasQueryFilter(e => !e.IsDeleted);

        // Decimal precision
        modelBuilder.Entity<FeeStructure>().Property(f => f.Amount).HasPrecision(18, 2);
        modelBuilder.Entity<FeePayment>().Property(f => f.AmountPaid).HasPrecision(18, 2);
        modelBuilder.Entity<FeePayment>().Property(f => f.Discount).HasPrecision(18, 2);
        modelBuilder.Entity<FeePayment>().Property(f => f.FineAmount).HasPrecision(18, 2);
        modelBuilder.Entity<ExamSubject>().Property(e => e.MaxMarks).HasPrecision(10, 2);
        modelBuilder.Entity<ExamSubject>().Property(e => e.PassMarks).HasPrecision(10, 2);
        modelBuilder.Entity<StudentMark>().Property(m => m.MarksObtained).HasPrecision(10, 2);

        // SQL Server does not allow multiple cascade paths to the same table.
        // Configure all FK relationships explicitly with navigation properties to avoid
        // EF Core creating duplicate shadow FK columns.

        // AcademicYear → Class (cascade: deleting a year deletes its classes)
        modelBuilder.Entity<Class>()
            .HasOne(c => c.AcademicYear).WithMany(ay => ay.Classes)
            .HasForeignKey(c => c.AcademicYearId)
            .OnDelete(DeleteBehavior.Cascade);

        // Class → Section (cascade)
        modelBuilder.Entity<Section>()
            .HasOne(sec => sec.Class).WithMany(c => c.Sections)
            .HasForeignKey(sec => sec.ClassId)
            .OnDelete(DeleteBehavior.Cascade);

        // Class → ClassSubject (restrict to avoid cycles through Subject)
        modelBuilder.Entity<ClassSubject>()
            .HasOne(cs => cs.Class).WithMany(c => c.ClassSubjects)
            .HasForeignKey(cs => cs.ClassId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ClassSubject>()
            .HasOne(cs => cs.Subject).WithMany(s => s.ClassSubjects)
            .HasForeignKey(cs => cs.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        // Student (restrict: has 3 FKs → AcademicYear, Class, Section — would create multiple cascade paths)
        modelBuilder.Entity<StudentEntity>()
            .HasOne(s => s.AcademicYear).WithMany()
            .HasForeignKey(s => s.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<StudentEntity>()
            .HasOne(s => s.Class).WithMany()
            .HasForeignKey(s => s.ClassId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<StudentEntity>()
            .HasOne(s => s.Section).WithMany(sec => sec.Students)
            .HasForeignKey(s => s.SectionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<StudentDocument>()
            .HasOne(sd => sd.Student).WithMany(s => s.Documents)
            .HasForeignKey(sd => sd.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        // Teacher
        modelBuilder.Entity<TeacherSubject>()
            .HasOne(ts => ts.Teacher).WithMany(t => t.TeacherSubjects)
            .HasForeignKey(ts => ts.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<TeacherSubject>()
            .HasOne(ts => ts.Subject).WithMany()
            .HasForeignKey(ts => ts.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<TeacherSubject>()
            .HasOne(ts => ts.Class).WithMany()
            .HasForeignKey(ts => ts.ClassId)
            .OnDelete(DeleteBehavior.Restrict);

        // Attendance (restrict: multiple FK paths)
        modelBuilder.Entity<StudentAttendance>()
            .HasOne(a => a.Student).WithMany()
            .HasForeignKey(a => a.StudentId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<StudentAttendance>()
            .HasOne(a => a.Class).WithMany()
            .HasForeignKey(a => a.ClassId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<StudentAttendance>()
            .HasOne(a => a.Section).WithMany()
            .HasForeignKey(a => a.SectionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TeacherAttendance>()
            .HasOne(a => a.Teacher).WithMany()
            .HasForeignKey(a => a.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        // Fees (restrict: FeeStructure has both AcademicYear + Class FKs → multiple cascade paths)
        modelBuilder.Entity<FeeStructure>()
            .HasOne(f => f.AcademicYear).WithMany()
            .HasForeignKey(f => f.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<FeeStructure>()
            .HasOne(f => f.Class).WithMany()
            .HasForeignKey(f => f.ClassId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<FeePayment>()
            .HasOne(fp => fp.FeeStructure).WithMany(fs => fs.FeePayments)
            .HasForeignKey(fp => fp.FeeStructureId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<FeePayment>()
            .HasOne(fp => fp.Student).WithMany()
            .HasForeignKey(fp => fp.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Examination (restrict: Exam has both AcademicYear + Class FKs → multiple cascade paths)
        modelBuilder.Entity<Exam>()
            .HasOne(e => e.AcademicYear).WithMany()
            .HasForeignKey(e => e.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Exam>()
            .HasOne(e => e.Class).WithMany()
            .HasForeignKey(e => e.ClassId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ExamSubject>()
            .HasOne(es => es.Exam).WithMany(e => e.ExamSubjects)
            .HasForeignKey(es => es.ExamId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ExamSubject>()
            .HasOne(es => es.Subject).WithMany()
            .HasForeignKey(es => es.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<StudentMark>()
            .HasOne(sm => sm.ExamSubject).WithMany(es => es.StudentMarks)
            .HasForeignKey(sm => sm.ExamSubjectId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<StudentMark>()
            .HasOne(sm => sm.Student).WithMany()
            .HasForeignKey(sm => sm.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Auth
        modelBuilder.Entity<UserRole>()
            .HasOne(ur => ur.User).WithMany(u => u.UserRoles)
            .HasForeignKey(ur => ur.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<UserRole>()
            .HasOne(ur => ur.Role).WithMany(r => r.UserRoles)
            .HasForeignKey(ur => ur.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RolePermission>()
            .HasOne(rp => rp.Role).WithMany(r => r.RolePermissions)
            .HasForeignKey(rp => rp.RoleId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<RolePermission>()
            .HasOne(rp => rp.Permission).WithMany(p => p.RolePermissions)
            .HasForeignKey(rp => rp.PermissionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RefreshToken>()
            .HasOne(rt => rt.User).WithMany(u => u.RefreshTokens)
            .HasForeignKey(rt => rt.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        var user = _currentUser.Email ?? "system";
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = now;
                    entry.Entity.CreatedBy = user;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = now;
                    entry.Entity.UpdatedBy = user;
                    break;
            }
        }
        return await base.SaveChangesAsync(ct);
    }
}
