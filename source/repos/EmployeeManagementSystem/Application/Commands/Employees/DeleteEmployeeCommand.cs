using MediatR;

namespace Application.Commands.Employees;

public class DeleteEmployeeCommand : IRequest<CommandResultDto>
{
    public string Code { get; set; }
}