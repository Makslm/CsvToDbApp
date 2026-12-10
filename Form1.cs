using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace CsvToDbApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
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
                    var query = db.Persons.AsQueryable();

                    if (!string.IsNullOrWhiteSpace(txtCity.Text))
                    {
                        string city = txtCity.Text.Trim();
                        query = query.Where(p => p.City.Contains(city));
                    }

                    if (!string.IsNullOrWhiteSpace(txtLastName.Text))
                    {
                        string lastName = txtLastName.Text.Trim();
                        query = query.Where(p => p.LastName.Contains(lastName));
                    }

                    if (!string.IsNullOrWhiteSpace(txtFirstName.Text))
                    {
                        string firstName = txtFirstName.Text.Trim();
                        query = query.Where(p => p.FirstName.Contains(firstName));
                    }

                    if (!string.IsNullOrWhiteSpace(txtSurName.Text))
                    {
                        string surName = txtSurName.Text.Trim();
                        query = query.Where(p => p.SurName.Contains(surName));
                    }

                    if (!string.IsNullOrWhiteSpace(txtCountry.Text))
                    {
                        string country = txtCountry.Text.Trim();
                        query = query.Where(p => p.Country.Contains(country));
                    }

                    if (dtpDate.Checked)
                    {
                        DateTime selectedDate = dtpDate.Value.Date;
                        query = query.Where(p => p.Date == selectedDate);
                    }

                    var results = query.Take(1000).ToList();

                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = results;
                    dataGridView1.Refresh();

                    MessageBox.Show($"Найдено записей: {results.Count}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}");
            }
        }
    }
}