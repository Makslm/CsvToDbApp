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
            txtCity = new Label();
            txtLastName = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            btnSearch = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnLoadCsv
            // 
            btnLoadCsv.Location = new Point(493, 73);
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
            dataGridView1.Location = new Point(203, 122);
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
            // txtCity
            // 
            txtCity.AutoSize = true;
            txtCity.Location = new Point(281, 575);
            txtCity.Margin = new Padding(4, 0, 4, 0);
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(42, 25);
            txtCity.TabIndex = 2;
            txtCity.Text = "City";
            // 
            // txtLastName
            // 
            txtLastName.AutoSize = true;
            txtLastName.Location = new Point(690, 575);
            txtLastName.Margin = new Padding(4, 0, 4, 0);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(90, 25);
            txtLastName.TabIndex = 3;
            txtLastName.Text = "LastName";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(281, 638);
            textBox1.Margin = new Padding(4, 5, 4, 5);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(141, 31);
            textBox1.TabIndex = 4;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(690, 638);
            textBox2.Margin = new Padding(4, 5, 4, 5);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(141, 31);
            textBox2.TabIndex = 5;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(979, 645);
            btnSearch.Margin = new Padding(4, 5, 4, 5);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(107, 38);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 750);
            Controls.Add(btnSearch);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(txtLastName);
            Controls.Add(txtCity);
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
        private Label txtCity;
        private Label txtLastName;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button btnSearch;
    }
}
