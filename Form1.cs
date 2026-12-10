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
                            if (parts.Length < 6) continue;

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
                        }
                    }

                    if (batch.Count > 0)
                    {
                        db.Persons.AddRange(batch);
                        db.SaveChanges();
                    }

                    MessageBox.Show($"Загружено {totalRecords} записей.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }

            btnSearch_Click(sender, e);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (var db = new AppDbContext())
            {
                var results = db.Persons.ToList();

                dataGridView1.DataSource = results;

                MessageBox.Show($"Загружено в таблицу: {results.Count} записей.");
            }
        }
    }
}