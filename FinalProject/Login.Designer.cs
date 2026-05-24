namespace FinalProject
{
    partial class Login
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
            richTextBox2 = new RichTextBox();
            richTextBox1 = new RichTextBox();
            label4 = new Label();
            label3 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // richTextBox2
            // 
            richTextBox2.Location = new Point(389, 217);
            richTextBox2.Name = "richTextBox2";
            richTextBox2.Size = new Size(158, 42);
            richTextBox2.TabIndex = 61;
            richTextBox2.Text = "";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(389, 150);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(158, 42);
            richTextBox1.TabIndex = 60;
            richTextBox1.Text = "";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(612, 158);
            label4.Name = "label4";
            label4.Size = new Size(121, 32);
            label4.TabIndex = 59;
            label4.Text = "Username";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(612, 225);
            label3.Name = "label3";
            label3.Size = new Size(111, 32);
            label3.TabIndex = 58;
            label3.Text = "Password";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(454, 329);
            button1.Name = "button1";
            button1.Size = new Size(173, 53);
            button1.TabIndex = 62;
            button1.Text = "Login";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1115, 623);
            Controls.Add(button1);
            Controls.Add(richTextBox2);
            Controls.Add(richTextBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Name = "Login";
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox richTextBox2;
        private RichTextBox richTextBox1;
        private Label label4;
        private Label label3;
        private Button button1;
    }
}