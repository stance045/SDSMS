using SchoolMS.Domain.Enums;

namespace SchoolMS.Application.Features.Examination.DTOs;

public record ExamDto(int Id, string Name, string Type, int ClassId, string ClassName, int AcademicYearId, DateTime StartDate, DateTime EndDate, bool IsResultPublished);
public record CreateExamRequest(string Name, ExamType Type, int AcademicYearId, int ClassId, DateTime StartDate, DateTime EndDate);
public record UpdateExamRequest(string Name, ExamType Type, int ClassId, DateTime StartDate, DateTime EndDate);

public record ExamSubjectDto(int Id, int ExamId, int SubjectId, string SubjectName, decimal MaxMarks, decimal PassMarks, DateTime ExamDate);
public record AddExamSubjectRequest(int ExamId, int SubjectId, decimal MaxMarks, decimal PassMarks, DateTime ExamDate);

public record StudentMarkDto(int Id, int StudentId, string StudentName, string AdmissionNo, decimal MarksObtained, bool IsAbsent, string? Grade);
public record EnterMarksRequest(int ExamSubjectId, List<StudentMarkEntry> Entries);
public record StudentMarkEntry(int StudentId, decimal MarksObtained, bool IsAbsent);

public record ResultDto(string StudentName, string AdmissionNo, List<SubjectResult> Subjects, decimal TotalMarks, decimal MaxMarks, double Percentage, string OverallGrade);
public record SubjectResult(string SubjectName, decimal MarksObtained, decimal MaxMarks, decimal PassMarks, bool IsPassed, bool IsAbsent, string? Grade);
