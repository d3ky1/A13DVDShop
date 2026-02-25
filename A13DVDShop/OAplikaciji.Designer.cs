namespace A13DVDShop
{
    partial class OAplikaciji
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(22, 49);
            label1.Name = "label1";
            label1.Size = new Size(552, 19);
            label1.TabIndex = 0;
            label1.Text = "Pri pokretanju aplikacije, prikazuju se podaci iz databaze u formular o svim producentima.";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(22, 85);
            label2.Name = "label2";
            label2.Size = new Size(653, 19);
            label2.TabIndex = 0;
            label2.Text = "Klikom na bilo koji red iz formulara ti podaci se prenose u unosna polja za daljnji rad sa tim informacijama.";
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(22, 119);
            label3.Name = "label3";
            label3.Size = new Size(666, 45);
            label3.TabIndex = 0;
            label3.Text = "Klikom na dugme Izmeni, menjaju se stari podaci sa novim unetim podacima iz unosnih polja i ažurira se formular sa novim podacima.";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(22, 181);
            label4.Name = "label4";
            label4.Size = new Size(452, 19);
            label4.TabIndex = 0;
            label4.Text = "Klikom na dugme Analiza, grafički se prikažu informacije o producentima.";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.Location = new Point(22, 222);
            label5.Name = "label5";
            label5.Size = new Size(394, 19);
            label5.TabIndex = 0;
            label5.Text = "Klikom na dugme O Aplikaciji, prikažu se informacije o aplikaciji.";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.Location = new Point(22, 269);
            label6.Name = "label6";
            label6.Size = new Size(255, 19);
            label6.TabIndex = 0;
            label6.Text = "Klikom na dugme Izlaz, aplikacija se gasi.";
            // 
            // button1
            // 
            button1.Location = new Point(22, 364);
            button1.Name = "button1";
            button1.Size = new Size(118, 42);
            button1.TabIndex = 1;
            button1.Text = "Izađi";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // OAplikaciji
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label1);
            Name = "OAplikaciji";
            Text = "O Aplikaciji";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button button1;
    }
}