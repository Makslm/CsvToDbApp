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

                            if (parts.Length < CsvFieldCount)
                            {
                                skippedRecords++;
                                continue;
                            }

                            if (DateTime.TryParseExact(parts[0], "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                            {
                                var person = new Person
                                {
                                    Date = date,
                                    FirstName = parts[1],
                                    LastName = parts[2],
                                    SurName = parts[3],
                                    City = parts[4],
                                    Country = parts[5]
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
                            }
                        }

                        if (batch.Count > 0)
                        {
                            db.Persons.AddRange(batch);
                            db.SaveChanges();
                            db.ChangeTracker.Clear();
                        }

                        transaction.Commit();
                        return new ImportResult(totalRecords, skippedRecords);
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

        public ImportResult(int totalRecords, int skippedRecords)
        {
            TotalRecords = totalRecords;
            SkippedRecords = skippedRecords;
        }
    }
}