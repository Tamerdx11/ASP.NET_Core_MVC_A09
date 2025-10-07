namespace Data_Access_Layer.Repositories;

public interface IUnitOfWork
{
    IDepartmentRepository Departments { get; }
    IEmployeeRepository Employees { get; }
    Task<int> SaveChangesAsync();
}
