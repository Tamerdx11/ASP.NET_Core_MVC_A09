using Data_Access_Layer.Context;
using Data_Access_Layer.Repositories.BaseRepository;

namespace Data_Access_Layer.Repositories;

public class DepartmentRepository(CompanyDbContext Context) 
    : Repository<Department>(Context), IDepartmentRepository, IRepository<Department>
{
}
