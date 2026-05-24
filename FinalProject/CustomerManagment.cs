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
    public partial class CustomerManagment : Form
    {
        public Context ctx;
        public RentalAgent rentalAgent;
        public CustomerManagment(Context ctx, RentalAgent rentalAgent)
        {
            this.ctx = ctx;
            this.rentalAgent = rentalAgent;
            InitializeComponent();
            LoadCustomersToListBox();
        }

        private void CustomerManagment_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Customer c = new Customer()
            {
                FName = richTextBox1.Text,
                LName = richTextBox2.Text,
                LicenseNo = richTextBox3.Text,
                Address = richTextBox4.Text
            };

            ctx.Customers.Add(c);
            ctx.SaveChanges();

            MessageBox.Show("Customer added successfully");
            ClearAllRichTextBoxes();
            LoadCustomersToListBox();
        }
        private void ClearAllRichTextBoxes()
        {
            richTextBox1.Text = null;
            richTextBox2.Text = null;
            richTextBox3.Text = null;
            richTextBox4.Text = null;
            richTextBox7.Text = null;
        }
        private void LoadCustomersToListBox()
        {
            listBox1.Items.Clear();
            var customers = ctx.Customers.ToList();
            foreach (var customer in customers)
            {
                listBox1.Items.Add("ID = " + customer.Id + " Full Name: " + customer.FName + " " + customer.LName);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ClearAllRichTextBoxes();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (richTextBox7.Text == "")
            {
                MessageBox.Show("Select enter an id to Fill Customer Data.");
            }
            else
            {
                int id = int.Parse(richTextBox7.Text);

                var customer = ctx.Customers.Find(id);

                if (customer == null)
                {
                    MessageBox.Show("Customer not found.");
                }
                else
                {
                    richTextBox1.Text = customer.FName;
                    richTextBox2.Text = customer.LName;
                    richTextBox3.Text = customer.LicenseNo;
                    richTextBox4.Text = customer.Address;

                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (richTextBox7.Text == null)
            {
                MessageBox.Show("Select enter an id to Update.");
            }
            else
            {
                var id = int.Parse(richTextBox7.Text);

                var customer = ctx.Customers.Find(id);

                if (customer == null)
                {
                    MessageBox.Show("Customer not found.");
                }
                else
                {
                    customer.FName = richTextBox1.Text;
                    customer.LName = richTextBox2.Text;
                    customer.LicenseNo = richTextBox3.Text;
                    customer.Address = richTextBox4.Text;
                    ctx.SaveChanges();
                    MessageBox.Show("Customer updated successfully.");
                    ClearAllRichTextBoxes();
                    LoadCustomersToListBox();
                }

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (richTextBox7.Text == null)
            {
                MessageBox.Show("Select enter an name to Search.");
            }
            else
            {
                listBox2.Items.Clear();
                var name = richTextBox7.Text;
                var customers = ctx.Customers.Where(c => c.FName == name).ToList();

                foreach (var customer in customers)
                {
                    listBox2.Items.Add("ID = " + customer.Id + " Full Name: " + customer.FName + " " + customer.LName);
                }

            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (richTextBox7.Text == null)
            {
                MessageBox.Show("Please enter an license number to Search.");
            }
            else
            {
                listBox2.Items.Clear();
                var licenseNo = richTextBox7.Text;
                var customers = ctx.Customers.Where(c => c.LicenseNo == licenseNo).ToList();

                foreach (var customer in customers)
                {
                    listBox2.Items.Add("ID = " + customer.Id + " Full Name: " + customer.FName + " " + customer.LName + " License No: " + customer.LicenseNo);
                }

            }
        }

        private void carsAvailableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CarAvailability f = new CarAvailability(ctx , rentalAgent);
            f.Show();
            this.Hide();
        }

        private void contractsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ContractManagement f = new ContractManagement(ctx , rentalAgent);
            f.Show();
            this.Hide();
        }
    }
}
