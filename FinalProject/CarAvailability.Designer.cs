namespace FinalProject
{
    partial class CarAvailability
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
            button6 = new Button();
            label7 = new Label();
            richTextBox7 = new RichTextBox();
            listBox1 = new ListBox();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            listBox2 = new ListBox();
            button1 = new Button();
            button5 = new Button();
            button7 = new Button();
            richTextBox1 = new RichTextBox();
            menuStrip1 = new MenuStrip();
            customersToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // button6
            // 
            button6.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button6.Location = new Point(390, 510);
            button6.Name = "button6";
            button6.Size = new Size(179, 53);
            button6.TabIndex = 53;
            button6.Text = "Fill Car's Data";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(299, 449);
            label7.Name = "label7";
            label7.Size = new Size(37, 32);
            label7.TabIndex = 52;
            label7.Text = "ID";
            // 
            // richTextBox7
            // 
            richTextBox7.Location = new Point(399, 439);
            richTextBox7.Name = "richTextBox7";
            richTextBox7.Size = new Size(655, 42);
            richTextBox7.TabIndex = 51;
            richTextBox7.Text = "";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(63, 42);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(447, 334);
            listBox1.TabIndex = 49;
            // 
            // button4
            // 
            button4.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.Location = new Point(849, 510);
            button4.Name = "button4";
            button4.Size = new Size(217, 53);
            button4.TabIndex = 48;
            button4.Text = "Mark As Rented";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.Location = new Point(607, 510);
            button3.Name = "button3";
            button3.Size = new Size(224, 53);
            button3.TabIndex = 47;
            button3.Text = "Mark As Available";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(59, 510);
            button2.Name = "button2";
            button2.Size = new Size(252, 53);
            button2.TabIndex = 46;
            button2.Text = "Show Available Car's";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // listBox2
            // 
            listBox2.FormattingEnabled = true;
            listBox2.Location = new Point(607, 42);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(447, 334);
            listBox2.TabIndex = 54;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(242, 672);
            button1.Name = "button1";
            button1.Size = new Size(252, 53);
            button1.TabIndex = 55;
            button1.Text = "Search By Brand";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button5
            // 
            button5.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button5.Location = new Point(543, 672);
            button5.Name = "button5";
            button5.Size = new Size(252, 53);
            button5.TabIndex = 56;
            button5.Text = "Search By Model";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button7
            // 
            button7.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button7.Location = new Point(849, 672);
            button7.Name = "button7";
            button7.Size = new Size(252, 53);
            button7.TabIndex = 57;
            button7.Text = "Search By Year";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(242, 606);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(859, 42);
            richTextBox1.TabIndex = 58;
            richTextBox1.Text = "";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { customersToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1129, 24);
            menuStrip1.TabIndex = 59;
            menuStrip1.Text = "menuStrip1";
            // 
            // customersToolStripMenuItem
            // 
            customersToolStripMenuItem.Name = "customersToolStripMenuItem";
            customersToolStripMenuItem.Size = new Size(79, 20);
            customersToolStripMenuItem.Text = "Customer's";
            customersToolStripMenuItem.Click += customersToolStripMenuItem_Click;
            // 
            // CarAvailability
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1129, 770);
            Controls.Add(richTextBox1);
            Controls.Add(button7);
            Controls.Add(button5);
            Controls.Add(button1);
            Controls.Add(listBox2);
            Controls.Add(button6);
            Controls.Add(label7);
            Controls.Add(richTextBox7);
            Controls.Add(listBox1);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "CarAvailability";
            Text = "CarAvailability";
            Load += CarAvailability_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button6;
        private Label label7;
        private RichTextBox richTextBox7;
        private ListBox listBox1;
        private Button button4;
        private Button button3;
        private Button button2;
        private ListBox listBox2;
        private Button button1;
        private Button button5;
        private Button button7;
        private RichTextBox richTextBox1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem customersToolStripMenuItem;
    }
}