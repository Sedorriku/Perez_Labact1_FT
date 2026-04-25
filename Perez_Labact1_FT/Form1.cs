using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Perez_Labact1_FT
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox5_Enter(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {

        }

        private void button36_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(HoursParked.Text) || string.IsNullOrEmpty(textBox3.Text))
            {
                MessageBox.Show("Please fill in all fields Plate, Hours, and Slot.");
                return;
            }
            int hours = int.Parse(HoursParked.Text);
            ParkingTransaction vehicle = new ParkingTransaction(textBox1.Text, VehicleType.Text, hours);

            string choice = textBox3.Text.ToUpper();
            if (choice == "A1")
            {
                if (A1.BackColor == Color.Red)
                {
                    MessageBox.Show("this spot is already taken Choose Aother Spot");
                }
                else
                {
                    A1.BackColor = Color.Red;
                    MessageBox.Show("You have been assigned to " + textBox3.Text + ". park there NOW");
                }
            }
            else if (choice == "A2")
            {
                if (button6.BackColor == Color.Red)
                {
                    MessageBox.Show("this spot is already taken Choose Aother Spot");
                }
                else
                {
                    button6.BackColor = Color.Red;
                    MessageBox.Show("You have been assigned to " + textBox3.Text + ". park there NOW");
                }
            }
            else if (choice == "A3")
            {
                if (button8.BackColor == Color.Red)
                {
                    MessageBox.Show("this spot is already taken Choose Aother Spot");
                }
                else
                {
                    button8.BackColor = Color.Red;
                    MessageBox.Show("You have been assigned to " + textBox3.Text + ". park there NOW");
                }
            }
            else if (choice == "A4")
            {
                if (button9.BackColor == Color.Red)
                {
                    MessageBox.Show("this spot is already taken Choose Aother Spot");
                }
                else
                {
                    button9.BackColor = Color.Red;
                    MessageBox.Show("You have been assigned to " + textBox3.Text + ". park there NOW");
                }
            }
            else if (choice == "A5")
            {
                if (button10.BackColor == Color.Red)
                {
                    MessageBox.Show("this spot is already taken Choose Aother Spot");
                }
                else
                {
                    button10.BackColor = Color.Red;
                    MessageBox.Show("You have been assigned to " + textBox3.Text + ". park there NOW");
                }
            }
            else if (choice == "B1")
            {
                if (button15.BackColor == Color.Red)
                {
                    MessageBox.Show("this spot is already taken Choose Aother Spot");
                }
                else
                {
                    button15.BackColor = Color.Red;
                    MessageBox.Show("You have been assigned to " + textBox3.Text + ". park there NOW");
                }
            }
            else if (choice == "B2")
            {
                if (button14.BackColor == Color.Red)
                {
                    MessageBox.Show("this spot is already taken Choose Aother Spot");
                }
                else
                {
                    button14.BackColor = Color.Red;
                    MessageBox.Show("You have been assigned to " + textBox3.Text + ". park there NOW");
                }
            }
            else if (choice == "B3")
            {
                if (button13.BackColor == Color.Red)
                {
                    MessageBox.Show("this spot is already taken Choose Aother Spot");
                }
                else
                {
                    button13.BackColor = Color.Red;
                    MessageBox.Show("You have been assigned to " + textBox3.Text + ". park there NOW");
                }
            }
            else if (choice == "B4")
            {
                if (button12.BackColor == Color.Red)
                {
                    MessageBox.Show("this spot is already taken Choose Aother Spot");
                }
                else
                {
                    button12.BackColor = Color.Red;
                    MessageBox.Show("You have been assigned to " + textBox3.Text + ". park there NOW");
                }
            }
            else if (choice == "B5")
            {
                if (button11.BackColor == Color.Red)
                {
                    MessageBox.Show("this spot is already taken Choose Aother Spot");
                }
                else
                {
                    button11.BackColor = Color.Red;
                    MessageBox.Show("You have been assigned to " + textBox3.Text + ". park there NOW");
                }
            }
            else if (choice == "C1")
            {
                if (button20.BackColor == Color.Red)
                {
                    MessageBox.Show("this spot is already taken Choose Aother Spot");
                }
                else
                {
                    button20.BackColor = Color.Red;
                    MessageBox.Show("You have been assigned to " + textBox3.Text + ". park there NOW");
                }
            }
            else if (choice == "C2")
            {
                if (button19.BackColor == Color.Red)
                {
                    MessageBox.Show("this spot is already taken Choose Aother Spot");
                }
                else
                {
                    button19.BackColor = Color.Red;
                    MessageBox.Show("You have been assigned to " + textBox3.Text + ". park there NOW");
                }
            }
            else if (choice == "C3")
            {
                if (button18.BackColor == Color.Red)
                {
                    MessageBox.Show("this spot is already taken Choose Aother Spot");
                }
                else
                {
                    button18.BackColor = Color.Red;
                    MessageBox.Show("You have been assigned to " + textBox3.Text + ". park there NOW");
                }
            }
            else if (choice == "C4")
            {
                if (button17.BackColor == Color.Red)
                {
                    MessageBox.Show("this spot is already taken Choose Aother Spot");
                }
                else
                {
                    button17.BackColor = Color.Red;
                    MessageBox.Show("You have been assigned to " + textBox3.Text + ". park there NOW");
                }
            }
            else if (choice == "C5")
            {
                if (button16.BackColor == Color.Red)
                {
                    MessageBox.Show("this spot is already taken Choose Aother Spot");
                }
                else
                {
                    button16.BackColor = Color.Red;
                    MessageBox.Show("You have been assigned to " + textBox3.Text + ". park there NOW");
                }
            }

            else
            {
                MessageBox.Show("Please enter a valid spot number Exaple: A1, A2, A3, A4, or A5 and so on");
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
        }

        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("SUCCESSFULLY PARKED!" +
                "\n\nPlate: " + textBox1 +
                "\nVehicle: " + VehicleType +
                "\nHours: " + HoursParked +
                "\nTotal to Pay: " + TotalFee);
        }
    }
    public class ParkingTransaction
    {
        public string PlateNumber { get; set; }
        public string VehicleType { get; set; }
        public int HoursParked { get; set; }
        public double TotalFee { get; set; }


        public ParkingTransaction(string plate, string type, int hours)
        {
            PlateNumber = plate;
            VehicleType = type;
            HoursParked = hours;
            TotalFee = CalculateFee();
        }
        private double CalculateFee()
        {
            double rate = 0;
            if (VehicleType == "Car") rate = 50;
            else if (VehicleType == "Motorcycle") rate = 30;
            else if (VehicleType == "Van") rate = 70;

            double baseFee = rate * HoursParked;
            double serviceCharge = 20;
            double overtime = (HoursParked > 8) ? 50 : 0;

            return baseFee + serviceCharge + overtime;
        }
    }
}