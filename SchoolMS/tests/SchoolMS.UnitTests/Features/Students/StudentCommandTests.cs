using FluentAssertions;
using SchoolMS.Application.Features.Students.Commands;
using SchoolMS.Application.Features.Students.DTOs;
using SchoolMS.Domain.Enums;

namespace SchoolMS.UnitTests.Features.Students;

public class StudentCommandTests
{
    [Fact]
    public void CreateStudentRequest_HasRequiredFields()
    {
        var request = new CreateStudentRequest(
            "ADM-001", DateTime.UtcNow,
            "John", "Doe", new DateTime(2010, 5, 15), Gender.Male,
            "john@test.com", "1234567890", "123 Main St",
            "Jane Doe", "0987654321", "jane@test.com", "Mother",
            1, 1, 1
        );

        request.AdmissionNo.Should().Be("ADM-001");
        request.FirstName.Should().Be("John");
        request.LastName.Should().Be("Doe");
        request.Gender.Should().Be(Gender.Male);
    }

    [Fact]
    public void PromoteStudentRequest_HasStudentIds()
    {
        var request = new PromoteStudentRequest([1, 2, 3], 2, 1, 2);
        request.StudentIds.Should().HaveCount(3);
        request.NewClassId.Should().Be(2);
    }

    [Fact]
    public void UpdateStudentRequest_CanChangeStatus()
    {
        var request = new UpdateStudentRequest(
            "Jane", "Doe", new DateTime(2010, 6, 1), Gender.Female,
            null, null, null, null, null, null, null,
            StudentStatus.Graduated, 1, 1, 1
        );
        request.Status.Should().Be(StudentStatus.Graduated);
    }
}
