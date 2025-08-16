using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelBilling
{
    public partial class Checkout : Form
    {
        public Checkout()
        {
            InitializeComponent();
            
            
        }

        

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 mainForm = new Form1();
            mainForm.ShowDialog();
        }

        private void Checkout_Load(object sender, EventArgs e)
        {
            var customers = CustomerList.GetCustomers();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = customers;


        }
    }
}
