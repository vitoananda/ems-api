namespace Application.CommandHandlers;

using Application.Commands.Employees;
using Application.DTOs;
using Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

public class GetEmployeeByCodeQueryHandler : IRequestHandler<GetEmployeeByCodeQuery, EmployeeDto>
{
    private readonly AppDbContext _context;

    public GetEmployeeByCodeQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<EmployeeDto> Handle(GetEmployeeByCodeQuery request, CancellationToken cancellationToken)
    {
        var employee = await _context.Employees
            .Include(e => e.Branch)
            .Include(e => e.Position)
            .FirstOrDefaultAsync(e => e.Code == request.Code, cancellationToken);

        if (employee == null)
            return null;

        return new EmployeeDto
        {
            Code = employee.Code,
            Name = employee.Name,
            BranchCode = employee.BranchCode,
            BranchName = employee.Branch.Name,
            PositionCode = employee.PositionCode,
            PositionName = employee.Position.Name,
            ContractStartDate = employee.ContractStartDate,
            ContractEndDate = employee.ContractEndDate
        };
    }
}