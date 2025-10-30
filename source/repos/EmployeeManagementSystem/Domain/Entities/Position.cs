namespace Domain.Entities;
public class Position
{
    public string Code { get; set; }
    public string Name { get; set; }
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
