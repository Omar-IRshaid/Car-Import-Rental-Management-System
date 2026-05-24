using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class RentalAgentForm : Form
    {
        public Context ctx;
        public RentalAgentForm(Context ctx)
        {
            this.ctx = ctx;
            InitializeComponent();
            LoadRentalAgentsToListBox();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            RentalAgent r = new RentalAgent()
            {
                Fname = richTextBox1.Text,
                Lname = richTextBox2.Text,
                username = richTextBox3.Text
            ,
                Password = richTextBox4.Text,
                Address = richTextBox5.Text,
                Salary = decimal.Parse(richTextBox6.Text)
            };

            ctx.RentalAgents.Add(r);
            ctx.SaveChanges();

            MessageBox.Show("RentalAgent added successfully");
            ClearAllRichTextBoxes();
            LoadRentalAgentsToListBox();
        }

        private void ClearAllRichTextBoxes()
        {
            richTextBox1.Text = null;
            richTextBox2.Text = null;
            richTextBox3.Text = null;
            richTextBox4.Text = null;
            richTextBox5.Text = null;
            richTextBox6.Text = null;
            richTextBox7.Text = null;
        }

        private void LoadRentalAgentsToListBox()
        {
            listBox1.Items.Clear();

            var rentalAgents = ctx.RentalAgents
            .Select(ra => new
            {
                Id = ra.Id,
                FullName = ra.Fname + " " + ra.Lname,
                Status = ra.Status
            })
            .ToList();


            foreach (var agent in rentalAgents)
            {
                string statusText = agent.Status == RentalAgentStatus.Activated ? "Activated" : "Deactivated";
                listBox1.Items.Add("ID = " + agent.Id + " : " + agent.FullName + ", status = " + statusText);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            ClearAllRichTextBoxes();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (richTextBox7.Text == null)
            {
                MessageBox.Show("Select enter an id to Edit.");
            }
            else
            {
                var id = int.Parse(richTextBox7.Text);

                var rentalAgent = ctx.RentalAgents.Find(id);

                if (rentalAgent == null)
                {
                    MessageBox.Show("Rental Agent not found.");
                }
                else
                {
                    rentalAgent.Fname = richTextBox1.Text;
                    rentalAgent.Lname = richTextBox2.Text;
                    rentalAgent.username = richTextBox3.Text;
                    rentalAgent.Password = richTextBox4.Text;
                    rentalAgent.Address = richTextBox5.Text;
                    rentalAgent.Salary = decimal.Parse(richTextBox6.Text);
                    ctx.SaveChanges();
                    MessageBox.Show("Rental Agent updated successfully.");
                    ClearAllRichTextBoxes();
                    LoadRentalAgentsToListBox();
                }

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (richTextBox7.Text == null)
            {
                MessageBox.Show("Select enter an id to Activate.");
            }
            else
            {
                var id = int.Parse(richTextBox7.Text);


                var rentalAgent = ctx.RentalAgents
                    .FirstOrDefault(ra => ra.Id == id);

                if (rentalAgent == null)
                {
                    MessageBox.Show("Rental Agent not found.");
                }
                else
                {
                    rentalAgent.Status = RentalAgentStatus.Activated;
                    ctx.SaveChanges();
                    MessageBox.Show("Rental Agent activated successfully.");
                    ClearAllRichTextBoxes();
                    LoadRentalAgentsToListBox();
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

            if (richTextBox7.Text == null)
            {
                MessageBox.Show("Select enter an id to Deactivate.");
            }
            else
            {
                var id = int.Parse(richTextBox7.Text);

                var rentalAgent = ctx.RentalAgents.Find(id);

                if (rentalAgent == null)
                {
                    MessageBox.Show("Rental Agent not found.");
                }
                else
                {
                    rentalAgent.Status = RentalAgentStatus.Deactivated;
                    ctx.SaveChanges();
                    MessageBox.Show("Rental Agent deactivated successfully.");
                    ClearAllRichTextBoxes();
                    LoadRentalAgentsToListBox();
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (richTextBox7.Text == "")
            {
                MessageBox.Show("Select enter an id to Fill Agent Data.");
            }
            else
            {
                int id = int.Parse(richTextBox7.Text);

                var rentalAgent = ctx.RentalAgents.Find(id);

                if (rentalAgent == null)
                {
                    MessageBox.Show("Rental Agent not found.");
                }
                else
                {
                    richTextBox1.Text = rentalAgent.Fname;
                    richTextBox2.Text = rentalAgent.Lname;
                    richTextBox3.Text = rentalAgent.username;
                    richTextBox4.Text = rentalAgent.Password;
                    richTextBox5.Text = rentalAgent.Address;
                    richTextBox6.Text = rentalAgent.Salary.ToString();
                }
            }
        }

        private void supplierManagmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SupplierManagment f = new SupplierManagment(ctx);
            f.Show();
            this.Hide();
        }

        private void carManagmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Car_Managment f = new Car_Managment(ctx);
            f.Show();
            this.Hide();
        }
    }
}
