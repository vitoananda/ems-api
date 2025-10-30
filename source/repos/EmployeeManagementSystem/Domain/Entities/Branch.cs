namespace Domain.Entities;
public class Branch
{
    public string Code { get; set; }
    public string Name { get; set; }
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
