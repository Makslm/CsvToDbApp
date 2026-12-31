using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CsvToDbApp
{
    public partial class MainForm : Form
    {
        private const int MaxDisplayRows = 1000;

        private readonly CsvImporter _csvImporter = new CsvImporter();
        private readonly ExcelExporter _excelExporter = new ExcelExporter();
        private readonly XmlExporter _xmlExporter = new XmlExporter();
        private readonly PersonFilterService _filterService = new PersonFilterService();

        public MainForm()
        {
            InitializeComponent();
            personsGrid.ReadOnly = true;
            UpdateActiveFiltersLabel();
        }

        private PersonFilter CreateFilterFromUi()
        {
            return new PersonFilter
            {
                City = txtCityFilter.Text,
                LastName = txtLastNameFilter.Text,
                FirstName = txtFirstNameFilter.Text,
                SurName = txtSurNameFilter.Text,
                Country = txtCountryFilter.Text,
                Date = dtpDateFilter.Checked ? dtpDateFilter.Value.Date : (DateTime?)null
            };
        }

        private bool AreFiltersValid()
        {
            return _filterService.IsValidInput(txtCityFilter.Text) &&
                   _filterService.IsValidInput(txtLastNameFilter.Text) &&
                   _filterService.IsValidInput(txtFirstNameFilter.Text) &&
                   _filterService.IsValidInput(txtSurNameFilter.Text) &&
                   _filterService.IsValidInput(txtCountryFilter.Text);
        }

        private void UpdateActiveFiltersLabel()
        {
            var parts = new List<string>();

            if (!string.IsNullOrWhiteSpace(txtCityFilter.Text)) parts.Add($"City = {txtCityFilter.Text}");
            if (!string.IsNullOrWhiteSpace(txtLastNameFilter.Text)) parts.Add($"LastName = {txtLastNameFilter.Text}");
            if (!string.IsNullOrWhiteSpace(txtFirstNameFilter.Text)) parts.Add($"FirstName = {txtFirstNameFilter.Text}");
            if (!string.IsNullOrWhiteSpace(txtSurNameFilter.Text)) parts.Add($"SurName = {txtSurNameFilter.Text}");
            if (!string.IsNullOrWhiteSpace(txtCountryFilter.Text)) parts.Add($"Country = {txtCountryFilter.Text}");
            if (dtpDateFilter.Checked) parts.Add($"Date = {dtpDateFilter.Value:dd.MM.yyyy}");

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

            PersonFilter filter = CreateFilterFromUi();

            btnSearch.Enabled = false;
            try
            {
                var result = await Task.Run(() =>
                {
                    using (var db = new AppDbContext())
                    {
                        var query = _filterService.BuildQuery(db, filter);
                        int totalCount = query.Count();
                        var results = query.OrderBy(p => p.Id).Take(MaxDisplayRows).ToList();
                        return new { TotalCount = totalCount, Results = results };
                    }
                });

                personsGrid.DataSource = result.Results;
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
            if (csvFileDialog.ShowDialog() != DialogResult.OK) return;

            string filePath = csvFileDialog.FileName;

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

            btnImportCsv.Enabled = false;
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
                btnImportCsv.Enabled = true;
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

            excelSaveDialog.FileName = "Persons_Export.xlsx";
            excelSaveDialog.Filter = "Excel Files|*.xlsx";
            if (excelSaveDialog.ShowDialog() != DialogResult.OK) return;

            PersonFilter filter = CreateFilterFromUi();

            btnExportExcel.Enabled = false;
            try
            {
                int exported = await Task.Run(() =>
                {
                    using (var db = new AppDbContext())
                    {
                        var query = _filterService.BuildQuery(db, filter);
                        if (!query.Any()) return 0;
                        return _excelExporter.Export(query, excelSaveDialog.FileName);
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

            xmlSaveDialog.FileName = "Persons_Export.xml";
            xmlSaveDialog.Filter = "XML Files|*.xml";
            if (xmlSaveDialog.ShowDialog() != DialogResult.OK) return;

            PersonFilter filter = CreateFilterFromUi();

            btnExportXml.Enabled = false;
            try
            {
                int exported = await Task.Run(() =>
                {
                    using (var db = new AppDbContext())
                    {
                        var query = _filterService.BuildQuery(db, filter);
                        if (!query.Any()) return 0;
                        return _xmlExporter.Export(query, xmlSaveDialog.FileName);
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
            txtCityFilter.Text = "";
            txtLastNameFilter.Text = "";
            txtFirstNameFilter.Text = "";
            txtSurNameFilter.Text = "";
            txtCountryFilter.Text = "";
            dtpDateFilter.Checked = false;

            UpdateActiveFiltersLabel();

            await LoadDataToGridAsync();
        }
    }
}