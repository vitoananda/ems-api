using Application.DTOs;
using MediatR;

namespace Application.Commands.Employees;

public class GetEmployeeByCodeQuery : IRequest<EmployeeDto>
{
    public string Code { get; set; }
}