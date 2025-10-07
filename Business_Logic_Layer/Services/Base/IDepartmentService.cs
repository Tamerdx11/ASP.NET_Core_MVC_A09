using Business_Logic_Layer.DTOs;

namespace Business_Logic_Layer.Services.Base;

public interface IDepartmentService
{
    Task<DepartmentDetailsResponse?> GetByIdAsync(int id); 
    Task<IEnumerable<DepartmentResponse>> GetAllAsync();
    int Update(DepartmentUpdateRequest request);
    Task<int> Delete(int id);
    int Add(DepartmentRequest request);

    public IQueryable<DepartmentSelection> GetAllNames();
}
