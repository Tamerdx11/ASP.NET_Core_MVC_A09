using AutoMapper.QueryableExtensions;
using Business_Logic_Layer.DTOs;
using Business_Logic_Layer.Services.Base;
using Data_Access_Layer.Entites;
using Data_Access_Layer.Repositories.BaseRepository;
using System.Threading.Tasks;

namespace Business_Logic_Layer.Services;

public class DepartmentService(IRepository<Department> _repository, IMapper mapper) : IDepartmentService
{
    public int Add(DepartmentRequest request)
    {
        return _repository.Add(request.ToDepartment());
    }

    public async Task<int> Delete(int id)
    {
        var department =await _repository.GetByIdAsync(id);
        if (department is not null)
            return _repository.Delete(department);
        else
            return 0;
    }

    public async Task<IEnumerable<DepartmentResponse>> GetAllAsync()
    {
        return (await _repository.GetAllAsync()).Select(d => d.ToResponse());
    }

    public async Task<DepartmentDetailsResponse?> GetByIdAsync(int id)
    {
        return (await _repository.GetByIdAsync(id))?.ToDetailsResponse();
    }

    public int Update(DepartmentUpdateRequest request)
    {
        return _repository.Update(request.ToDepartment());
    }

    public IQueryable<DepartmentSelection> GetAllNames()
    {
        return _repository.GetAllAsQueryable().ProjectTo<DepartmentSelection>(mapper.ConfigurationProvider);
    }

}
