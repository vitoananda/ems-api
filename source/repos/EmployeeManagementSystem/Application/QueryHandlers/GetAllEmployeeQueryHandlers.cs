namespace Application.Handlers;

using Application.DTOs;
using Application.Queries.Employees;
using Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

public class GetAllEmployeesQueryHandler : IRequestHandler<GetAllEmployeesQuery, PagedResultDto<EmployeeDto>>
{
    private readonly AppDbContext _context;

    public GetAllEmployeesQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResultDto<EmployeeDto>> Handle(GetAllEmployeesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Employees
            .Include(e => e.Branch)
            .Include(e => e.Position)
            .AsQueryable();

        if (request.ShowExpiredOnly)
        {
            query = query.Where(e => e.ContractEndDate < DateTime.Today);
        }

        if (request.StartDateFrom.HasValue)
        {
            query = query.Where(e => e.ContractStartDate >= request.StartDateFrom.Value);
        }
        if (request.StartDateTo.HasValue)
        {
            query = query.Where(e => e.ContractStartDate <= request.StartDateTo.Value);
        }

        if (request.EndDateFrom.HasValue)
        {
            query = query.Where(e => e.ContractEndDate >= request.EndDateFrom.Value);
        }
        if (request.EndDateTo.HasValue)
        {
            query = query.Where(e => e.ContractEndDate <= request.EndDateTo.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.Trim().ToLower();
            query = query.Where(e =>
                e.Code.ToLower().Contains(searchTerm) ||
                e.Name.ToLower().Contains(searchTerm) ||
                e.BranchCode.ToLower().Contains(searchTerm) ||
                e.Branch.Name.ToLower().Contains(searchTerm) ||
                e.PositionCode.ToLower().Contains(searchTerm) ||
                e.Position.Name.ToLower().Contains(searchTerm)
            );
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(e => e.Code)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(e => new EmployeeDto
            {
                Code = e.Code,
                Name = e.Name,
                BranchCode = e.BranchCode,
                BranchName = e.Branch.Name,
                PositionCode = e.PositionCode,
                PositionName = e.Position.Name,
                ContractStartDate = e.ContractStartDate,
                ContractEndDate = e.ContractEndDate
            }).ToListAsync(cancellationToken);

        return new PagedResultDto<EmployeeDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}