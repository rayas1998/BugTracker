using BugTrackerAPI.Models;

namespace BugTrackerAPI.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Bugs.Any())
            {
                return;   // DB has been seeded
            }

            var bugs = new Bug[]
            {
                new Bug { Title = "Fix Login Page", Description = "Users encounter 401 errors intermittently.", Status = "Open", Priority = "High", CreatedAt = DateTime.Now },
                new Bug { Title = "Update Dependency", Description = "Upgrade to the latest security patch.", Status = "Work In Progress", Priority = "Medium", CreatedAt = DateTime.Now },
                new Bug { Title = "UI Alignment", Description = "Submit button is misaligned on mobile screens.", Status = "Open", Priority = "Low", CreatedAt = DateTime.Now },
                new Bug { Title = "Database Timeout", Description = "Queries are taking too long on the reports page.", Status = "Hold", Priority = "Critical", CreatedAt = DateTime.Now },
                new Bug { Title = "Broken Link", Description = "Privacy policy link in footer is dead.", Status = "Closed", Priority = "Low", CreatedAt = DateTime.Now }
            };

            context.Bugs.AddRange(bugs);
            context.SaveChanges();
        }
    }
}
