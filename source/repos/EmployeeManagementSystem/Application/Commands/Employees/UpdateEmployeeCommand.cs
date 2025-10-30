using MediatR;
using System.Text.Json.Serialization;

namespace Application.Commands.Employees;

public class UpdateEmployeeCommand : IRequest<CommandResultDto>
{
    [JsonIgnore]
    public string? Code { get; set; }
    public string Name { get; set; }
    public string BranchCode { get; set; }
    public string PositionCode { get; set; }
    public DateTime ContractStartDate { get; set; }
    public DateTime ContractEndDate { get; set; }
}
