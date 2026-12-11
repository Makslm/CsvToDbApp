# CsvToDbApp

Windows Forms application (.NET 8.0) for importing CSV files into SQL Server, with filtering and export to Excel/XML.

## Stack
- C# / .NET 8.0 (WinForms)
- Entity Framework Core 8.0
- MS SQL Server (LocalDB)
- ClosedXML (Excel), System.Xml (XML)

## Features
- Import CSV line by line with batch insert (10,000 rows per batch).
- Handles files with more than 1,000,000 rows.
- Filter by any combination of fields using LINQ.
- Export filtered data to Excel and XML.
- Input validation and skipped rows counter.

## Structure
- `Form1` — UI
- `CsvImporter` — import logic
- `ExcelExporter` / `XmlExporter` — export
- `PersonFilterService` — LINQ query builder
- `BatchProcessor` — pagination

## Run
1. Install MS SQL Server LocalDB.
2. Open in Visual Studio 2022.
3. Press `F5`.

## Test Data
- `test.csv` — small sample.
- `generate_big_csv_test.py` — generates a large CSV for performance testing.
