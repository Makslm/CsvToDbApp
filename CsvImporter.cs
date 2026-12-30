using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace CsvToDbApp
{
    public class CsvImporter
    {
        private const int BatchSize = 10000;
        private const int CsvFieldCount = 6;

        public ImportResult Import(string filePath)
        {
            int totalRecords = 0;
            int skippedRecords = 0;
            int invalidFieldCount = 0;
            int invalidDateCount = 0;
            int emptyFieldCount = 0;
            var batch = new List<Person>();

            using (var reader = new StreamReader(filePath))
            {
                using (var db = new AppDbContext())
                {
                    using var transaction = db.Database.BeginTransaction();
                    try
                    {
                        string? line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            var parts = line.Split(';');

                            if (parts.Length != CsvFieldCount)
                            {
                                skippedRecords++;
                                invalidFieldCount++;
                                continue;
                            }

                            if (string.IsNullOrWhiteSpace(parts[1]) ||
                                string.IsNullOrWhiteSpace(parts[2]) ||
                                string.IsNullOrWhiteSpace(parts[3]) ||
                                string.IsNullOrWhiteSpace(parts[4]) ||
                                string.IsNullOrWhiteSpace(parts[5]))
                            {
                                skippedRecords++;
                                emptyFieldCount++;
                                continue;
                            }

                            if (DateTime.TryParseExact(parts[0], "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                            {
                                var person = new Person
                                {
                                    Date = date,
                                    FirstName = parts[1].Trim(),
                                    LastName = parts[2].Trim(),
                                    SurName = parts[3].Trim(),
                                    City = parts[4].Trim(),
                                    Country = parts[5].Trim()
                                };
                                batch.Add(person);
                                totalRecords++;

                                if (batch.Count >= BatchSize)
                                {
                                    db.Persons.AddRange(batch);
                                    db.SaveChanges();
                                    db.ChangeTracker.Clear();
                                    batch.Clear();
                                }
                            }
                            else
                            {
                                skippedRecords++;
                                invalidDateCount++;
                            }
                        }

                        if (batch.Count > 0)
                        {
                            db.Persons.AddRange(batch);
                            db.SaveChanges();
                            db.ChangeTracker.Clear();
                        }

                        transaction.Commit();
                        return new ImportResult(totalRecords, skippedRecords, invalidFieldCount, invalidDateCount, emptyFieldCount);
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }

    public class ImportResult
    {
        public int TotalRecords { get; }
        public int SkippedRecords { get; }
        public int InvalidFieldCount { get; }
        public int InvalidDateCount { get; }
        public int EmptyFieldCount { get; }

        public ImportResult(int totalRecords, int skippedRecords, int invalidFieldCount, int invalidDateCount, int emptyFieldCount)
        {
            TotalRecords = totalRecords;
            SkippedRecords = skippedRecords;
            InvalidFieldCount = invalidFieldCount;
            InvalidDateCount = invalidDateCount;
            EmptyFieldCount = emptyFieldCount;
        }
    }
}