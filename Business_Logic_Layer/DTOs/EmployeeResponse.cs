using Data_Access_Layer.Enums;
using System.ComponentModel.DataAnnotations;

namespace Business_Logic_Layer.DTOs;

public class EmployeeResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int? Age { get; set; }
    [DataType(DataType.Currency)]
    public decimal Salary { get; set; }
    [Display(Name = "Is Active")]
    public bool IsActive { get; set; }
    [EmailAddress]
    public string? Email { get; set; }
    public string Gender { get; set; } = null!;
    [Display(Name = "Employee Type")]
    public string EmployeeType { get; set; } = null!;
    public string? Department { get; set; } 

}
