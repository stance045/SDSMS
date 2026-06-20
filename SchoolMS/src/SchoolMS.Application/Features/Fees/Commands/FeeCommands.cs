using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolMS.Application.Common.Exceptions;
using SchoolMS.Application.Common.Interfaces;
using SchoolMS.Application.Features.Fees.DTOs;
using SchoolMS.Domain.Entities.Fees;
using SchoolMS.Domain.Enums;

namespace SchoolMS.Application.Features.Fees.Commands;

public record CreateFeeStructureCommand(CreateFeeStructureRequest Request) : IRequest<FeeStructureDto>;
public record UpdateFeeStructureCommand(int Id, UpdateFeeStructureRequest Request) : IRequest<FeeStructureDto>;
public record DeleteFeeStructureCommand(int Id) : IRequest;
public record CollectFeeCommand(CollectFeeRequest Request) : IRequest<FeePaymentDto>;

public class CreateFeeStructureHandler : IRequestHandler<CreateFeeStructureCommand, FeeStructureDto>
{
    private readonly IApplicationDbContext _db;
    public CreateFeeStructureHandler(IApplicationDbContext db) => _db = db;

    public async Task<FeeStructureDto> Handle(CreateFeeStructureCommand cmd, CancellationToken ct)
    {
        var r = cmd.Request;
        var cls = await _db.Classes.Include(c => c.AcademicYear).FirstOrDefaultAsync(c => c.Id == r.ClassId, ct)
            ?? throw new NotFoundException("Class", r.ClassId);
        var entity = new FeeStructure
        {
            Name = r.Name, ClassId = r.ClassId, AcademicYearId = r.AcademicYearId,
            Amount = r.Amount, FeeType = r.FeeType, Description = r.Description, DueDate = r.DueDate
        };
        _db.FeeStructures.Add(entity);
        await _db.SaveChangesAsync(ct);
        return new FeeStructureDto(entity.Id, entity.Name, entity.ClassId, cls.Name, entity.AcademicYearId, cls.AcademicYear.Name, entity.Amount, entity.FeeType, entity.DueDate);
    }
}

public class UpdateFeeStructureHandler : IRequestHandler<UpdateFeeStructureCommand, FeeStructureDto>
{
    private readonly IApplicationDbContext _db;
    public UpdateFeeStructureHandler(IApplicationDbContext db) => _db = db;

    public async Task<FeeStructureDto> Handle(UpdateFeeStructureCommand cmd, CancellationToken ct)
    {
        var r = cmd.Request;
        var entity = await _db.FeeStructures.FindAsync([cmd.Id], ct)
            ?? throw new NotFoundException(nameof(FeeStructure), cmd.Id);
        var cls = await _db.Classes.Include(c => c.AcademicYear).FirstOrDefaultAsync(c => c.Id == r.ClassId, ct)
            ?? throw new NotFoundException("Class", r.ClassId);
        entity.Name = r.Name; entity.ClassId = r.ClassId; entity.AcademicYearId = r.AcademicYearId;
        entity.Amount = r.Amount; entity.FeeType = r.FeeType; entity.DueDate = r.DueDate;
        await _db.SaveChangesAsync(ct);
        return new FeeStructureDto(entity.Id, entity.Name, entity.ClassId, cls.Name, entity.AcademicYearId, cls.AcademicYear.Name, entity.Amount, entity.FeeType, entity.DueDate);
    }
}

public class DeleteFeeStructureHandler : IRequestHandler<DeleteFeeStructureCommand>
{
    private readonly IApplicationDbContext _db;
    public DeleteFeeStructureHandler(IApplicationDbContext db) => _db = db;

    public async Task Handle(DeleteFeeStructureCommand r, CancellationToken ct)
    {
        var entity = await _db.FeeStructures.FindAsync([r.Id], ct)
            ?? throw new NotFoundException(nameof(FeeStructure), r.Id);
        entity.IsDeleted = true; entity.DeletedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
    }
}

public class CollectFeeHandler : IRequestHandler<CollectFeeCommand, FeePaymentDto>
{
    private readonly IApplicationDbContext _db;
    public CollectFeeHandler(IApplicationDbContext db) => _db = db;

    public async Task<FeePaymentDto> Handle(CollectFeeCommand cmd, CancellationToken ct)
    {
        var r = cmd.Request;
        var student = await _db.Students.Include(s => s.Class).FirstOrDefaultAsync(s => s.Id == r.StudentId, ct)
            ?? throw new NotFoundException("Student", r.StudentId);
        var fs = await _db.FeeStructures.FindAsync([r.FeeStructureId], ct)
            ?? throw new NotFoundException(nameof(FeeStructure), r.FeeStructureId);

        var count = await _db.FeePayments.CountAsync(ct);
        var receiptNo = $"RCP-{DateTime.UtcNow:yyyyMMdd}-{count + 1:D4}";

        var payment = new FeePayment
        {
            ReceiptNo = receiptNo, StudentId = r.StudentId, FeeStructureId = r.FeeStructureId,
            AmountPaid = r.AmountPaid, Discount = r.Discount, FineAmount = r.FineAmount,
            PaymentDate = DateTime.UtcNow, PaymentMode = r.PaymentMode,
            Status = r.AmountPaid >= fs.Amount ? PaymentStatus.Paid : PaymentStatus.Partial,
            Remarks = r.Remarks
        };
        _db.FeePayments.Add(payment);
        await _db.SaveChangesAsync(ct);
        return new FeePaymentDto(payment.Id, payment.ReceiptNo, payment.StudentId, student.FullName,
            payment.FeeStructureId, fs.Name, payment.AmountPaid, payment.Discount, payment.FineAmount,
            payment.PaymentDate, payment.PaymentMode.ToString(), payment.Status.ToString(), payment.TransactionId);
    }
}
