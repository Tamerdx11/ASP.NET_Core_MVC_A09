using Data_Access_Layer.Enums;
using System.ComponentModel.DataAnnotations;

namespace Business_Logic_Layer.DTOs;

public class EmployeeDetailsResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int? Age { get; set; }
    public string? Address { get; set; } = null!;
    [DataType(DataType.Currency)]
    public decimal Salary { get; set; }
    [Display(Name = "Is Active")]
    public bool IsActive { get; set; }
    [EmailAddress]
    public string? Email { get; set; }
    [Display(Name = "Phone Number")]
    public string? PhoneNumber { get; set; }
    [Display(Name = "Hiring Date")]
    public DateOnly HiringDate { get; set; }
    public Gender Gender { get; set; }
    [Display(Name = "Employee Type")]
    public EmployeeType EmployeeType { get; set; }
    [Display(Name = "Created By")]
    public int CreatedBy { get; set; }
    [Display(Name = "Created On")]
    public DateTime CreatedOn { get; set; }
    [Display(Name = "Last Modified By")]
    public int LastModifiedBy { get; set; }
    [Display(Name = "Last Modified On")]
    public DateTime LastModifiedOn { get; set; }
    public string? Department { get; set; }
    public string? Image { get; set; }
    public int? DepartmentId { get; set; }  
}
