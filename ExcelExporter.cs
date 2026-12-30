using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Linq;

namespace CsvToDbApp
{
    public class ExcelExporter
    {
        private readonly BatchProcessor _batchProcessor = new BatchProcessor();
        private const int MaxRowsPerSheet = 1048575;

        public int Export(IQueryable<Person> query, string filePath)
        {
            int totalExported = 0;
            int currentRow = 2;
            int sheetNumber = 1;

            using (var workbook = new XLWorkbook())
            {
                var worksheet = CreateNewSheet(workbook, sheetNumber);

                _batchProcessor.Process(query, batch =>
                {
                    foreach (var p in batch)
                    {
                        if (currentRow > MaxRowsPerSheet)
                        {
                            currentRow = 2;
                            sheetNumber++;
                            worksheet = CreateNewSheet(workbook, sheetNumber);
                        }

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

                foreach (var ws in workbook.Worksheets)
                {
                    ws.Columns().AdjustToContents();
                }
                workbook.SaveAs(filePath);
            }

            return totalExported;
        }

        private IXLWorksheet CreateNewSheet(XLWorkbook workbook, int sheetNumber)
        {
            var worksheet = workbook.Worksheets.Add($"Persons{sheetNumber}");

            worksheet.Cell(1, 1).Value = "Id";
            worksheet.Cell(1, 2).Value = "Date";
            worksheet.Cell(1, 3).Value = "FirstName";
            worksheet.Cell(1, 4).Value = "LastName";
            worksheet.Cell(1, 5).Value = "SurName";
            worksheet.Cell(1, 6).Value = "City";
            worksheet.Cell(1, 7).Value = "Country";

            return worksheet;
        }
    }
}