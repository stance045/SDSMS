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
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SchoolMSDbContext).Assembly);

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
