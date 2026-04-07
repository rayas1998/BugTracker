using BugTrackerAPI.Data;
using BugTrackerAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BugTrackerAPI.Services
{
    public class BugService : IBugService
    {
        private readonly AppDbContext _context;

        public BugService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Bug>> GetAll()
        {
            return await _context.Bugs.ToListAsync();
        }

        public async Task<Bug> GetById(int id)
        {
            return await _context.Bugs.FindAsync(id);
        }

        public async Task<Bug> Create(Bug bug)
        {
            _context.Bugs.Add(bug);
            await _context.SaveChangesAsync();
            return bug;
        }

        public async Task<Bug> Update(int id, Bug bug)
        {
            var existing = await _context.Bugs.FindAsync(id);
            if (existing == null) return null;

            existing.Title = bug.Title;
            existing.Description = bug.Description;
            existing.Status = bug.Status;
            existing.Priority = bug.Priority;
            existing.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> Delete(int id)
        {
            var bug = await _context.Bugs.FindAsync(id);
            if (bug == null) return false;

            _context.Bugs.Remove(bug);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
