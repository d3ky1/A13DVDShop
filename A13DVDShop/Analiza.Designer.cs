namespace A13DVDShop
{
    partial class Analiza
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            button2 = new Button();
            pieChart1 = new LiveCharts.WinForms.PieChart();
            dataGridView2 = new DataGridView();
            Nazivproducentskekuce = new DataGridViewTextBoxColumn();
            BrojFIlmova = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(54, 352);
            button1.Name = "button1";
            button1.Size = new Size(98, 56);
            button1.TabIndex = 1;
            button1.Text = "Prikaži";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(230, 352);
            button2.Name = "button2";
            button2.Size = new Size(98, 56);
            button2.TabIndex = 1;
            button2.Text = "Izađi";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // pieChart1
            // 
            pieChart1.Location = new Point(421, 12);
            pieChart1.Name = "pieChart1";
            pieChart1.Size = new Size(367, 308);
            pieChart1.TabIndex = 2;
            pieChart1.Text = "pieChart1";
            // 
            // dataGridView2
            // 
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToDeleteRows = false;
            dataGridView2.AllowUserToResizeColumns = false;
            dataGridView2.AllowUserToResizeRows = false;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { Nazivproducentskekuce, BrojFIlmova });
            dataGridView2.Location = new Point(12, 12);
            dataGridView2.MultiSelect = false;
            dataGridView2.Name = "dataGridView2";
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.Size = new Size(353, 308);
            dataGridView2.TabIndex = 3;
            // 
            // Nazivproducentskekuce
            // 
            Nazivproducentskekuce.HeaderText = "Producent";
            Nazivproducentskekuce.Name = "Nazivproducentskekuce";
            Nazivproducentskekuce.ReadOnly = true;
            // 
            // BrojFIlmova
            // 
            BrojFIlmova.HeaderText = "BrojFilmova";
            BrojFIlmova.Name = "BrojFIlmova";
            BrojFIlmova.ReadOnly = true;
            // 
            // Analiza
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView2);
            Controls.Add(pieChart1);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Analiza";
            Text = "Analiza";
            Load += Analiza_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button button1;
        private Button button2;
        private LiveCharts.WinForms.PieChart pieChart1;
        private DataGridView dataGridView2;
        private DataGridViewTextBoxColumn Nazivproducentskekuce;
        private DataGridViewTextBoxColumn BrojFIlmova;
    }
}