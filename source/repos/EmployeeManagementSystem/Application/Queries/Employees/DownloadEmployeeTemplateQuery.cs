using MediatR;

namespace Application.Queries.Employees;

public class DownloadEmployeeTemplateQuery : IRequest<TemplateFileDto>
{
}

public class TemplateFileDto
{
    public byte[] Content { get; set; }
    public string FileName { get; set; }
    public string ContentType { get; set; }
}
