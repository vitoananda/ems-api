namespace Application.DTOs;

public class EmployeeDto
{
    public string Code { get; set; }
    public string Name { get; set; }
    public string BranchCode { get; set; }
    public string BranchName { get; set; }
    public string PositionCode { get; set; }
    public string PositionName { get; set; }
    public DateTime ContractStartDate { get; set; }
    public DateTime ContractEndDate { get; set; }
}

public class PagedResultDto<T>
{
    public List<T> Items { get; set; }
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPrevious => PageNumber > 1;
    public bool HasNext => PageNumber < TotalPages;
}