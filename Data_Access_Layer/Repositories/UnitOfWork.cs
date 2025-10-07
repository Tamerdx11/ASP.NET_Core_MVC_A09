using Data_Access_Layer.Context;

namespace Data_Access_Layer.Repositories;

public class UnitOfWork(CompanyDbContext context,
    IEmployeeRepository employee,
    IDepartmentRepository department) : IUnitOfWork
{
    public IDepartmentRepository Departments => department;

    public IEmployeeRepository Employees => employee;

    public async Task<int> SaveChangesAsync()
    {
        return await context.SaveChangesAsync();
    }
}
