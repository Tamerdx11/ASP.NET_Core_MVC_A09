namespace Data_Access_Layer.Entites;

public class Department : BaseEntity
{
    public string Name { get; set; } = default!;
    public string Code { get; set; } = default!;
    public string? Description { get; set; }
    public ICollection<Employee> Employees { get; set; } = [];
}
