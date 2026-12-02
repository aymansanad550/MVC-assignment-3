using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Entities;

namespace GymManagementSystemG02.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<Plan> GetAll()
        {
            return _dbContext.Plans.ToList();
        }

        public Plan? GetById(int id)
        {
            return _dbContext.Plans.Find(id);
        }

        public int Update(Plan plan)
        {
            plan.UpdatedAt = DateTime.Now;
            _dbContext.Plans.Update(plan);
            return _dbContext.SaveChanges();
        }
    }
}
