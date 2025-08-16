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
    
    public partial class AddCustomer : Form
    {
        
        public AddCustomer()
        {
            InitializeComponent();
        }

        private void AddCustomer_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            IRoom room = null;
            string roomtype = null;
            if (checkBox1.Checked)
            {
                room= new StandardRoom();
                roomtype = "Standard";
            }
            else if (checkBox2.Checked)
            {
                room = new DoubleRoom();
                roomtype = "Double";
            }
            else if (checkBox3.Checked)
            {
                room = new DeluxeRoom();
                roomtype = "Deluxe";

            }
            string name = textBox1.Text;
            double barLongueCharges = double.Parse(textBox2.Text);
            double restaurantCharges = double.Parse(textBox3.Text);
            double wellnessCharges = double.Parse(textBox4.Text);
            double airportPickupCharges = double.Parse(textBox5.Text);

            room = new BarLongueDecorator(room, barLongueCharges);
            room= new RestaurantDecorator(room, restaurantCharges);
            room = new WellnessDecorator(room, wellnessCharges);
            room = new AirportPickupDecorator(room, airportPickupCharges);

            double netPayment = room.getPrice();


            Customer customer = new Customer();
            

            customer.Name = name;
            customer.RoomType = roomtype;
            customer.BarLongueCharges = barLongueCharges;
            customer.RestaurantCharges = restaurantCharges;
            customer.WellnessCharges = wellnessCharges;
            customer.AirportPickupCharges = airportPickupCharges;
            customer.CheckInDate = DateTime.Now;
            customer.NetPayment = netPayment;

            CustomerList.AddCustomer(customer);
            MessageBox.Show("Customer Added Successfully!");


        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 mainForm = new Form1();
            mainForm.ShowDialog();
        }
    }

    public interface IRoom
    {
        string getDescription();
        double getPrice();
    }

    public class StandardRoom : IRoom
    {

        public string getDescription()
        {
            return "Standard Room";
        }

        public double getPrice()
        {
            return 15000;
        }

    }

    public class DeluxeRoom : IRoom
    {

        public string getDescription()
        {
            return "Deluxe Room";
        }
        public double getPrice()
        {
            return 30000;
        }
    }

    public class DoubleRoom : IRoom
    {
        public string getDescription()
        {
            return "Double Room";
        }
        public double getPrice()
        {
            return 22000;
        }
    }

    public class RoomDecorator : IRoom
    {
        protected IRoom room;
        public RoomDecorator(IRoom room)
        {
            this.room = room;
        }
        public virtual string getDescription()
        {
            return room.getDescription();
        }
        public virtual double getPrice()
        {
            return room.getPrice();
        }
    }

    public class BarLongueDecorator : RoomDecorator
    {
        private double price;
        public BarLongueDecorator(IRoom room, double price) : base(room)
        {
            this.price = price;
        }
        public override string getDescription()
        {
            return room.getDescription() + ", Bar Longue Charges";
        }
        public override double getPrice()
        {
            return room.getPrice() + price*1.1;
        }
    }

    public class RestaurantDecorator : RoomDecorator
    {
        private double price;
        public RestaurantDecorator(IRoom room, double price) : base(room)
        {
            this.price = price;
        }
        public override string getDescription()
        {
            return room.getDescription() + ", Restaurant Charges";
        }
        public override double getPrice()
        {
            return room.getPrice() + price*1.1;
        }
    }

    public class WellnessDecorator : RoomDecorator
    {
        private double price;
        public WellnessDecorator(IRoom room, double price) : base(room)
        {
            this.price = price;
        }
        public override string getDescription()
        {
            return room.getDescription() + ", Wellness Charges";
        }
        public override double getPrice()
        {
            return room.getPrice() + price;
        }
    }

    public class AirportPickupDecorator : RoomDecorator
    {
        private double price;
        public AirportPickupDecorator(IRoom room, double price) : base(room)
        {
            this.price = price;
        }
        public override string getDescription()
        {
            return room.getDescription() + ", Airport Pickup Charges";
        }
        public override double getPrice()
        {
            return room.getPrice() + price;
        }
    }

}