using BugTrackerAPI.Models;

namespace BugTrackerAPI.Services
{
    public interface IBugService
    {
        Task<IEnumerable<Bug>> GetAll();
        Task<Bug> GetById(int id);
        Task<Bug> Create(Bug bug);
        Task<Bug> Update(int id, Bug bug);
        Task<bool> Delete(int id);
    }
}
