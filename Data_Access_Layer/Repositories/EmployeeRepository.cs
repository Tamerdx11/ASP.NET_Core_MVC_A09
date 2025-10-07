using Data_Access_Layer.Context;
using Data_Access_Layer.Repositories.BaseRepository;

namespace Data_Access_Layer.Repositories;

public class EmployeeRepository(CompanyDbContext Context)
    : Repository<Employee>(Context), IEmployeeRepository, IRepository<Employee>
{
}
