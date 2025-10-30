namespace Domain.Entities;
public class Employee
{
    public string Code { get; set; }
    public string Name { get; set; }
    public string BranchCode { get; set; }
    public Branch Branch { get; set; }
    public string PositionCode { get; set; }
    public Position Position { get; set; }
    public DateTime ContractStartDate { get; set; }
    public DateTime ContractEndDate { get; set; }
}