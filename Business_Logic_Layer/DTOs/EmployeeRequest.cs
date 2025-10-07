using Data_Access_Layer.Enums;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Business_Logic_Layer.DTOs;

public class EmployeeRequest // Create
{
    [Required]
    [MinLength(5, ErrorMessage ="Name Can not be less than 5 char!")]
    [MaxLength(30, ErrorMessage ="Name Can not be more than 30 char!")]
    public string Name { get; set; } = null!;
    [Range(18,30, ErrorMessage ="Age Can be between 18 and 30 only!")]
    public int? Age { get; set; }
    public string? Address { get; set; } = null!;
    [DataType(DataType.Currency)]
    public decimal Salary { get; set; }
    [Display(Name = "Is Active")]
    public bool IsActive { get; set; }
    [EmailAddress]
    public string? Email { get; set; }
    [Display(Name = "Phone Number"), Phone]
    public string? PhoneNumber { get; set; }
    [Display(Name = "Hiring Date")]
    public DateOnly HiringDate { get; set; }
    public Gender Gender { get; set; }
    [Display(Name = "Employee Type")]
    public EmployeeType EmployeeType { get; set; }
    [Display(Name = "Department")]
    public int? DepartmentId { get; set; }
    public IFormFile? Image { get; set; }
}
