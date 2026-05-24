namespace FinalProject
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button3 = new Button();
            richTextBox2 = new RichTextBox();
            richTextBox1 = new RichTextBox();
            label4 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.Location = new Point(444, 392);
            button3.Name = "button3";
            button3.Size = new Size(173, 53);
            button3.TabIndex = 67;
            button3.Text = "Login";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // richTextBox2
            // 
            richTextBox2.Location = new Point(379, 280);
            richTextBox2.Name = "richTextBox2";
            richTextBox2.Size = new Size(158, 42);
            richTextBox2.TabIndex = 66;
            richTextBox2.Text = "";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(379, 213);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(158, 42);
            richTextBox1.TabIndex = 65;
            richTextBox1.Text = "";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(602, 221);
            label4.Name = "label4";
            label4.Size = new Size(121, 32);
            label4.TabIndex = 64;
            label4.Text = "Username";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(602, 288);
            label3.Name = "label3";
            label3.Size = new Size(111, 32);
            label3.TabIndex = 63;
            label3.Text = "Password";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1125, 636);
            Controls.Add(button3);
            Controls.Add(richTextBox2);
            Controls.Add(richTextBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button3;
        private RichTextBox richTextBox2;
        private RichTextBox richTextBox1;
        private Label label4;
        private Label label3;
    }
}
