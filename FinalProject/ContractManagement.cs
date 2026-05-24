using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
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
    public partial class ContractManagement : Form
    {
        public Context ctx;
        public RentalAgent rentalAgent;
        public ContractManagement(Context ctx, RentalAgent rentalAgent)
        {
            this.ctx = ctx;
            this.rentalAgent = rentalAgent;
            InitializeComponent();
            LoadContractsToListBox();
        }

        private void ContractManagement_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int customerId = int.Parse(richTextBox1.Text);
            int carId = int.Parse(richTextBox2.Text);
            var customer = ctx.Customers.Where(c => c.Id == customerId).FirstOrDefault();
            var car = ctx.Cars.Where(c => c.Id == carId).FirstOrDefault();



            if (customer == null || car == null || rentalAgent == null)
            {
                MessageBox.Show("Customer or car or rental agent not found.");
            }
            else
            {
                Contract c = new Contract()
                {
                    StartDate = DateTime.Parse(dateTimePicker1.Text),
                    EndDate = DateTime.Parse(dateTimePicker2.Text),
                    Customer = customer,
                    Car = car,
                    RentalAgent = rentalAgent
                };
                ctx.Contracts.Add(c);
                car.Status = CarStatus.Rented;
                rentalAgent.Contracts.Add(c);
                customer.Contracts.Add(c);
                car.Contracts.Add(c);

                ctx.SaveChanges();
                MessageBox.Show("Contract added successfully");
                ClearAllRichTextBoxes();
                LoadContractsToListBox();
            }


        }

        private void LoadContractsToListBox()
        {
            listBox1.Items.Clear();
            var contracts = ctx.Contracts
                .Where(c => c.RentalAgent.Id == rentalAgent.Id)
                .Include(c => c.RentalAgent)
                .Include(c => c.Customer)
                .Include(c => c.Car)
                .ToList();

            foreach (var contract in contracts)
            {
                listBox1.Items.Add("ID = " + contract.Id + " customer name: " + contract.Customer.FName + " " + ", car model: " + contract.Car.Model + ", rental agent name: " + contract.RentalAgent.Fname);
            }
        }

        private void ClearAllRichTextBoxes()
        {
            richTextBox1.Text = null;
            richTextBox2.Text = null;
            dateTimePicker1.Text = null;
            dateTimePicker2.Text = null;
        }

        private void returnProcessToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReturnProcess f = new ReturnProcess(ctx, rentalAgent);
            f.Show();
            this.Hide();
        }

        private void customersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CustomerManagment f = new CustomerManagment(ctx, rentalAgent);
            f.Show();
            this.Hide();
        }
    }
}
