using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace CsvToDbApp
{
    public class PersonFilterService
    {
        public bool IsValidInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return true;
            return input.All(c => char.IsLetter(c) || c == ' ' || c == '-');
        }

        public IQueryable<Person> BuildQuery(AppDbContext db, PersonFilter filter)
        {
            var query = db.Persons.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.City))
                query = query.Where(p => p.City.Contains(filter.City.Trim()));

            if (!string.IsNullOrWhiteSpace(filter.LastName))
                query = query.Where(p => p.LastName.Contains(filter.LastName.Trim()));

            if (!string.IsNullOrWhiteSpace(filter.FirstName))
                query = query.Where(p => p.FirstName.Contains(filter.FirstName.Trim()));

            if (!string.IsNullOrWhiteSpace(filter.SurName))
                query = query.Where(p => p.SurName.Contains(filter.SurName.Trim()));

            if (!string.IsNullOrWhiteSpace(filter.Country))
                query = query.Where(p => p.Country.Contains(filter.Country.Trim()));

            if (filter.Date.HasValue)
                query = query.Where(p => p.Date == filter.Date.Value.Date);

            return query;
        }
    }
}