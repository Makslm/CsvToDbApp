using System;
using System.Collections.Generic;
using System.Linq;

namespace CsvToDbApp
{
    public class BatchProcessor
    {
        private const int PageSize = 10000;

        public void Process(IQueryable<Person> query, Action<List<Person>> processBatch)
        {
            int totalCount = query.Count();
            int pages = (int)Math.Ceiling((double)totalCount / PageSize);

            for (int page = 0; page < pages; page++)
            {
                var batch = query
                    .OrderBy(p => p.Id)
                    .Skip(page * PageSize)
                    .Take(PageSize)
                    .ToList();

                processBatch(batch);
            }
        }
    }
}