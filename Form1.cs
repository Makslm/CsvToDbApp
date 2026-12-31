using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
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
            dataGridView1.ReadOnly = true;
            UpdateActiveFiltersLabel();
        }

        private bool AreFiltersValid()
        {
            return _filterService.IsValidInput(txtCity.Text) &&
                   _filterService.IsValidInput(txtLastName.Text) &&
                   _filterService.IsValidInput(txtFirstName.Text) &&
                   _filterService.IsValidInput(txtSurName.Text) &&
                   _filterService.IsValidInput(txtCountry.Text);
        }

        private void UpdateActiveFiltersLabel()
        {
            var parts = new List<string>();

            if (!string.IsNullOrWhiteSpace(txtCity.Text)) parts.Add($"City = {txtCity.Text}");
            if (!string.IsNullOrWhiteSpace(txtLastName.Text)) parts.Add($"LastName = {txtLastName.Text}");
            if (!string.IsNullOrWhiteSpace(txtFirstName.Text)) parts.Add($"FirstName = {txtFirstName.Text}");
            if (!string.IsNullOrWhiteSpace(txtSurName.Text)) parts.Add($"SurName = {txtSurName.Text}");
            if (!string.IsNullOrWhiteSpace(txtCountry.Text)) parts.Add($"Country = {txtCountry.Text}");
            if (dtpDate.Checked) parts.Add($"Date = {dtpDate.Value:dd.MM.yyyy}");

            lblActiveFilters.Text = parts.Count == 0
                ? "No filters applied"
                : "Filters: " + string.Join(", ", parts);
        }

        private async Task LoadDataToGridAsync()
        {
            if (!AreFiltersValid())
            {
                MessageBox.Show("Search fields can contain only letters, spaces, and hyphens.", "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UpdateActiveFiltersLabel();

            string city = txtCity.Text;
            string lastName = txtLastName.Text;
            string firstName = txtFirstName.Text;
            string surName = txtSurName.Text;
            string country = txtCountry.Text;
            DateTime? selectedDate = dtpDate.Checked ? dtpDate.Value.Date : (DateTime?)null;

            btnSearch.Enabled = false;
            try
            {
                var result = await Task.Run(() =>
                {
                    using (var db = new AppDbContext())
                    {
                        var query = _filterService.BuildQuery(db, city, lastName, firstName, surName, country, selectedDate);
                        int totalCount = query.Count();
                        var results = query.OrderBy(p => p.Id).Take(MaxDisplayRows).ToList();
                        return new { TotalCount = totalCount, Results = results };
                    }
                });

                dataGridView1.DataSource = result.Results;
                MessageBox.Show($"Found records: {result.TotalCount}. Displayed: {result.Results.Count}.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Search error: {ex.Message}", "Error");
            }
            finally
            {
                btnSearch.Enabled = true;
            }
        }

        private async void btnLoadCsv_Click(object sender, EventArgs e)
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

            btnLoadCsv.Enabled = false;
            try
            {
                var result = await Task.Run(() => _csvImporter.Import(filePath));

                MessageBox.Show(
                    $"Successfully loaded: {result.TotalRecords} records.\n" +
                    $"Skipped: {result.SkippedRecords} rows.\n" +
                    $"  - Invalid field count: {result.InvalidFieldCount}\n" +
                    $"  - Invalid date: {result.InvalidDateCount}\n" +
                    $"  - Empty fields: {result.EmptyFieldCount}",
                    "Import Result");

                await LoadDataToGridAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during import: {ex.Message}", "Import Error");
            }
            finally
            {
                btnLoadCsv.Enabled = true;
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await LoadDataToGridAsync();
        }

        private async void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (!AreFiltersValid())
            {
                MessageBox.Show("Filter fields can contain only letters, spaces, and hyphens.", "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            saveFileDialog1.FileName = "Persons_Export.xlsx";
            saveFileDialog1.Filter = "Excel Files|*.xlsx";
            if (saveFileDialog1.ShowDialog() != DialogResult.OK) return;

            string city = txtCity.Text;
            string lastName = txtLastName.Text;
            string firstName = txtFirstName.Text;
            string surName = txtSurName.Text;
            string country = txtCountry.Text;
            DateTime? selectedDate = dtpDate.Checked ? dtpDate.Value.Date : (DateTime?)null;

            btnExportExcel.Enabled = false;
            try
            {
                int exported = await Task.Run(() =>
                {
                    using (var db = new AppDbContext())
                    {
                        var query = _filterService.BuildQuery(db, city, lastName, firstName, surName, country, selectedDate);
                        if (!query.Any()) return 0;
                        return _excelExporter.Export(query, saveFileDialog1.FileName);
                    }
                });

                if (exported == 0)
                    MessageBox.Show("No data to export with current filters.", "Export Error");
                else
                    MessageBox.Show($"Exported {exported} records to Excel.", "Success");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting to Excel: {ex.Message}", "Export Error");
            }
            finally
            {
                btnExportExcel.Enabled = true;
            }
        }

        private async void btnExportXml_Click(object sender, EventArgs e)
        {
            if (!AreFiltersValid())
            {
                MessageBox.Show("Filter fields can contain only letters, spaces, and hyphens.", "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            saveFileDialogXml.FileName = "Persons_Export.xml";
            saveFileDialogXml.Filter = "XML Files|*.xml";
            if (saveFileDialogXml.ShowDialog() != DialogResult.OK) return;

            string city = txtCity.Text;
            string lastName = txtLastName.Text;
            string firstName = txtFirstName.Text;
            string surName = txtSurName.Text;
            string country = txtCountry.Text;
            DateTime? selectedDate = dtpDate.Checked ? dtpDate.Value.Date : (DateTime?)null;

            btnExportXml.Enabled = false;
            try
            {
                int exported = await Task.Run(() =>
                {
                    using (var db = new AppDbContext())
                    {
                        var query = _filterService.BuildQuery(db, city, lastName, firstName, surName, country, selectedDate);
                        if (!query.Any()) return 0;
                        return _xmlExporter.Export(query, saveFileDialogXml.FileName);
                    }
                });

                if (exported == 0)
                    MessageBox.Show("No data to export with current filters.", "Export Error");
                else
                    MessageBox.Show($"Exported {exported} records to XML.", "Success");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting to XML: {ex.Message}", "Export Error");
            }
            finally
            {
                btnExportXml.Enabled = true;
            }
        }

        private async void btnResetFilters_Click(object sender, EventArgs e)
        {
            txtCity.Text = "";
            txtLastName.Text = "";
            txtFirstName.Text = "";
            txtSurName.Text = "";
            txtCountry.Text = "";
            dtpDate.Checked = false;

            UpdateActiveFiltersLabel();

            await LoadDataToGridAsync();
        }
    }
}