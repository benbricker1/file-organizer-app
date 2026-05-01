using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using FileOrganizerApp.Models;

namespace FileOrganizerApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<OrganizationRun> OrganizationRuns { get; set; }
        public DbSet<OrganizationAction> OrganizationActions { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        { 
        }
    }
}
