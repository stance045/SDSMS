using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolMS.Application.Common.Interfaces;
using SchoolMS.Application.Common.Models;
using SchoolMS.Application.Features.Fees.DTOs;

namespace SchoolMS.Application.Features.Fees.Queries;

public record GetFeeStructuresQuery(int PageNumber, int PageSize, int? ClassId, int? AcademicYearId) : IRequest<PagedResult<FeeStructureDto>>;
public record GetFeePaymentsQuery(int PageNumber, int PageSize, int? StudentId) : IRequest<PagedResult<FeePaymentDto>>;
public record GetOutstandingFeesQuery(int AcademicYearId, int? ClassId) : IRequest<List<OutstandingFeeDto>>;

public class GetFeeStructuresHandler : IRequestHandler<GetFeeStructuresQuery, PagedResult<FeeStructureDto>>
{
    private readonly IApplicationDbContext _db;
    public GetFeeStructuresHandler(IApplicationDbContext db) => _db = db;

    public async Task<PagedResult<FeeStructureDto>> Handle(GetFeeStructuresQuery r, CancellationToken ct)
    {
        var query = _db.FeeStructures.Include(f => f.Class).ThenInclude(c => c.AcademicYear).Where(f => !f.IsDeleted);
        if (r.ClassId.HasValue) query = query.Where(f => f.ClassId == r.ClassId);
        if (r.AcademicYearId.HasValue) query = query.Where(f => f.AcademicYearId == r.AcademicYearId);
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(f => f.Name).Skip((r.PageNumber - 1) * r.PageSize).Take(r.PageSize)
            .Select(f => new FeeStructureDto(f.Id, f.Name, f.ClassId, f.Class.Name, f.AcademicYearId, f.Class.AcademicYear.Name, f.Amount, f.FeeType, f.DueDate))
            .ToListAsync(ct);
        return new PagedResult<FeeStructureDto> { Items = items, TotalCount = total, PageNumber = r.PageNumber, PageSize = r.PageSize };
    }
}

public class GetFeePaymentsHandler : IRequestHandler<GetFeePaymentsQuery, PagedResult<FeePaymentDto>>
{
    private readonly IApplicationDbContext _db;
    public GetFeePaymentsHandler(IApplicationDbContext db) => _db = db;

    public async Task<PagedResult<FeePaymentDto>> Handle(GetFeePaymentsQuery r, CancellationToken ct)
    {
        var query = _db.FeePayments.Include(p => p.Student).Include(p => p.FeeStructure).AsQueryable();
        if (r.StudentId.HasValue) query = query.Where(p => p.StudentId == r.StudentId);
        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(p => p.PaymentDate).Skip((r.PageNumber - 1) * r.PageSize).Take(r.PageSize)
            .Select(p => new FeePaymentDto(p.Id, p.ReceiptNo, p.StudentId, p.Student.FullName,
                p.FeeStructureId, p.FeeStructure.Name, p.AmountPaid, p.Discount, p.FineAmount,
                p.PaymentDate, p.PaymentMode.ToString(), p.Status.ToString(), p.TransactionId))
            .ToListAsync(ct);
        return new PagedResult<FeePaymentDto> { Items = items, TotalCount = total, PageNumber = r.PageNumber, PageSize = r.PageSize };
    }
}

public class GetOutstandingFeesHandler : IRequestHandler<GetOutstandingFeesQuery, List<OutstandingFeeDto>>
{
    private readonly IApplicationDbContext _db;
    public GetOutstandingFeesHandler(IApplicationDbContext db) => _db = db;

    public async Task<List<OutstandingFeeDto>> Handle(GetOutstandingFeesQuery r, CancellationToken ct)
    {
        var structures = await _db.FeeStructures.Where(f => f.AcademicYearId == r.AcademicYearId && !f.IsDeleted
            && (!r.ClassId.HasValue || f.ClassId == r.ClassId)).ToListAsync(ct);
        var students = await _db.Students.Include(s => s.Class)
            .Where(s => s.AcademicYearId == r.AcademicYearId && !s.IsDeleted
                && (!r.ClassId.HasValue || s.ClassId == r.ClassId)).ToListAsync(ct);
        var payments = await _db.FeePayments.Where(p => structures.Select(f => f.Id).Contains(p.FeeStructureId)).ToListAsync(ct);

        return students.Select(s =>
        {
            var studentStructures = structures.Where(f => f.ClassId == s.ClassId);
            var totalFee = studentStructures.Sum(f => f.Amount);
            var paid = payments.Where(p => p.StudentId == s.Id).Sum(p => p.AmountPaid);
            return new OutstandingFeeDto(s.Id, s.FullName, s.AdmissionNo, s.Class.Name, totalFee, paid, totalFee - paid);
        }).Where(d => d.OutstandingAmount > 0).OrderByDescending(d => d.OutstandingAmount).ToList();
    }
}
