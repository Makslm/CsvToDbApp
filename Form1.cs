using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace CsvToDbApp
{
    public partial class Form1 : Form
    {
        private const int MaxDisplayRows = 1000;

        private readonly CsvImporter _csvImporter = new CsvImporter();
        private readonly ExcelExporter _excelExporter = new ExcelExporter();
        private readonly XmlExporter _xmlExporter = new XmlExporter();
        private readonly PersonFilterService _filterService = new PersonFilterService();

        public Form1()
        {
            InitializeComponent();
        }

        private IQueryable<Person> GetFilteredQuery(AppDbContext db)
        {
            DateTime? selectedDate = dtpDate.Checked ? dtpDate.Value.Date : (DateTime?)null;
            return _filterService.BuildQuery(db, txtCity.Text, txtLastName.Text, txtFirstName.Text, txtSurName.Text, txtCountry.Text, selectedDate);
        }

        private bool IsValidInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return true;
            return input.All(c => char.IsLetter(c) || c == ' ' || c == '-');
        }

        private void LoadDataToGrid()
        {
            if (!IsValidInput(txtCity.Text) ||
                !IsValidInput(txtLastName.Text) ||
                !IsValidInput(txtFirstName.Text) ||
                !IsValidInput(txtSurName.Text) ||
                !IsValidInput(txtCountry.Text))
            {
                MessageBox.Show("Search fields can contain only letters, spaces, and hyphens.", "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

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

            try
            {
                var result = _csvImporter.Import(filePath);
                MessageBox.Show($"Successfully loaded: {result.TotalRecords} records.\nSkipped (invalid): {result.SkippedRecords} rows.", "Import Result");
                LoadDataToGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during import: {ex.Message}", "Import Error");
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadDataToGrid();
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (!IsValidInput(txtCity.Text) ||
                !IsValidInput(txtLastName.Text) ||
                !IsValidInput(txtFirstName.Text) ||
                !IsValidInput(txtSurName.Text) ||
                !IsValidInput(txtCountry.Text))
            {
                MessageBox.Show("Filter fields can contain only letters, spaces, and hyphens.", "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                saveFileDialog1.FileName = "Persons_Export.xlsx";
                saveFileDialog1.Filter = "Excel Files|*.xlsx";
                if (saveFileDialog1.ShowDialog() != DialogResult.OK) return;

                using (var db = new AppDbContext())
                {
                    var query = GetFilteredQuery(db);

                    if (!query.Any())
                    {
                        MessageBox.Show("No data to export with current filters.", "Export Error");
                        return;
                    }

                    int exported = _excelExporter.Export(query, saveFileDialog1.FileName);
                    MessageBox.Show($"Exported {exported} records to Excel.", "Success");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting to Excel: {ex.Message}", "Export Error");
            }
        }

        private void btnExportXml_Click(object sender, EventArgs e)
        {
            if (!IsValidInput(txtCity.Text) ||
                !IsValidInput(txtLastName.Text) ||
                !IsValidInput(txtFirstName.Text) ||
                !IsValidInput(txtSurName.Text) ||
                !IsValidInput(txtCountry.Text))
            {
                MessageBox.Show("Filter fields can contain only letters, spaces, and hyphens.", "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                saveFileDialogXml.FileName = "Persons_Export.xml";
                saveFileDialogXml.Filter = "XML Files|*.xml";
                if (saveFileDialogXml.ShowDialog() != DialogResult.OK) return;

                using (var db = new AppDbContext())
                {
                    var query = GetFilteredQuery(db);

                    if (!query.Any())
                    {
                        MessageBox.Show("No data to export with current filters.", "Export Error");
                        return;
                    }

                    int exported = _xmlExporter.Export(query, saveFileDialogXml.FileName);
                    MessageBox.Show($"Exported {exported} records to XML.", "Success");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting to XML: {ex.Message}", "Export Error");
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
    }
}