using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace FinalProject
{
    public partial class ReturnProcess : Form
    {
        public Context ctx;
        public RentalAgent rentalAgent;
        public ReturnProcess(Context ctx, RentalAgent rentalAgent)
        {
            this.ctx = ctx;
            this.rentalAgent = rentalAgent;
            InitializeComponent();
            LoadContractsToListBox();
        }

        private void ReturnProcess_Load(object sender, EventArgs e)
        {

        }

        private void LoadContractsToListBox()
        {
            listBox1.Items.Clear();
            var contracts = ctx.Contracts.Include(c => c.Customer).Include(c => c.Car).Include(c => c.RentalAgent).Where(c => c.ActualReturnDate == null && c.RentalAgent.Id == rentalAgent.Id).ToList();
            foreach (var contract in contracts)
            {
                listBox1.Items.Add("ID = " + contract.Id + " customer name: " + contract.Customer.FName + " " + ", car model: " + contract.Car.Model);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int contractId = int.Parse(richTextBox1.Text);
            var contract = ctx.Contracts.Include(c => c.Car).Where(c => c.Id == contractId).FirstOrDefault();
            if (contract == null)
            {
                MessageBox.Show("Contract not found.");
            }
            else
            {
                contract.ActualReturnDate = DateTime.Parse(dateTimePicker1.Text);
                int lateDays = (contract.ActualReturnDate.Value - contract.EndDate).Days;

                contract.Cost = lateDays * contract.Car.CostPerDay;
                if (lateDays > 0)
                {
                    var extraFee = new ExtraFee()
                    {
                        Type = "Delay",
                        Cost = 50,
                        Contract = contract
                    };
                    ctx.ExtraFees.Add(extraFee);
                    contract.ExtraFees.Add(extraFee);
                }

                if (radioButton1.Checked)
                {
                    var extraFee = new ExtraFee()
                    {
                        Type = "Damage",
                        Cost = 1000,
                        Contract = contract
                    };
                    ctx.ExtraFees.Add(extraFee);
                    contract.ExtraFees.Add(extraFee);
                }

                if (richTextBox2.Text != "")
                {
                    var extraFee = new ExtraFee()
                    {
                        Type = "Extra KM",
                        Cost = int.Parse(richTextBox2.Text) * 10,
                        Contract = contract
                    };
                    ctx.ExtraFees.Add(extraFee);
                    contract.ExtraFees.Add(extraFee);
                }

                contract.Cost += contract.ExtraFees.Sum(e => e.Cost);


                contract.Car.Status = CarStatus.Available;
                ctx.SaveChanges();
                MessageBox.Show("Car returned successfully.");
                MessageBox.Show("Total cost: " + contract.Cost);
                MessageBox.Show("Extra fees: " + contract.ExtraFees.Sum(e => e.Cost));
                LoadContractsToListBox();
            }
        }

        private void contractsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ContractManagement f = new ContractManagement(ctx, rentalAgent);
            f.Show();
            this.Hide();
        }
    }
}
