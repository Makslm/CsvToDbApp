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
            int batchSize = 10000;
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

                            if (parts.Length < 6)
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

                                if (batch.Count >= batchSize)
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

                    MessageBox.Show($"Успешно загружено: {totalRecords} записей.\nПропущено (битых): {skippedRecords} строк.", "Результат импорта");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке: {ex.Message}");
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
                    var results = query.Take(1000).ToList();

                    dataGridView1.DataSource = results;

                    MessageBox.Show($"Найдено записей: {results.Count}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}");
            }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (saveFileDialog1.ShowDialog() != DialogResult.OK) return;

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Persons");

                    worksheet.Cell(1, 1).Value = "Id";
                    worksheet.Cell(1, 2).Value = "Дата";
                    worksheet.Cell(1, 3).Value = "Имя";
                    worksheet.Cell(1, 4).Value = "Фамилия";
                    worksheet.Cell(1, 5).Value = "Отчество";
                    worksheet.Cell(1, 6).Value = "Город";
                    worksheet.Cell(1, 7).Value = "Страна";

                    int currentRow = 2;
                    int pageSize = 10000;
                    int totalExported = 0;

                    using (var db = new AppDbContext())
                    {
                        var baseQuery = GetFilteredQuery(db);
                        int totalCount = baseQuery.Count();

                        if (totalCount == 0)
                        {
                            MessageBox.Show("Нет данных для экспорта по выбранным фильтрам.");
                            return;
                        }

                        int pages = (int)Math.Ceiling((double)totalCount / pageSize);

                        for (int page = 0; page < pages; page++)
                        {
                            var batch = baseQuery
                                .OrderBy(p => p.Id)
                                .Skip(page * pageSize)
                                .Take(pageSize)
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

                    MessageBox.Show($"Экспортировано {totalExported} записей в Excel.", "Успех");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте в Excel: {ex.Message}", "Ошибка");
            }
        }
    }
}