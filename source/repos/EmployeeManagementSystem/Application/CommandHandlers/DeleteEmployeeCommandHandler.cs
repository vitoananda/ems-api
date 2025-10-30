namespace Application.CommandHandlers;

using Application.Commands.Employees;
using Infrastructure.Data;
using MediatR;

public class DeleteEmployeeCommandHandler : IRequestHandler<DeleteEmployeeCommand, CommandResultDto>
{
    private readonly AppDbContext _context;

    public DeleteEmployeeCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResultDto> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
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

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync(cancellationToken);

            result.Success = true;
            result.Message = "Employee deleted successfully";
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = $"Failed to delete employee: {ex.Message}";
        }

        return result;
    }
}
