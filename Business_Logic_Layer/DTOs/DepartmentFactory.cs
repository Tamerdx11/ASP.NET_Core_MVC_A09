using Data_Access_Layer.Entites;

namespace Business_Logic_Layer.DTOs;

public static class DepartmentFactory
{
    public static Department ToDepartment(this DepartmentRequest request)
    {
        return new() 
        {
            Code = request.Code,
            Name = request.Name,
            Description = request.Description,
        };
    }
    public static Department ToDepartment(this DepartmentUpdateRequest request)
    {
        return new()
        {
            Id = request.Id,
            Code = request.Code,
            Name = request.Name,
            Description = request.Description,
        };
    }
    public static DepartmentDetailsResponse ToDetailsResponse(this Department department)
    {
        return new() 
        {
            Id = department.Id,
            Code = department.Code,
            CreatedAt = department.CreatedOn,
            CreatedBy = department.CreatedBy,
            CreatedOn = department.CreatedOn,
            Description = department.Description,
            IsDeleted = department.IsDeleted,
            LastModifiedBy = department.ModifiedBy,
            LastModifiedOn = department.ModifiedOn,
            Name = department.Name
        };
    }
    public static DepartmentResponse ToResponse(this Department department)
    {
        return new()
        {
            Id = department.Id,
            Code = department.Code,
            CreatedOn = department.CreatedOn,
            Description = department.Description,
            Name = department.Name,
        };
    }

    public static DepartmentUpdateRequest ToUpdateRequest(this DepartmentDetailsResponse response)
    {
        return new() 
        {
            Id = response.Id,
            Code = response.Code,
            Name = response.Name,
            CreatedOn = response.CreatedOn,
            Description = response.Description,
            
        };
    }

    public static DepartmentRequest ToRequest(this DepartmentUpdateRequest request)
    {
        return new()
        {
            Code = request.Code,
            CreatedAt = request.CreatedOn,
            Description = request.Description,
            Name = request.Name
        };
    }
}
