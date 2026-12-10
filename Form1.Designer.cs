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
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnLoadCsv
            // 
            btnLoadCsv.Location = new Point(293, 14);
            btnLoadCsv.Margin = new Padding(4, 5, 4, 5);
            btnLoadCsv.Name = "btnLoadCsv";
            btnLoadCsv.Size = new Size(159, 38);
            btnLoadCsv.TabIndex = 0;
            btnLoadCsv.Text = "Загрузить CSV";
            btnLoadCsv.UseVisualStyleBackColor = true;
            btnLoadCsv.Click += btnLoadCsv_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(198, 62);
            dataGridView1.Margin = new Padding(4, 5, 4, 5);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(764, 422);
            dataGridView1.TabIndex = 1;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // City
            // 
            City.AutoSize = true;
            City.Location = new Point(536, 592);
            City.Margin = new Padding(4, 0, 4, 0);
            City.Name = "City";
            City.Size = new Size(42, 25);
            City.TabIndex = 2;
            City.Text = "City";
            // 
            // LastName
            // 
            LastName.AutoSize = true;
            LastName.Location = new Point(536, 498);
            LastName.Margin = new Padding(4, 0, 4, 0);
            LastName.Name = "LastName";
            LastName.Size = new Size(90, 25);
            LastName.TabIndex = 3;
            LastName.Text = "LastName";
            // 
            // txtCity
            // 
            txtCity.Location = new Point(536, 622);
            txtCity.Margin = new Padding(4, 5, 4, 5);
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(141, 31);
            txtCity.TabIndex = 4;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(536, 528);
            txtLastName.Margin = new Padding(4, 5, 4, 5);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(141, 31);
            txtLastName.TabIndex = 5;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(996, 358);
            btnSearch.Margin = new Padding(4, 5, 4, 5);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(107, 38);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // firstName
            // 
            firstName.AutoSize = true;
            firstName.Location = new Point(198, 498);
            firstName.Name = "firstName";
            firstName.Size = new Size(92, 25);
            firstName.TabIndex = 7;
            firstName.Text = "FirstName";
            // 
            // surName
            // 
            surName.AutoSize = true;
            surName.Location = new Point(855, 498);
            surName.Name = "surName";
            surName.Size = new Size(85, 25);
            surName.TabIndex = 8;
            surName.Text = "SurName";
            // 
            // txtSurName
            // 
            txtSurName.Location = new Point(855, 528);
            txtSurName.Name = "txtSurName";
            txtSurName.Size = new Size(150, 31);
            txtSurName.TabIndex = 9;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(198, 528);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(150, 31);
            txtFirstName.TabIndex = 10;
            // 
            // date
            // 
            date.AutoSize = true;
            date.Location = new Point(198, 592);
            date.Name = "date";
            date.Size = new Size(49, 25);
            date.TabIndex = 11;
            date.Text = "Date";
            // 
            // country
            // 
            country.AutoSize = true;
            country.Location = new Point(855, 592);
            country.Name = "country";
            country.Size = new Size(75, 25);
            country.TabIndex = 12;
            country.Text = "Country";
            // 
            // txtCountry
            // 
            txtCountry.Location = new Point(855, 622);
            txtCountry.Name = "txtCountry";
            txtCountry.Size = new Size(150, 31);
            txtCountry.TabIndex = 13;
            // 
            // dtpDate
            // 
            dtpDate.Location = new Point(198, 620);
            dtpDate.Name = "dtpDate";
            dtpDate.ShowCheckBox = true;
            dtpDate.Size = new Size(300, 31);
            dtpDate.TabIndex = 14;
            // 
            // btnExportExcel
            // 
            btnExportExcel.Location = new Point(737, 18);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(134, 34);
            btnExportExcel.TabIndex = 15;
            btnExportExcel.Text = "Export Excel";
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 750);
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
            Margin = new Padding(4, 5, 4, 5);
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
    }
}
