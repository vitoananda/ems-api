using Application.Commands.Employees;
using Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.CommandHandlers.Employees;

public class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand, CommandResultDto>
{
    private readonly AppDbContext _context;

    public UpdateEmployeeCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResultDto> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var result = new CommandResultDto();

        try
        {
            var employee = await _context.Employees.FindAsync(request.Code);
            if (employee == null)
            {
                result.Success = false;
                result.Message = $"Employee with code {request.Code} not found";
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

            employee.Name = request.Name;
            employee.BranchCode = request.BranchCode;
            employee.PositionCode = request.PositionCode;
            employee.ContractStartDate = request.ContractStartDate;
            employee.ContractEndDate = request.ContractEndDate;

            _context.Employees.Update(employee);
            await _context.SaveChangesAsync(cancellationToken);

            result.Success = true;
            result.Message = "Employee updated successfully";
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = $"Failed to update employee: {ex.Message}";
        }

        return result;
    }
}
