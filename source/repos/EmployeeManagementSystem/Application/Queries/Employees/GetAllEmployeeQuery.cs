namespace Application.Queries.Employees;

using Application.DTOs;
using MediatR;

public class GetAllEmployeesQuery : IRequest<PagedResultDto<EmployeeDto>>
{
    public bool ShowExpiredOnly { get; set; }
    public string SearchTerm { get; set; }
    public DateTime? StartDateFrom { get; set; }
    public DateTime? StartDateTo { get; set; }
    public DateTime? EndDateFrom { get; set; }
    public DateTime? EndDateTo { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}