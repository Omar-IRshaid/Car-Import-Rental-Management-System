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
    public partial class CarAvailability : Form
    {
        public Context ctx;
        public RentalAgent rentalAgent;
        public CarAvailability(Context ctx, RentalAgent rentalAgent)
        {
            this.ctx = ctx;
            this.rentalAgent = rentalAgent;
            InitializeComponent();
            LoadCarsToListBox();
        }

        private void CarAvailability_Load(object sender, EventArgs e)
        {

        }

        private void LoadCarsToListBox()
        {
            listBox1.Items.Clear();
            var cars = ctx.Cars.ToList();
            foreach (var car in cars)
            {
                listBox1.Items.Add("ID = " + car.Id + " Model: " + car.Model + ", Brand: " + car.Brand + ", Production Year: " + car.ProdYear + ", Status: " + car.Status);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            var cars = ctx.Cars.Where(c => c.Status == CarStatus.Available).ToList();
            foreach (var car in cars)
            {
                listBox1.Items.Add("ID = " + car.Id + " Model: " + car.Model + ", Brand: " + car.Brand + ", Production Year: " + car.ProdYear + ", Status: " + car.Status);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (richTextBox7.Text == null)
            {
                MessageBox.Show("Please enter an id");
            }
            else
            {
                var id = int.Parse(richTextBox7.Text);

                var car = ctx.Cars.Where(c => c.Id == id).FirstOrDefault();

                if (car == null)
                {
                    MessageBox.Show("Car not found.");
                }
                else
                {
                    car.Status = CarStatus.Available;
                    ctx.SaveChanges();
                    MessageBox.Show("Car is Available now.");
                    ClearAllRichTextBoxes();
                    LoadCarsToListBox();
                }
            }
        }
        private void ClearAllRichTextBoxes()
        {
            richTextBox7.Text = null;
            listBox2.Items.Clear();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (richTextBox7.Text == null)
            {
                MessageBox.Show("Please enter an id");
            }
            else
            {
                var id = int.Parse(richTextBox7.Text);

                var car = ctx.Cars.Where(c => c.Id == id).FirstOrDefault();

                if (car == null)
                {
                    MessageBox.Show("Car not found.");
                }
                else
                {
                    car.Status = CarStatus.Rented;
                    ctx.SaveChanges();
                    MessageBox.Show("Car is Rented now.");
                    ClearAllRichTextBoxes();
                    LoadCarsToListBox();
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == null)
            {
                MessageBox.Show("Please enter an model to Search.");
            }
            else
            {
                listBox2.Items.Clear();
                var model = richTextBox1.Text;
                var cars = ctx.Cars.Where(c => c.Model == model).ToList();

                foreach (var car in cars)
                {
                    listBox2.Items.Add("ID = " + car.Id + " : " + car.Model + ", cost per day = " + car.CostPerDay + ", prodYear = " + car.ProdYear + ", status = " + car.Status);
                }

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == null)
            {
                MessageBox.Show("Please enter an brand to Search.");
            }
            else
            {
                listBox2.Items.Clear();
                var brand = richTextBox1.Text;
                var cars = ctx.Cars.Where(c => c.Brand == brand).ToList();

                foreach (var car in cars)
                {
                    listBox2.Items.Add("ID = " + car.Id + " : " + car.Model + ", cost per day = " + car.CostPerDay + ", prodYear = " + car.ProdYear + ", status = " + car.Status);
                }

            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == null)
            {
                MessageBox.Show("Please enter an production year to Search.");
            }
            else
            {
                listBox2.Items.Clear();
                var prodYear = int.Parse(richTextBox1.Text);
                var cars = ctx.Cars.Where(c => c.ProdYear == prodYear).ToList();

                foreach (var car in cars)
                {
                    listBox2.Items.Add("ID = " + car.Id + " : " + car.Model + ", cost per day = " + car.CostPerDay + ", prodYear = " + car.ProdYear + ", status = " + car.Status);
                }

            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            LoadCarsToListBox();
        }

        private void customersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CustomerManagment f = new CustomerManagment(ctx, rentalAgent);
            f.Show();
            this.Hide();
        }
    }
}
