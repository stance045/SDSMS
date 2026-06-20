using SchoolMS.Domain.Common;
using SchoolMS.Domain.Entities.Academic;

namespace SchoolMS.Domain.Entities.Fees;

public class FeeStructure : SoftDeleteEntity
{
    public string Name { get; set; } = string.Empty;
    public int ClassId { get; set; }
    public Class Class { get; set; } = null!;
    public int AcademicYearId { get; set; }
    public AcademicYear AcademicYear { get; set; } = null!;
    public decimal Amount { get; set; }
    public string FeeType { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime DueDate { get; set; }

    public ICollection<FeePayment> FeePayments { get; set; } = new List<FeePayment>();
}
