using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Business_Logic_Layer.Services;

public class EmployeeService(IRepository<Employee> _repository, IMapper mapper, IDocumentService documentService) : IEmployeeService
{
    public async Task<int> AddAsync(EmployeeRequest request)
    {
        var employee = mapper.Map<Employee>(request); 
        if (request.Image is not null && request.Image.Length > 0) 
        {
            var imageName =await documentService.UploadAsync(request.Image, "Images");
            employee.Image = imageName;
        }
        return  _repository.Add(employee);
    }

    public async Task<int> DeleteAsync(int id)
    {
        var employee = await _repository.GetByIdAsync(id);
        if (employee is null)
            return 0;
        var result = _repository.Delete(employee);
        if (result > 0 && employee.Image?.Length > 0)
        {
            documentService.Delete(employee.Image, "Images");
            return 1;
        }
        return 0;
    }

    public async Task<IEnumerable<EmployeeResponse>> GetAllAsync()
    {
        //return _repository.GetAllAsQueryable().Select(e => new EmployeeResponse 
        //{
        //    Age = e.Age,
        //    Email = e.Email,
        //    Id = e.Id,
        //    IsActive = e.IsActive,
        //    EmployeeType = e.EmployeeType.ToString(),
        //    Gender = e.Gender.ToString(),
        //    Name = e.Name,
        //    Salary = e.Salary
        //}).ToList();

        //return _repository.GetAllAsQueryable().Select(e => mapper.Map<EmployeeResponse>(e));

        //return _repository.GetAllAsync().Select(e => mapper.Map<EmployeeResponse>(e));

        return await _repository.GetAllAsQueryable()
                  .ProjectTo<EmployeeResponse>(mapper.ConfigurationProvider)
                  .ToListAsync();
    }

    public async Task<IEnumerable<EmployeeResponse>> GetAllAsync(string searchValue)
    {
        return await _repository.GetAllAsQueryable()
            .Where(e => e.Name.Contains(searchValue))
          .ProjectTo<EmployeeResponse>(mapper.ConfigurationProvider)
          .ToListAsync();
    }

    public  async Task<EmployeeDetailsResponse?> GetByIdAsync(int id)
    {
        var employee = await _repository.GetByIdAsync(id);
        return mapper.Map<EmployeeDetailsResponse>(employee);
    }

    public async Task<EmployeeDetailsResponse?> GetByIdWithIncludeAsync(int id)
    {
        var emplloyee = await _repository.GetAllAsQueryable().Include(e => e.Department).FirstOrDefaultAsync(e => e.Id == id);
        return mapper.Map<EmployeeDetailsResponse>(emplloyee);
    }

    public int Update(EmployeeUpdateRequest request)
    {
        return _repository.Update(mapper.Map<Employee>(request));
    }
}
