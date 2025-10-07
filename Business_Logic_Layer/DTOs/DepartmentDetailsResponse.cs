namespace Business_Logic_Layer.DTOs;

public class DepartmentDetailsResponse
{
    public int Id { get; set; }
    public bool IsDeleted { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public int LastModifiedBy { get; set; }
    public DateTime LastModifiedOn { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string Code { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
}
