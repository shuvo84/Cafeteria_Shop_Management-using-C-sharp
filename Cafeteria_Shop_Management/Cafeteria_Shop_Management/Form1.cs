using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Printing;
using System.IO;
using Cafeteria_Shop_Management.Model;

namespace Cafeteria_Shop_Management
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private List<AddItem> shoppingCart = new List<AddItem>();
      

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (comboBox1.SelectedItem.ToString() == "Coffee")
            {
                comboBox2.Items.Clear();
                comboBox2.Items.Add("Normal Coffee");
                comboBox2.Items.Add("Cold Coffee");
                comboBox2.Items.Add("Cappuccino");
                comboBox2.Items.Add("Chocolate Coffee");
            }
            else if (comboBox1.SelectedItem.ToString() == "Tea")
            {
                comboBox2.Items.Clear();
                comboBox2.Items.Add("Color Tea");
                comboBox2.Items.Add("Milk Tea");
                comboBox2.Items.Add("Green Tea");
                comboBox2.Items.Add("Chocolate Tea");
            }
            else if (comboBox1.SelectedItem.ToString() == "Drinks")
            {
                comboBox2.Items.Clear();
                comboBox2.Items.Add("Leamon Juice");
                comboBox2.Items.Add("Mango Juice");
                comboBox2.Items.Add("Orange Juice");
                comboBox2.Items.Add("Soft Drinks");
            }
            else if (comboBox1.SelectedItem.ToString() == "Snacks")
            {
                comboBox2.Items.Clear();
                comboBox2.Items.Add("Burger");
                comboBox2.Items.Add("Vegetables Roll");
                comboBox2.Items.Add("Chicken Roll");
                comboBox2.Items.Add("Sandwich");
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem.ToString() == "Normal Coffee")
            {
                Pricelabel.Text = "40";
            }
            else if (comboBox2.SelectedItem.ToString() == "Cold Coffee")
            {
                Pricelabel.Text = "50";
            }
            else if (comboBox2.SelectedItem.ToString() == "Cappuccino")
            {
                Pricelabel.Text = "80";
            }
            else if (comboBox2.SelectedItem.ToString() == "Chocolate Coffee")
            {
                Pricelabel.Text = "60";
            }
            else if (comboBox2.SelectedItem.ToString() == "Color Tea")
            {
                Pricelabel.Text = "20";
            }
            else if (comboBox2.SelectedItem.ToString() == "Milk Tea")
            {
                Pricelabel.Text = "30";
            }
            else if (comboBox2.SelectedItem.ToString() == "Green Tea")
            {
                Pricelabel.Text = "40";
            }
            else if (comboBox2.SelectedItem.ToString() == "Chocolate Tea")
            {
                Pricelabel.Text = "45";
            }
            else if (comboBox2.SelectedItem.ToString() == "Leamon Juice")
            {
                Pricelabel.Text = "30";
            }
            else if (comboBox2.SelectedItem.ToString() == "Mango Juice")
            {
                Pricelabel.Text = "35";
            }
            else if (comboBox2.SelectedItem.ToString() == "Orange Juice")
            {
                Pricelabel.Text = "40";
            }
            else if (comboBox2.SelectedItem.ToString() == "Soft Drinks")
            {
                Pricelabel.Text = "20";
            }
            else if (comboBox2.SelectedItem.ToString() == "Burger")
            {
                Pricelabel.Text = "120";
            }
            else if (comboBox2.SelectedItem.ToString() == "Vegetables Roll")
            {
                Pricelabel.Text = "30";
            }
            else if (comboBox2.SelectedItem.ToString() == "Chicken Roll")
            {
                Pricelabel.Text = "50";
            }
            else if (comboBox2.SelectedItem.ToString() == "Sandwich")
            {
                Pricelabel.Text = "50";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
             if(IsValidated())
            {
                AddItem item = new AddItem()
                {
                    ItemName = comboBox2.Text,
                    UnitPrice =Convert.ToInt32(Pricelabel.Text),
                    Quantity =Convert.ToInt32(quan.Text.Trim()),
                    TotalPrice = Convert.ToInt32(Pricelabel.Text) * Convert.ToInt32(quan.Text.Trim())
                };

                // Array, Collection, List, DataTable and DataSet
                shoppingCart.Add(item);
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = shoppingCart;

                int totalAmount = shoppingCart.Sum(x => x.TotalPrice);
                subtotal.Text = totalAmount.ToString();

                quan.Clear();
            }
        }

        private bool IsValidated()
        {
            if(ClientName.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Client Name is Requried.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ClientName.Focus();
                return false;
            }
           
            if (comboBox2.SelectedIndex == -1)
            {
                MessageBox.Show("Select Items.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;

            }
            if (quan.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Select Quantity.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                quan.Clear();
                return false;

            }
            else
            {
                int tempQuantity;
                bool isNumeric = int.TryParse(quan.Text.Trim(), out tempQuantity);
                if(isNumeric == false)
                {
                    MessageBox.Show("Quantity should be Numerical Value.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            return true;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void off_TextChanged(object sender, EventArgs e)
        {
        
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            if (textBox1.Text == "0")
            {
                netPrice.Text = subtotal.Text;
            }
            else if (textBox1.Text != "" && subtotal.Text != "")
            {
                netPrice.Text = (Convert.ToInt32(subtotal.Text) - (Convert.ToInt32(subtotal.Text) * Convert.ToInt32(textBox1.Text) / 100)).ToString() +" Tk";
            }

            if (textBox1.Text != "" && subtotal.Text != "")
            {
                disAmount.Text = ((Convert.ToInt32(subtotal.Text) * Convert.ToInt32(textBox1.Text) / 100)).ToString() +" Tk";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form frm = printPreviewDialog1 as Form;
            frm.WindowState = FormWindowState.Maximized;

            printPreviewDialog1.PrintPreviewControl.Zoom = 1.0;

            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            

            e.Graphics.DrawString("Crimson Coffee Shop ", new Font("Arial", 40, FontStyle.Bold), Brushes.Black, new Point(140, 40));
             e.Graphics.DrawString("       We Make Coffee with Love", new Font("Arial", 20, FontStyle.Bold), Brushes.Black, new Point(180, 100));
            e.Graphics.DrawString("Client Name: " + ClientName.Text, new Font("Arial", 12, FontStyle.Regular), Brushes.Black, new Point(25, 160));
             e.Graphics.DrawString("Date: " + DateTime.Now, new Font("Arial", 12), Brushes.Black, new Point(25,180));
             e.Graphics.DrawString(DashLine.Text, new Font("Arial", 12, FontStyle.Regular), Brushes.Black, new Point(25, 200));

             e.Graphics.DrawString("Item", new Font("Arial", 12, FontStyle.Bold), Brushes.Black, new Point(75, 220));
             e.Graphics.DrawString("Unit Price ", new Font("Arial", 12, FontStyle.Bold), Brushes.Black, new Point(250, 220));
             e.Graphics.DrawString("Quantity ", new Font("Arial", 12, FontStyle.Bold), Brushes.Black, new Point(450, 220));
             e.Graphics.DrawString("Total ", new Font("Arial", 12, FontStyle.Bold), Brushes.Black, new Point(650, 220));
             e.Graphics.DrawString(DashLine.Text, new Font("Arial", 12, FontStyle.Regular), Brushes.Black, new Point(25, 240));

            int Ypos = 260;
                foreach(var i in shoppingCart)
                {

               
                        e.Graphics.DrawString(i.ItemName, new Font("Arial", 12, FontStyle.Regular), Brushes.Black, new Point(55, Ypos));
                        e.Graphics.DrawString(i.UnitPrice.ToString() + " Tk", new Font("Arial", 12, FontStyle.Regular), Brushes.Black, new Point(250, Ypos));
                        e.Graphics.DrawString(i.Quantity.ToString(), new Font("Arial", 12, FontStyle.Regular), Brushes.Black, new Point(470, Ypos));
                        e.Graphics.DrawString(i.TotalPrice.ToString() + " Tk", new Font("Arial", 12, FontStyle.Bold), Brushes.Black, new Point(650, Ypos));
                        Ypos = Ypos + 30;
                    
                    
                }
                
              
            

            e.Graphics.DrawString(DashLine.Text, new Font("Arial", 12, FontStyle.Regular), Brushes.Black, new Point(25, Ypos));
            e.Graphics.DrawString("Sub Total: " + subtotal.Text + " Tk", new Font("Arial", 12, FontStyle.Regular), Brushes.Black, new Point(570, Ypos+30));
            e.Graphics.DrawString("Discount: " + textBox1.Text + " %", new Font("Arial", 12, FontStyle.Regular), Brushes.Black, new Point(570, Ypos+60));
            e.Graphics.DrawString("Discount Amount: " + disAmount.Text, new Font("Arial", 12, FontStyle.Regular), Brushes.Black, new Point(510, Ypos + 90));
            e.Graphics.DrawString(DashLine.Text, new Font("Arial", 12, FontStyle.Regular), Brushes.Black, new Point(25, Ypos + 110));
            e.Graphics.DrawString("Net Price: " + netPrice.Text , new Font("Arial", 12, FontStyle.Regular), Brushes.Black, new Point(570, Ypos + 140));

        }

        private void button3_Click(object sender, EventArgs e)
        {
            printDialog1.Document = printDocument1;

            if (printDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            button4.Enabled = false;
            button2.Enabled = true;
            button3.Enabled = true;
            button5.Enabled = true;
            textBox1.Enabled = true;

            groupBox1.Enabled = true;
            ClientName.Focus();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            button4.Enabled = true;
            button2.Enabled = false;
            button3.Enabled = false;
            button5.Enabled = false;
            textBox1.Enabled = false;

            groupBox1.Enabled = false;

            ClientName.Clear();
            quan.Clear();

            textBox1.Clear();
            subtotal.Text = "0";
            netPrice.Text = "0";
            disAmount.Text = "0";
            dataGridView1.DataSource = null;
            shoppingCart.Clear();
            
        }

        private void disAmount_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_MouseDown(object sender, MouseEventArgs e)
        {
            if(e.Button == System.Windows.Forms.MouseButtons.Right)
            {
                var hit = dataGridView1.HitTest(e.X, e.Y);
                dataGridView1.Rows[hit.RowIndex].Selected = true;

                contextMenuStrip1.Show(dataGridView1, e.X, e.Y);
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int index = dataGridView1.CurrentCell.RowIndex;

            shoppingCart.RemoveAt(index);

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = shoppingCart;

            int totalAmount = shoppingCart.Sum(x => x.TotalPrice);
            subtotal.Text = totalAmount.ToString();


            if (textBox1.Text == "0")
            {
                netPrice.Text = subtotal.Text;
            }
            else if (textBox1.Text != "" && subtotal.Text != "")
            {
                netPrice.Text = (Convert.ToInt32(subtotal.Text) - (Convert.ToInt32(subtotal.Text) * Convert.ToInt32(textBox1.Text) / 100)).ToString() + " Tk";
            }

            if (textBox1.Text != "" && subtotal.Text != "")
            {
                disAmount.Text = ((Convert.ToInt32(subtotal.Text) * Convert.ToInt32(textBox1.Text) / 100)).ToString() + " Tk";
            }

        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {

        }
    }
}
