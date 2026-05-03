using System;
using System.Collections.Generic;
using System.Text;
using TravailPr2.Data;
using TravailPr2.Models;

namespace TravailPr2.Services
{
    public class ExperienceService
    {
        private readonly DbContextFactory _factory = new DbContextFactory();

        public void Ajouter(ExperienceModel exp)
        {
            using var db = _factory.CreateDbContext(Array.Empty<string>());
            db.Experiences.Add(exp);
            db.SaveChanges();
        }

        public List<ExperienceModel> ObtenirTous()
        {
            using var db = _factory.CreateDbContext(Array.Empty<string>());
            return db.Experiences.OrderByDescending(e => e.DateExecution).ToList();
        }
    }
}
