using SchoolMS.Domain.Common;
using SchoolMS.Domain.Entities.Student;
using SchoolMS.Domain.Enums;

namespace SchoolMS.Domain.Entities.Fees;

public class FeePayment : AuditableEntity
{
    public string ReceiptNo { get; set; } = string.Empty;
    public int StudentId { get; set; }
    public StudentEntity Student { get; set; } = null!;
    public int FeeStructureId { get; set; }
    public FeeStructure FeeStructure { get; set; } = null!;
    public decimal AmountPaid { get; set; }
    public decimal Discount { get; set; }
    public decimal FineAmount { get; set; }
    public DateTime PaymentDate { get; set; }
    public PaymentMode PaymentMode { get; set; }
    public PaymentStatus Status { get; set; }
    public string? TransactionId { get; set; }
    public string? Remarks { get; set; }
}
