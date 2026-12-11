using ClosedXML.Excel;
using System;
using System.Linq;

namespace CsvToDbApp
{
    public class ExcelExporter
    {
        private readonly BatchProcessor _batchProcessor = new BatchProcessor();

        public int Export(IQueryable<Person> query, string filePath)
        {
            int totalExported = 0;
            int currentRow = 2;

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Persons");

                worksheet.Cell(1, 1).Value = "Id";
                worksheet.Cell(1, 2).Value = "Date";
                worksheet.Cell(1, 3).Value = "FirstName";
                worksheet.Cell(1, 4).Value = "LastName";
                worksheet.Cell(1, 5).Value = "SurName";
                worksheet.Cell(1, 6).Value = "City";
                worksheet.Cell(1, 7).Value = "Country";

                _batchProcessor.Process(query, batch =>
                {
                    foreach (var p in batch)
                    {
                        worksheet.Cell(currentRow, 1).Value = p.Id;
                        worksheet.Cell(currentRow, 2).Value = p.Date.ToString("dd.MM.yyyy");
                        worksheet.Cell(currentRow, 3).Value = p.FirstName;
                        worksheet.Cell(currentRow, 4).Value = p.LastName;
                        worksheet.Cell(currentRow, 5).Value = p.SurName;
                        worksheet.Cell(currentRow, 6).Value = p.City;
                        worksheet.Cell(currentRow, 7).Value = p.Country;
                        currentRow++;
                        totalExported++;
                    }
                });

                worksheet.Columns().AdjustToContents();
                workbook.SaveAs(filePath);
            }

            return totalExported;
        }
    }
}