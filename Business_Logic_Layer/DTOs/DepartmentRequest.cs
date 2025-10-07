using System.ComponentModel.DataAnnotations;

namespace Business_Logic_Layer.DTOs;

public class DepartmentRequest
{
    [Required(ErrorMessage = "Name Is Required!")]
    public string Name { get; set; } = default!;
    [Required(ErrorMessage = "Code Is Required!")]
    public string Code { get; set; } = default!;
    public string? Description { get; set; }

    [Required(ErrorMessage = "Date Is Required!")]
    public DateTime CreatedAt { get; set; } 
}
