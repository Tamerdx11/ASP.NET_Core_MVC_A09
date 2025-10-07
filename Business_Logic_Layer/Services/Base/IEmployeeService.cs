using Business_Logic_Layer.DTOs;

namespace Business_Logic_Layer.Services.Base;

public interface IEmployeeService
{
    Task<EmployeeDetailsResponse?> GetByIdAsync(int id);
    Task<EmployeeDetailsResponse?> GetByIdWithIncludeAsync(int id);
    Task<IEnumerable<EmployeeResponse>> GetAllAsync();
    Task<IEnumerable<EmployeeResponse>> GetAllAsync(string searchValue);
    int Update(EmployeeUpdateRequest request);
    Task<int> DeleteAsync(int id);
    Task<int> AddAsync(EmployeeRequest request);
}
