using Data_Access_Layer.Context;
using Data_Access_Layer.Repositories.BaseRepository;
using System.Threading.Tasks;

namespace Data_Access_Layer.Repositories;

public class Repository<TEntity>(CompanyDbContext Context) 
    : IRepository<TEntity> where TEntity : BaseEntity
{
    private readonly DbSet<TEntity> _dbSet = Context.Set<TEntity>();

    public IQueryable<TEntity> GetAllAsQueryable()
    {
        return _dbSet.Where(e => !e.IsDeleted);
    }

    public int Add(TEntity item)
    {
        _dbSet.Add(item);
        return Context.SaveChanges();
    }

    public int Delete(TEntity item)
    {
        item.IsDeleted = true;
        _dbSet.Update(item);
        return Context.SaveChanges();
    }

    public async Task<IEnumerable<TEntity>> GetAllAsync(bool TrackChanges = false)
    {
        if (TrackChanges)
            return await _dbSet.Where(i => !i.IsDeleted).ToListAsync();
        else
            return await _dbSet.Where(i => !i.IsDeleted).AsNoTracking().ToListAsync();
    }

    public virtual async Task<TEntity?> GetByIdAsync(int id)
    {
        var item = await _dbSet.FindAsync(id);
        if (item is null || item.IsDeleted)
            return null;
        else return item;
    }

    public int Update(TEntity item)
    {
        _dbSet.Update(item);
        return Context.SaveChanges();
    }
}
