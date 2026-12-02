using GymManagementSystemG02.Entities;

namespace GymManagementSystemG02.Repositories
{
    public interface IPlanRepository
    {
        IEnumerable<Plan> GetAll();
        Plan? GetById(int id);
        int Update(Plan plan);
    }
}
