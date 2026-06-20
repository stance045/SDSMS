using Microsoft.EntityFrameworkCore;
using SchoolMS.Domain.Entities.Academic;
using SchoolMS.Domain.Entities.Attendance;
using SchoolMS.Domain.Entities.Auth;
using SchoolMS.Domain.Entities.Examination;
using SchoolMS.Domain.Entities.Fees;
using SchoolMS.Domain.Entities.Student;
using SchoolMS.Domain.Entities.Teacher;

namespace SchoolMS.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Role> Roles { get; }
    DbSet<Permission> Permissions { get; }
    DbSet<UserRole> UserRoles { get; }
    DbSet<RolePermission> RolePermissions { get; }
    DbSet<RefreshToken> RefreshTokens { get; }

    DbSet<AcademicYear> AcademicYears { get; }
    DbSet<Class> Classes { get; }
    DbSet<Section> Sections { get; }
    DbSet<Subject> Subjects { get; }
    DbSet<ClassSubject> ClassSubjects { get; }

    DbSet<StudentEntity> Students { get; }
    DbSet<StudentDocument> StudentDocuments { get; }

    DbSet<TeacherEntity> Teachers { get; }
    DbSet<TeacherSubject> TeacherSubjects { get; }

    DbSet<StudentAttendance> StudentAttendances { get; }
    DbSet<TeacherAttendance> TeacherAttendances { get; }

    DbSet<FeeStructure> FeeStructures { get; }
    DbSet<FeePayment> FeePayments { get; }

    DbSet<Exam> Exams { get; }
    DbSet<ExamSubject> ExamSubjects { get; }
    DbSet<StudentMark> StudentMarks { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
