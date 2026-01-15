using apiEcomerce.Context;

namespace apiEcomerce.Repositories
{
    public class GenericRepository<TEntity>(AppDbContext dbContext)
    where TEntity : class
    {
        private readonly AppDbContext _dbContext;

        public GenericRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
    {
    }
}
