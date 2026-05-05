namespace project01
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TextBox txtRate;
        private System.Windows.Forms.Button btnWatch;
        private System.Windows.Forms.Button btnRate;
        private System.Windows.Forms.ListBox listBox1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            comboBox1 = new ComboBox();
            txtRate = new TextBox();
            btnWatch = new Button();
            btnRate = new Button();
            listBox1 = new ListBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(50, 50);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(200, 23);
            comboBox1.TabIndex = 0;
            // 
            // txtRate
            // 
            txtRate.Location = new Point(50, 107);
            txtRate.Name = "txtRate";
            txtRate.Size = new Size(200, 23);
            txtRate.TabIndex = 1;
            // 
            // btnWatch
            // 
            btnWatch.BackColor = Color.FromArgb(0, 192, 192);
            btnWatch.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnWatch.ForeColor = SystemColors.ButtonHighlight;
            btnWatch.Location = new Point(280, 50);
            btnWatch.Name = "btnWatch";
            btnWatch.Size = new Size(100, 30);
            btnWatch.TabIndex = 2;
            btnWatch.Text = "Watch";
            btnWatch.UseVisualStyleBackColor = false;
            // 
            // btnRate
            // 
            btnRate.BackColor = Color.FromArgb(0, 192, 192);
            btnRate.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRate.ForeColor = SystemColors.ButtonHighlight;
            btnRate.Location = new Point(280, 90);
            btnRate.Name = "btnRate";
            btnRate.Size = new Size(100, 30);
            btnRate.TabIndex = 3;
            btnRate.Text = "Rate";
            btnRate.UseVisualStyleBackColor = false;
            // 
            // listBox1
            // 
            listBox1.BackColor = Color.Teal;
            listBox1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            listBox1.ForeColor = Color.WhiteSmoke;
            listBox1.ItemHeight = 17;
            listBox1.Location = new Point(50, 150);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(330, 191);
            listBox1.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe Script", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(41, 76);
            label1.Name = "label1";
            label1.Size = new Size(218, 25);
            label1.TabIndex = 5;
            label1.Text = "Rate the movie out of 10:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe Script", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(50, 24);
            label2.Name = "label2";
            label2.Size = new Size(122, 25);
            label2.TabIndex = 6;
            label2.Text = "Select Movie :";
            // 
            // Form1
            // 
            BackColor = Color.PaleTurquoise;
            ClientSize = new Size(450, 400);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(comboBox1);
            Controls.Add(txtRate);
            Controls.Add(btnWatch);
            Controls.Add(btnRate);
            Controls.Add(listBox1);
            Name = "Form1";
            Text = "Movie App";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label label1;
        private Label label2;
    }
}