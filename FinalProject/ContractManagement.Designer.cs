namespace FinalProject
{
    partial class ContractManagement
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
            listBox1 = new ListBox();
            button1 = new Button();
            richTextBox2 = new RichTextBox();
            richTextBox1 = new RichTextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            menuStrip1 = new MenuStrip();
            returnProcessToolStripMenuItem = new ToolStripMenuItem();
            customersToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(488, 63);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(625, 334);
            listBox1.TabIndex = 49;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(61, 344);
            button1.Name = "button1";
            button1.Size = new Size(173, 53);
            button1.TabIndex = 45;
            button1.Text = "Add Contract";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // richTextBox2
            // 
            richTextBox2.Location = new Point(76, 265);
            richTextBox2.Name = "richTextBox2";
            richTextBox2.Size = new Size(158, 42);
            richTextBox2.TabIndex = 40;
            richTextBox2.Text = "";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(76, 198);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(158, 42);
            richTextBox1.TabIndex = 39;
            richTextBox1.Text = "";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(299, 206);
            label4.Name = "label4";
            label4.Size = new Size(144, 32);
            label4.TabIndex = 36;
            label4.Text = "Customer Id";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(299, 273);
            label3.Name = "label3";
            label3.Size = new Size(76, 32);
            label3.TabIndex = 35;
            label3.Text = "Car Id";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(299, 138);
            label2.Name = "label2";
            label2.Size = new Size(111, 32);
            label2.TabIndex = 34;
            label2.Text = "End Date";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(299, 71);
            label1.Name = "label1";
            label1.Size = new Size(119, 32);
            label1.TabIndex = 33;
            label1.Text = "Start Date";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(61, 71);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 50;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(61, 130);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(200, 23);
            dateTimePicker2.TabIndex = 51;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { returnProcessToolStripMenuItem, customersToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1125, 24);
            menuStrip1.TabIndex = 52;
            menuStrip1.Text = "menuStrip1";
            // 
            // returnProcessToolStripMenuItem
            // 
            returnProcessToolStripMenuItem.Name = "returnProcessToolStripMenuItem";
            returnProcessToolStripMenuItem.Size = new Size(97, 20);
            returnProcessToolStripMenuItem.Text = "Return Process";
            returnProcessToolStripMenuItem.Click += returnProcessToolStripMenuItem_Click;
            // 
            // customersToolStripMenuItem
            // 
            customersToolStripMenuItem.Name = "customersToolStripMenuItem";
            customersToolStripMenuItem.Size = new Size(79, 20);
            customersToolStripMenuItem.Text = "Customer's";
            customersToolStripMenuItem.Click += customersToolStripMenuItem_Click;
            // 
            // ContractManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1125, 645);
            Controls.Add(dateTimePicker2);
            Controls.Add(dateTimePicker1);
            Controls.Add(listBox1);
            Controls.Add(button1);
            Controls.Add(richTextBox2);
            Controls.Add(richTextBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "ContractManagement";
            Text = "ContractManagement";
            Load += ContractManagement_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ListBox listBox1;
        private Button button1;
        private RichTextBox richTextBox2;
        private RichTextBox richTextBox1;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private DateTimePicker dateTimePicker1;
        private DateTimePicker dateTimePicker2;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem returnProcessToolStripMenuItem;
        private ToolStripMenuItem customersToolStripMenuItem;
    }
}