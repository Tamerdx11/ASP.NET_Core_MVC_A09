namespace Business_Logic_Layer.DTOs;

public class DepartmentUpdateRequest
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string Code { get; set; } = default!;
    public DateTime CreatedOn { get; set; }
}
