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

        public IQueryable<Person> BuildQuery(
            AppDbContext db,
            string city, string lastName, string firstName, string surName, string country, DateTime? date)
        {
            var query = db.Persons.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(city))
                query = query.Where(p => p.City.Contains(city.Trim()));

            if (!string.IsNullOrWhiteSpace(lastName))
                query = query.Where(p => p.LastName.Contains(lastName.Trim()));

            if (!string.IsNullOrWhiteSpace(firstName))
                query = query.Where(p => p.FirstName.Contains(firstName.Trim()));

            if (!string.IsNullOrWhiteSpace(surName))
                query = query.Where(p => p.SurName.Contains(surName.Trim()));

            if (!string.IsNullOrWhiteSpace(country))
                query = query.Where(p => p.Country.Contains(country.Trim()));

            if (date.HasValue)
                query = query.Where(p => p.Date == date.Value.Date);

            return query;
        }
    }
}