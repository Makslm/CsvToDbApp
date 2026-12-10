using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace CsvToDbApp
{
    public partial class Form1 : Form
    {
        private const int BatchSize = 10000;
        private const int PageSize = 10000;
        private const int MaxDisplayRows = 1000;
        private const int CsvFieldCount = 6;

        public Form1()
        {
            InitializeComponent();
        }

        private IQueryable<Person> GetFilteredQuery(AppDbContext db)
        {
            var query = db.Persons.AsQueryable();

            if (!string.IsNullOrWhiteSpace(txtCity.Text))
                query = query.Where(p => p.City.Contains(txtCity.Text.Trim()));

            if (!string.IsNullOrWhiteSpace(txtLastName.Text))
                query = query.Where(p => p.LastName.Contains(txtLastName.Text.Trim()));

            if (!string.IsNullOrWhiteSpace(txtFirstName.Text))
                query = query.Where(p => p.FirstName.Contains(txtFirstName.Text.Trim()));

            if (!string.IsNullOrWhiteSpace(txtSurName.Text))
                query = query.Where(p => p.SurName.Contains(txtSurName.Text.Trim()));

            if (!string.IsNullOrWhiteSpace(txtCountry.Text))
                query = query.Where(p => p.Country.Contains(txtCountry.Text.Trim()));

            if (dtpDate.Checked)
            {
                DateTime selectedDate = dtpDate.Value.Date;
                query = query.Where(p => p.Date == selectedDate);
            }

            return query;
        }

        private void btnLoadCsv_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() != DialogResult.OK) return;

            string filePath = openFileDialog1.FileName;

            if (Path.GetExtension(filePath).ToLower() != ".csv")
            {
                MessageBox.Show("Please select a .csv file.", "Invalid file format", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (new FileInfo(filePath).Length == 0)
            {
                MessageBox.Show("The selected file is empty.", "Empty file", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int totalRecords = 0;
            int skippedRecords = 0;
            var batch = new List<Person>();

            try
            {
                using (var db = new AppDbContext())
                {
                    db.Database.EnsureCreated();

                    using (var reader = new StreamReader(filePath))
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

                            if (DateTime.TryParse(parts[0], out DateTime date))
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
                                    batch.Clear();
                                }
                            }
                            else
                            {
                                skippedRecords++;
                            }
                        }
                    }

                    if (batch.Count > 0)
                    {
                        db.Persons.AddRange(batch);
                        db.SaveChanges();
                    }

                    MessageBox.Show($"Successfully loaded: {totalRecords} records.\nSkipped (invalid): {skippedRecords} rows.", "Import Result");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during import: {ex.Message}", "Import Error");
            }

            btnSearch_Click(sender, e);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var query = GetFilteredQuery(db);
                    var results = query.Take(MaxDisplayRows).ToList();

                    dataGridView1.DataSource = results;

                    MessageBox.Show($"Found records: {results.Count}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Search error: {ex.Message}", "Error");
            }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialog1.FileName = "Persons_Export.xlsx";
                saveFileDialog1.Filter = "Excel Files|*.xlsx";
                if (saveFileDialog1.ShowDialog() != DialogResult.OK) return;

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

                    int currentRow = 2;
                    int totalExported = 0;

                    using (var db = new AppDbContext())
                    {
                        var baseQuery = GetFilteredQuery(db);
                        int totalCount = baseQuery.Count();

                        if (totalCount == 0)
                        {
                            MessageBox.Show("No data to export with current filters.", "Export Error");
                            return;
                        }

                        int pages = (int)Math.Ceiling((double)totalCount / PageSize);

                        for (int page = 0; page < pages; page++)
                        {
                            var batch = baseQuery
                                .OrderBy(p => p.Id)
                                .Skip(page * PageSize)
                                .Take(PageSize)
                                .ToList();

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
                            }

                            totalExported += batch.Count;
                        }
                    }

                    worksheet.Columns().AdjustToContents();
                    workbook.SaveAs(saveFileDialog1.FileName);

                    MessageBox.Show($"Exported {totalExported} records to Excel.", "Success");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting to Excel: {ex.Message}", "Export Error");
            }
        }

        private void btnResetFilters_Click(object sender, EventArgs e)
        {
            txtCity.Text = "";
            txtLastName.Text = "";
            txtFirstName.Text = "";
            txtSurName.Text = "";
            txtCountry.Text = "";
            dtpDate.Checked = false;
        }

        private void btnExportXml_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialogXml.FileName = "Persons_Export.xml";
                saveFileDialogXml.Filter = "XML Files|*.xml";
                if (saveFileDialogXml.ShowDialog() != DialogResult.OK) return;

                using (var db = new AppDbContext())
                {
                    var baseQuery = GetFilteredQuery(db);
                    int totalCount = baseQuery.Count();

                    if (totalCount == 0)
                    {
                        MessageBox.Show("No data to export with current filters.", "Export Error");
                        return;
                    }

                    using (var writer = System.Xml.XmlWriter.Create(saveFileDialogXml.FileName, new System.Xml.XmlWriterSettings { Indent = true }))
                    {
                        writer.WriteStartDocument();
                        writer.WriteStartElement("TestProgram");

                        int pages = (int)Math.Ceiling((double)totalCount / PageSize);
                        int currentId = 1;

                        for (int page = 0; page < pages; page++)
                        {
                            var batch = baseQuery
                                .OrderBy(p => p.Id)
                                .Skip(page * PageSize)
                                .Take(PageSize)
                                .ToList();

                            foreach (var p in batch)
                            {
                                writer.WriteStartElement("Record");
                                writer.WriteAttributeString("id", currentId.ToString());

                                writer.WriteElementString("Date", p.Date.ToString("dd.MM.yyyy"));
                                writer.WriteElementString("FirstName", p.FirstName);
                                writer.WriteElementString("LastName", p.LastName);
                                writer.WriteElementString("SurName", p.SurName);
                                writer.WriteElementString("City", p.City);
                                writer.WriteElementString("Country", p.Country);

                                writer.WriteEndElement();
                                currentId++;
                            }
                        }

                        writer.WriteEndElement();
                        writer.WriteEndDocument();
                    }

                    MessageBox.Show($"Exported {totalCount} records to XML.", "Success");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting to XML: {ex.Message}", "Export Error");
            }
        }
    }
}