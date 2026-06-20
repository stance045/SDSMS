using SchoolMS.Domain.Enums;

namespace SchoolMS.Application.Features.Fees.DTOs;

public record FeeStructureDto(int Id, string Name, int ClassId, string ClassName, int AcademicYearId, string AcademicYearName, decimal Amount, string FeeType, DateTime DueDate);
public record CreateFeeStructureRequest(string Name, int ClassId, int AcademicYearId, decimal Amount, string FeeType, string? Description, DateTime DueDate);
public record UpdateFeeStructureRequest(string Name, int ClassId, int AcademicYearId, decimal Amount, string FeeType, string? Description, DateTime DueDate);

public record FeePaymentDto(int Id, string ReceiptNo, int StudentId, string StudentName,
    int FeeStructureId, string FeeStructureName, decimal AmountPaid, decimal Discount,
    decimal FineAmount, DateTime PaymentDate, string PaymentMode, string Status, string? TransactionId);

public record CollectFeeRequest(int StudentId, int FeeStructureId, decimal AmountPaid,
    decimal Discount, decimal FineAmount, PaymentMode PaymentMode, string? Remarks);

public record OutstandingFeeDto(int StudentId, string StudentName, string AdmissionNo,
    string ClassName, decimal TotalFee, decimal PaidAmount, decimal OutstandingAmount);
