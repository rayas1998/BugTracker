using BugTrackerAPI.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace BugTrackerAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Bug> Bugs { get; set; }
    }
}
//CREATE TABLE Bugs (
//    Id INT IDENTITY(1,1) PRIMARY KEY,
//    Title NVARCHAR(255) NOT NULL,
//    Description NVARCHAR(MAX),
//    Status NVARCHAR(50) NOT NULL CHECK (Status IN ('Open','Closed','Work In Progress','Hold','Rejected')),
//    Priority NVARCHAR(20) NOT NULL DEFAULT 'Medium' CHECK (Priority IN ('Low','Medium','High','Critical')),
//CreatedAt DATETIME DEFAULT GETDATE(),
//    UpdatedAt DATETIME NULL
//);

//INSERT INTO Bugs (Title, Description, Status, Priority)
//VALUES ('Login Issue', 'User unable to login', 'Open', 'High');

//INSERT INTO Bugs (Title, Description, Status, Priority)
//VALUES ('UI Bug', 'Button not aligned properly', 'Work In Progress', 'Medium');

//INSERT INTO Bugs (Title, Description, Status, Priority)
//VALUES ('Crash Error', 'App crashes on submit', 'Open', 'Critical');


