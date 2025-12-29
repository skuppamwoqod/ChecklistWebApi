using ChecklistWebApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace ChecklistWebApi.Data
{
    public class ChecklistDbContext : DbContext
    {
        public ChecklistDbContext(DbContextOptions<ChecklistDbContext> options) : base(options)
        {
        }
        public DbSet<Checklists> Checklists { get; set; }
        public DbSet<ChecklistSubmission> ChecklistSubmissions { get; set; }
    }
}
