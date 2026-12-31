namespace CsvToDbApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnImportCsv = new Button();
            personsGrid = new DataGridView();
            csvFileDialog = new OpenFileDialog();
            City = new Label();
            LastName = new Label();
            txtCityFilter = new TextBox();
            txtLastNameFilter = new TextBox();
            btnSearch = new Button();
            firstName = new Label();
            surName = new Label();
            txtSurNameFilter = new TextBox();
            txtFirstNameFilter = new TextBox();
            date = new Label();
            country = new Label();
            txtCountryFilter = new TextBox();
            dtpDateFilter = new DateTimePicker();
            btnExportExcel = new Button();
            excelSaveDialog = new SaveFileDialog();
            btnResetFilters = new Button();
            btnExportXml = new Button();
            xmlSaveDialog = new SaveFileDialog();
            lblActiveFilters = new Label();
            ((System.ComponentModel.ISupportInitialize)personsGrid).BeginInit();
            SuspendLayout();
            // 
            // btnImportCsv
            // 
            btnImportCsv.Location = new Point(173, 5);
            btnImportCsv.Name = "btnImportCsv";
            btnImportCsv.Size = new Size(111, 23);
            btnImportCsv.TabIndex = 0;
            btnImportCsv.Text = "Загрузить CSV";
            btnImportCsv.UseVisualStyleBackColor = true;
            btnImportCsv.Click += btnLoadCsv_Click;
            // 
            // personsGrid
            // 
            personsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            personsGrid.Location = new Point(139, 37);
            personsGrid.Name = "personsGrid";
            personsGrid.RowHeadersWidth = 62;
            personsGrid.Size = new Size(535, 253);
            personsGrid.TabIndex = 1;
            // 
            // csvFileDialog
            // 
            csvFileDialog.FileName = "openFileDialog1";
            // 
            // City
            // 
            City.AutoSize = true;
            City.Location = new Point(375, 355);
            City.Name = "City";
            City.Size = new Size(28, 15);
            City.TabIndex = 2;
            City.Text = "City";
            // 
            // LastName
            // 
            LastName.AutoSize = true;
            LastName.Location = new Point(375, 299);
            LastName.Name = "LastName";
            LastName.Size = new Size(60, 15);
            LastName.TabIndex = 3;
            LastName.Text = "LastName";
            // 
            // txtCityFilter
            // 
            txtCityFilter.Location = new Point(375, 373);
            txtCityFilter.Name = "txtCityFilter";
            txtCityFilter.Size = new Size(100, 23);
            txtCityFilter.TabIndex = 4;
            // 
            // txtLastNameFilter
            // 
            txtLastNameFilter.Location = new Point(375, 317);
            txtLastNameFilter.Name = "txtLastNameFilter";
            txtLastNameFilter.Size = new Size(100, 23);
            txtLastNameFilter.TabIndex = 5;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(510, 458);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // firstName
            // 
            firstName.AutoSize = true;
            firstName.Location = new Point(139, 299);
            firstName.Margin = new Padding(2, 0, 2, 0);
            firstName.Name = "firstName";
            firstName.Size = new Size(61, 15);
            firstName.TabIndex = 7;
            firstName.Text = "FirstName";
            // 
            // surName
            // 
            surName.AutoSize = true;
            surName.Location = new Point(554, 299);
            surName.Margin = new Padding(2, 0, 2, 0);
            surName.Name = "surName";
            surName.Size = new Size(56, 15);
            surName.TabIndex = 8;
            surName.Text = "SurName";
            // 
            // txtSurNameFilter
            // 
            txtSurNameFilter.Location = new Point(554, 317);
            txtSurNameFilter.Margin = new Padding(2);
            txtSurNameFilter.Name = "txtSurNameFilter";
            txtSurNameFilter.Size = new Size(106, 23);
            txtSurNameFilter.TabIndex = 9;
            // 
            // txtFirstNameFilter
            // 
            txtFirstNameFilter.Location = new Point(139, 317);
            txtFirstNameFilter.Margin = new Padding(2);
            txtFirstNameFilter.Name = "txtFirstNameFilter";
            txtFirstNameFilter.Size = new Size(106, 23);
            txtFirstNameFilter.TabIndex = 10;
            // 
            // date
            // 
            date.AutoSize = true;
            date.Location = new Point(139, 355);
            date.Margin = new Padding(2, 0, 2, 0);
            date.Name = "date";
            date.Size = new Size(31, 15);
            date.TabIndex = 11;
            date.Text = "Date";
            // 
            // country
            // 
            country.AutoSize = true;
            country.Location = new Point(554, 355);
            country.Margin = new Padding(2, 0, 2, 0);
            country.Name = "country";
            country.Size = new Size(50, 15);
            country.TabIndex = 12;
            country.Text = "Country";
            // 
            // txtCountryFilter
            // 
            txtCountryFilter.Location = new Point(554, 375);
            txtCountryFilter.Margin = new Padding(2);
            txtCountryFilter.Name = "txtCountryFilter";
            txtCountryFilter.Size = new Size(106, 23);
            txtCountryFilter.TabIndex = 13;
            // 
            // dtpDateFilter
            // 
            dtpDateFilter.Checked = false;
            dtpDateFilter.Location = new Point(139, 372);
            dtpDateFilter.Margin = new Padding(2);
            dtpDateFilter.Name = "dtpDateFilter";
            dtpDateFilter.ShowCheckBox = true;
            dtpDateFilter.Size = new Size(211, 23);
            dtpDateFilter.TabIndex = 14;
            // 
            // btnExportExcel
            // 
            btnExportExcel.Location = new Point(363, 5);
            btnExportExcel.Margin = new Padding(2);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(94, 23);
            btnExportExcel.TabIndex = 15;
            btnExportExcel.Text = "Export Excel";
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // btnResetFilters
            // 
            btnResetFilters.Location = new Point(209, 458);
            btnResetFilters.Name = "btnResetFilters";
            btnResetFilters.Size = new Size(123, 23);
            btnResetFilters.TabIndex = 16;
            btnResetFilters.Text = "Reset Filters";
            btnResetFilters.UseVisualStyleBackColor = true;
            btnResetFilters.Click += btnResetFilters_Click;
            // 
            // btnExportXml
            // 
            btnExportXml.Location = new Point(554, 5);
            btnExportXml.Name = "btnExportXml";
            btnExportXml.Size = new Size(75, 23);
            btnExportXml.TabIndex = 17;
            btnExportXml.Text = "Export Xml";
            btnExportXml.UseVisualStyleBackColor = true;
            btnExportXml.Click += btnExportXml_Click;
            // 
            // lblActiveFilters
            // 
            lblActiveFilters.AutoSize = true;
            lblActiveFilters.Location = new Point(52, 423);
            lblActiveFilters.Name = "lblActiveFilters";
            lblActiveFilters.Size = new Size(97, 15);
            lblActiveFilters.TabIndex = 18;
            lblActiveFilters.Text = "No filters applied";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 517);
            Controls.Add(lblActiveFilters);
            Controls.Add(btnExportXml);
            Controls.Add(btnResetFilters);
            Controls.Add(btnExportExcel);
            Controls.Add(dtpDateFilter);
            Controls.Add(txtCountryFilter);
            Controls.Add(country);
            Controls.Add(date);
            Controls.Add(txtFirstNameFilter);
            Controls.Add(txtSurNameFilter);
            Controls.Add(surName);
            Controls.Add(firstName);
            Controls.Add(btnSearch);
            Controls.Add(txtLastNameFilter);
            Controls.Add(txtCityFilter);
            Controls.Add(LastName);
            Controls.Add(City);
            Controls.Add(personsGrid);
            Controls.Add(btnImportCsv);
            Name = "MainForm";
            Text = "MainForm";
            ((System.ComponentModel.ISupportInitialize)personsGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnImportCsv;
        private DataGridView personsGrid;
        private OpenFileDialog csvFileDialog;
        private Label City;
        private Label LastName;
        private TextBox txtCityFilter;
        private TextBox txtLastNameFilter;
        private Button btnSearch;
        private Label firstName;
        private Label surName;
        private TextBox txtSurNameFilter;
        private TextBox txtFirstNameFilter;
        private Label date;
        private Label country;
        private TextBox txtCountryFilter;
        private DateTimePicker dtpDateFilter;
        private Button btnExportExcel;
        private SaveFileDialog excelSaveDialog;
        private Button btnResetFilters;
        private Button btnExportXml;
        private SaveFileDialog xmlSaveDialog;
        private Label lblActiveFilters;
    }
}
