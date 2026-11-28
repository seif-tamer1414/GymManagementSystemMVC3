using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interface
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct=default);

        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);

        Task<int> UpdateAsync(Plan plan, CancellationToken ct = default);
    }
}
