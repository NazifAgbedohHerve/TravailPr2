using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TravailPr2.Models;

namespace TravailPr2.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<ExperienceModel> Experiences { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
    }
}
