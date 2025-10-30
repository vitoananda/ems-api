namespace Application.CommandHandlers;

using Application.Commands.Employees;
using Domain.Entities;
using Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, CommandResultDto>
{
    private readonly AppDbContext _context;

    public CreateEmployeeCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResultDto> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var result = new CommandResultDto();

        try
        {
            var existing = await _context.Employees.FindAsync(request.Code);
            if (existing != null)
            {
                result.Success = false;
                result.Message = $"Employee with code {request.Code} already exists";
                return result;
            }

            var branch = await _context.Branches.FindAsync(request.BranchCode);
            if (branch == null)
            {
                result.Success = false;
                result.Message = $"Branch with code {request.BranchCode} not found";
                return result;
            }

            var position = await _context.Positions.FindAsync(request.PositionCode);
            if (position == null)
            {
                result.Success = false;
                result.Message = $"Position with code {request.PositionCode} not found";
                return result;
            }

            string employeeCode = await GenerateEmployeeCode();

            var employee = new Employee
            {
                Code = employeeCode,
                Name = request.Name,
                BranchCode = request.BranchCode,
                PositionCode = request.PositionCode,
                ContractStartDate = request.ContractStartDate,
                ContractEndDate = request.ContractEndDate
            };

            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync(cancellationToken);

            result.Success = true;
            result.Message = "Employee created successfully";
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = $"Failed to create employee: {ex.Message}";
        }

        return result;
    }

    private async Task<string> GenerateEmployeeCode()
    {
        var lastEmployee = await _context.Employees
            .Where(e => e.Code.StartsWith("EMP"))
            .OrderByDescending(e => e.Code)
            .FirstOrDefaultAsync();

        if (lastEmployee == null)
        {
            return "EMP001";
        }

        var numericPart = lastEmployee.Code.Substring(3);
        if (int.TryParse(numericPart, out int number))
        {
            number++;
            return $"EMP{number.ToString().PadLeft(3, '0')}";
        }

        return "EMP001";
    }
}
