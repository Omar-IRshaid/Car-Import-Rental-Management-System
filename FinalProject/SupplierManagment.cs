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
    public partial class SupplierManagment : Form
    {
        public Context ctx;
        public SupplierManagment(Context ctx)
        {
            this.ctx = ctx;
            InitializeComponent();
            LoadSuppliersToListBox();
        }

        private void SupplierManagment_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Supplier r = new Supplier()
            {
                Name = richTextBox1.Text,
                Location = richTextBox2.Text,
                Email = richTextBox3.Text
            };

            ctx.Suppliers.Add(r);
            ctx.SaveChanges();

            MessageBox.Show("Supplier added successfully");
            ClearAllRichTextBoxes();
            LoadSuppliersToListBox();
        }

        private void ClearAllRichTextBoxes()
        {
            richTextBox1.Text = null;
            richTextBox2.Text = null;
            richTextBox3.Text = null;
            richTextBox7.Text = null;
        }

        private void LoadSuppliersToListBox()
        {
            listBox1.Items.Clear();
            var suppliers = ctx.Suppliers
            .Select(s => new
            {
                Id = s.Id,
                Name = s.Name,
            })
            .ToList();

            foreach (var supplier in suppliers)
            {
                listBox1.Items.Add("ID = " + supplier.Id + " : " + supplier.Name);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ClearAllRichTextBoxes();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (richTextBox7.Text == null)
            {
                MessageBox.Show("Select enter an id to Fill Supplier Data.");
            }
            else
            {
                int id = int.Parse(richTextBox7.Text);

                var supplier = ctx.Suppliers.Find(id);

                if (supplier == null)
                {
                    MessageBox.Show("Supplier not found.");
                }
                else
                {
                    richTextBox1.Text = supplier.Name;
                    richTextBox2.Text = supplier.Location;
                    richTextBox3.Text = supplier.Email;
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

                var supplier = ctx.Suppliers.Find(id);

                if (supplier == null)
                {
                    MessageBox.Show("Supplier not found.");
                }
                else
                {
                    supplier.Name = richTextBox1.Text;
                    supplier.Location = richTextBox2.Text;
                    supplier.Email = richTextBox3.Text;
                    ctx.SaveChanges();
                    MessageBox.Show("Supplier updated successfully.");
                    ClearAllRichTextBoxes();
                    LoadSuppliersToListBox();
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
                var supplier = ctx.Suppliers.Find(id);

                if (supplier == null)
                {
                    MessageBox.Show("Supplier not found.");
                }
                else
                {
                    ctx.Suppliers.Remove(supplier);
                    ctx.SaveChanges();
                    MessageBox.Show("Supplier deleted successfully.");
                    ClearAllRichTextBoxes();
                    LoadSuppliersToListBox();
                }

            }
        }

        private void staffManagmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RentalAgentForm f = new RentalAgentForm(ctx);
            f.Show();
            this.Hide();
        }

        private void carManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Car_Managment f = new Car_Managment(ctx);
            f.Show();
            this.Hide();
        }
    }
}
