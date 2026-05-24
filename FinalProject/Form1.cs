namespace FinalProject
{
    public partial class Form1 : Form
    {
        Context ctx = new Context();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            

        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if(richTextBox1.Text == null || richTextBox2.Text == null)
            {
                MessageBox.Show("Please enter a username and password.");
            }
            else
            {
                var username = richTextBox1.Text;
                var password = richTextBox2.Text;
                var user = ctx.Users.Where(u => u.username == username && u.Password == password).FirstOrDefault();
                
                if(user == null)
                {
                    MessageBox.Show("Invalid username or password.");
                }
                else
                {
                    if(user is Admin)
                    {
                        RentalAgentForm f = new RentalAgentForm(ctx);
                        f.Show();
                        this.Hide();
                    }
                    else if(user is RentalAgent)
                    {
                        if(((RentalAgent)user).Status == RentalAgentStatus.Activated) {
                            CustomerManagment f = new CustomerManagment(ctx , (RentalAgent)user);
                            f.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Rental Agent is not activated.");
                        }
                    }
                }
            }
        }
    }
}
