using MediatR;

namespace Application.Commands.Employees;

public class ImportEmployeesCommand : IRequest<ImportResultDto>
{
    public Stream FileStream { get; set; }
}

public class ImportResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public int ImportedCount { get; set; }
}
