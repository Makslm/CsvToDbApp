namespace CsvToDbApp
{
    partial class Form1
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
            btnLoadCsv = new Button();
            dataGridView1 = new DataGridView();
            openFileDialog1 = new OpenFileDialog();
            City = new Label();
            LastName = new Label();
            txtCity = new TextBox();
            txtLastName = new TextBox();
            btnSearch = new Button();
            firstName = new Label();
            surName = new Label();
            txtSurName = new TextBox();
            txtFirstName = new TextBox();
            date = new Label();
            country = new Label();
            txtCountry = new TextBox();
            dtpDate = new DateTimePicker();
            btnExportExcel = new Button();
            saveFileDialog1 = new SaveFileDialog();
            btnResetFilters = new Button();
            btnExportXml = new Button();
            saveFileDialogXml = new SaveFileDialog();
            lblActiveFilters = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnLoadCsv
            // 
            btnLoadCsv.Location = new Point(173, 5);
            btnLoadCsv.Name = "btnLoadCsv";
            btnLoadCsv.Size = new Size(111, 23);
            btnLoadCsv.TabIndex = 0;
            btnLoadCsv.Text = "Загрузить CSV";
            btnLoadCsv.UseVisualStyleBackColor = true;
            btnLoadCsv.Click += btnLoadCsv_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(139, 37);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(535, 253);
            dataGridView1.TabIndex = 1;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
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
            // txtCity
            // 
            txtCity.Location = new Point(375, 373);
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(100, 23);
            txtCity.TabIndex = 4;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(375, 317);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(100, 23);
            txtLastName.TabIndex = 5;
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
            // txtSurName
            // 
            txtSurName.Location = new Point(554, 317);
            txtSurName.Margin = new Padding(2);
            txtSurName.Name = "txtSurName";
            txtSurName.Size = new Size(106, 23);
            txtSurName.TabIndex = 9;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(139, 317);
            txtFirstName.Margin = new Padding(2);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(106, 23);
            txtFirstName.TabIndex = 10;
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
            // txtCountry
            // 
            txtCountry.Location = new Point(554, 375);
            txtCountry.Margin = new Padding(2);
            txtCountry.Name = "txtCountry";
            txtCountry.Size = new Size(106, 23);
            txtCountry.TabIndex = 13;
            // 
            // dtpDate
            // 
            dtpDate.Checked = false;
            dtpDate.Location = new Point(139, 372);
            dtpDate.Margin = new Padding(2);
            dtpDate.Name = "dtpDate";
            dtpDate.ShowCheckBox = true;
            dtpDate.Size = new Size(211, 23);
            dtpDate.TabIndex = 14;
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
            lblActiveFilters.Location = new Point(691, 116);
            lblActiveFilters.Name = "lblActiveFilters";
            lblActiveFilters.Size = new Size(97, 15);
            lblActiveFilters.TabIndex = 18;
            lblActiveFilters.Text = "No filters applied";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 517);
            Controls.Add(lblActiveFilters);
            Controls.Add(btnExportXml);
            Controls.Add(btnResetFilters);
            Controls.Add(btnExportExcel);
            Controls.Add(dtpDate);
            Controls.Add(txtCountry);
            Controls.Add(country);
            Controls.Add(date);
            Controls.Add(txtFirstName);
            Controls.Add(txtSurName);
            Controls.Add(surName);
            Controls.Add(firstName);
            Controls.Add(btnSearch);
            Controls.Add(txtLastName);
            Controls.Add(txtCity);
            Controls.Add(LastName);
            Controls.Add(City);
            Controls.Add(dataGridView1);
            Controls.Add(btnLoadCsv);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLoadCsv;
        private DataGridView dataGridView1;
        private OpenFileDialog openFileDialog1;
        private Label City;
        private Label LastName;
        private TextBox txtCity;
        private TextBox txtLastName;
        private Button btnSearch;
        private Label firstName;
        private Label surName;
        private TextBox txtSurName;
        private TextBox txtFirstName;
        private Label date;
        private Label country;
        private TextBox txtCountry;
        private DateTimePicker dtpDate;
        private Button btnExportExcel;
        private SaveFileDialog saveFileDialog1;
        private Button btnResetFilters;
        private Button btnExportXml;
        private SaveFileDialog saveFileDialogXml;
        private Label lblActiveFilters;
    }
}
