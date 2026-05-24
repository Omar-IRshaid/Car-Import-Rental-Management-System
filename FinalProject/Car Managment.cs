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
    public partial class Car_Managment : Form
    {
        public Context ctx;
        public Car_Managment(Context ctx)
        {
            this.ctx = ctx;
            InitializeComponent();
            LoadCarsToListBox();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int supplierId = int.Parse(richTextBox6.Text);
            var supplier = ctx.Suppliers.Where(s => s.Id == supplierId).FirstOrDefault();
            if (supplier == null)
            {
                MessageBox.Show("Supplier not found.");
            }
            else
            {
                Car c = new Car()
                {
                    Model = richTextBox1.Text,
                    Brand = richTextBox2.Text,
                    Color = richTextBox3.Text,
                    CostPerDay = double.Parse(richTextBox4.Text),
                    ProdYear = int.Parse(richTextBox5.Text),
                    Supplier = supplier
                };
                supplier.Cars.Add(c);
                ctx.Cars.Add(c);
                ctx.SaveChanges();

                MessageBox.Show("Car added successfully");
                ClearAllRichTextBoxes();
                LoadCarsToListBox();
            }

        }

        private void LoadCarsToListBox()
        {
            listBox1.Items.Clear();

            var cars = ctx.Cars
            .Select(c => new
            {
                Id = c.Id,
                Model = c.Model,
                CostPerDay = c.CostPerDay,
                ProdYear = c.ProdYear,
                Status = c.Status
            })
            .ToList();


            foreach (var car in cars)
            {
                string statusText = car.Status == CarStatus.Available ? "Available" : "Rented";
                listBox1.Items.Add("ID = " + car.Id + " : " + car.Model + ", cost per day = " + car.CostPerDay + ", prodYear = " + car.ProdYear + ", status = " + statusText);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ClearAllRichTextBoxes();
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

        private void button6_Click(object sender, EventArgs e)
        {
            if (richTextBox7.Text == null)
            {
                MessageBox.Show("Select enter an id to Fill Car Data.");
            }
            else
            {
                int id = int.Parse(richTextBox7.Text);

                var car = ctx.Cars.Include(c => c.Supplier).Where(c => c.Id == id).FirstOrDefault();

                if (car == null)
                {
                    MessageBox.Show("Car not found.");
                }
                else
                {
                    richTextBox1.Text = car.Model;
                    richTextBox2.Text = car.Brand;
                    richTextBox3.Text = car.Color;
                    richTextBox4.Text = car.CostPerDay.ToString();
                    richTextBox5.Text = car.ProdYear.ToString();
                    richTextBox6.Text = car.Supplier.Id.ToString();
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

                var car = ctx.Cars.Find(id);
                var supplier = ctx.Suppliers.Find(int.Parse(richTextBox6.Text));

                if (car == null)
                {
                    MessageBox.Show("Car not found.");
                }
                else
                {
                    if (supplier != null)
                    {
                        car.Model = richTextBox1.Text;
                        car.Brand = richTextBox2.Text;
                        car.Color = richTextBox3.Text;
                        car.CostPerDay = double.Parse(richTextBox4.Text);
                        car.ProdYear = int.Parse(richTextBox5.Text);
                        car.Supplier = supplier;
                        ctx.SaveChanges();
                        MessageBox.Show("Car updated successfully.");
                        ClearAllRichTextBoxes();
                        LoadCarsToListBox();
                    }
                    else
                    {
                        MessageBox.Show("Supplier not found.");
                    }
                }


            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (richTextBox7.Text == null)
            {
                MessageBox.Show("Select enter an id to Delete.");
            }
            else
            {
                var id = int.Parse(richTextBox7.Text);
                var car = ctx.Cars.Find(id);

                if (car == null)
                {
                    MessageBox.Show("Car not found.");
                }
                else
                {
                    ctx.Cars.Remove(car);
                    ctx.SaveChanges();
                    MessageBox.Show("Car deleted successfully.");
                    ClearAllRichTextBoxes();
                    LoadCarsToListBox();
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

            if (richTextBox7.Text == null)
            {
                MessageBox.Show("Select enter an model to Search.");
            }
            else
            {
                listBox2.Items.Clear();
                var model = richTextBox7.Text;
                var cars = ctx.Cars.Where(c => c.Model == model).ToList();

                foreach (var car in cars)
                {
                    listBox2.Items.Add("ID = " + car.Id + " : " + car.Model + ", cost per day = " + car.CostPerDay + ", prodYear = " + car.ProdYear + ", status = " + car.Status);
                }

            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            listBox2.Items.Clear();
            var cars = ctx.Cars.Where(c => c.Status == CarStatus.Available).ToList();

            foreach (var car in cars)
            {
                listBox2.Items.Add("ID = " + car.Id + " : " + car.Model + ", cost per day = " + car.CostPerDay + ", prodYear = " + car.ProdYear + ", status = " + car.Status);
            }


        }

        private void button8_Click(object sender, EventArgs e)
        {
            listBox2.Items.Clear();
            var cars = ctx.Cars.Where(c => c.Status == CarStatus.Rented).ToList();

            foreach (var car in cars)
            {
                listBox2.Items.Add("ID = " + car.Id + " : " + car.Model + ", cost per day = " + car.CostPerDay + ", prodYear = " + car.ProdYear + ", status = " + car.Status);
            }


        }

        private void Car_Managment_Load(object sender, EventArgs e)
        {

        }

        private void staffManagmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RentalAgentForm f = new RentalAgentForm(ctx);
            f.Show();
            this.Hide();
        }

        private void staffManagmentToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            SupplierManagment f = new SupplierManagment(ctx);
            f.Show();
            this.Hide();
        }
    }
}
