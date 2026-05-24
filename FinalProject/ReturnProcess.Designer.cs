namespace FinalProject
{
    partial class ReturnProcess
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
            dateTimePicker1 = new DateTimePicker();
            listBox1 = new ListBox();
            button1 = new Button();
            richTextBox2 = new RichTextBox();
            richTextBox1 = new RichTextBox();
            label4 = new Label();
            label3 = new Label();
            label1 = new Label();
            label5 = new Label();
            radioButton1 = new RadioButton();
            menuStrip1 = new MenuStrip();
            contractsToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(26, 66);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 60;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(449, 80);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(625, 334);
            listBox1.TabIndex = 59;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(26, 338);
            button1.Name = "button1";
            button1.Size = new Size(173, 53);
            button1.TabIndex = 58;
            button1.Text = "Return Car";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // richTextBox2
            // 
            richTextBox2.Location = new Point(41, 206);
            richTextBox2.Name = "richTextBox2";
            richTextBox2.Size = new Size(158, 42);
            richTextBox2.TabIndex = 57;
            richTextBox2.Text = "";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(41, 139);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(158, 42);
            richTextBox1.TabIndex = 56;
            richTextBox1.Text = "";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(264, 147);
            label4.Name = "label4";
            label4.Size = new Size(131, 32);
            label4.TabIndex = 55;
            label4.Text = "Contract Id";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(264, 214);
            label3.Name = "label3";
            label3.Size = new Size(108, 32);
            label3.TabIndex = 54;
            label3.Text = "Extra KM";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(232, 66);
            label1.Name = "label1";
            label1.Size = new Size(214, 32);
            label1.TabIndex = 52;
            label1.Text = "Actual Return Date";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(672, 21);
            label5.Name = "label5";
            label5.Size = new Size(168, 32);
            label5.TabIndex = 62;
            label5.Text = "Active Rental's";
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radioButton1.Location = new Point(41, 275);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(121, 34);
            radioButton1.TabIndex = 63;
            radioButton1.TabStop = true;
            radioButton1.Text = "Damaged";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { contractsToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1107, 24);
            menuStrip1.TabIndex = 64;
            menuStrip1.Text = "menuStrip1";
            // 
            // contractsToolStripMenuItem
            // 
            contractsToolStripMenuItem.Name = "contractsToolStripMenuItem";
            contractsToolStripMenuItem.Size = new Size(73, 20);
            contractsToolStripMenuItem.Text = "Contract's";
            contractsToolStripMenuItem.Click += contractsToolStripMenuItem_Click;
            // 
            // ReturnProcess
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1107, 627);
            Controls.Add(radioButton1);
            Controls.Add(label5);
            Controls.Add(dateTimePicker1);
            Controls.Add(listBox1);
            Controls.Add(button1);
            Controls.Add(richTextBox2);
            Controls.Add(richTextBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "ReturnProcess";
            Text = "ReturnProcess";
            Load += ReturnProcess_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DateTimePicker dateTimePicker1;
        private ListBox listBox1;
        private Button button1;
        private RichTextBox richTextBox2;
        private RichTextBox richTextBox1;
        private Label label4;
        private Label label3;
        private Label label1;
        private Label label5;
        private RadioButton radioButton1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem contractsToolStripMenuItem;
    }
}