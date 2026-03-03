using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Palmenco_IT202WM_Lesson4Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            totalhonorarium1.ReadOnly=true;
            totalhonorarium1.Enabled=false;

            totalhonorarium2.ReadOnly = true;
            totalhonorarium2.Enabled = false;

            totalhonorarium3.ReadOnly = true;
            totalhonorarium3.Enabled = false;

            gross.ReadOnly = true;
            gross.Enabled = false;

            net.ReadOnly = true;
            net.Enabled = false;    

            totaldeduc.ReadOnly = true;
            totaldeduc.Enabled = false;
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void calculate_Click(object sender, EventArgs e)


        // IF USER INPUTS A CHARACTHER INSTEAD OF A NUMBER IN THE RATE PER HOUR TEXTBOX, IT WILL PROMPT THE USER TO ENTER A VALID NUMBER.
        {
            if (!int.TryParse(ratehour1.Text, out int number))
            {
                MessageBox.Show("Please enter a valid number.");
            }

            if (!int.TryParse(ratehour2.Text, out int number2))
            {
                MessageBox.Show("Please enter a valid number.");
            }

            if (!int.TryParse(ratehour3.Text, out int number3))
            {
                MessageBox.Show("Please enter a valid number.");
            }




            // IF THE USER LEAVES ANY OF THE TEXTBOXES EMPTY, IT WILL PROMPT THE USER TO FILL UP THE BOXES.


            if (empno.Text == "" || firstname.Text == "" || midname.Text == "" || surname.Text == "" || civilstatus.Text == "" || designation.Text == "")
            {
                MessageBox.Show("Please fill up Personal Information");
            }

            if (departmentno.Text == "" || empstatus.Text == "")
            {
                MessageBox.Show("Please fill Job Information");
            }

            if (department.Text == "")
            {
                MessageBox.Show("Please fill Job Information");
            }


            if (ratehour1.Text == "" || ratehour2.Text == "" || ratehour3.Text == "")
            {
                MessageBox.Show("Please fill rate per hour boxes");

                if (cutoff1.Text == "" || cutoff2.Text == "" || cutoff3.Text == "")
                {
                    MessageBox.Show("Please fill up number of hours");
                }

            }
            if (ssscontrib.Text == "" || philhealthcontrib.Text == "" || pagibigcontrib.Text == "" || tax.Text == "")
            {
                MessageBox.Show("Please complete regular deductions");

                if (sssloan.Text == "" || pagibigloan.Text == "" || others.Text == "")
                {
                    MessageBox.Show("Please complete other deductions");

                    if (savingsdeposit.Text == "" || savingsloan.Text == "")
                    {
                        MessageBox.Show("Please fill up the boxes");

                        if (savingsloan.Text == "")
                        {
                            MessageBox.Show("Please complete other deductions");


                            if (comboBox1.SelectedIndex == -1)
                            {
                                MessageBox.Show("Please select an option in others.");
                                comboBox1.Focus();
                                return;
                            }

                            if (others.Text == "")
                            {
                                MessageBox.Show("Please fill up the box for others.");
                                others.Focus();
                                return;
                            }
                        }
                    }
                }
            }

        }

        private void totalhonorarium1_TextChanged(object sender, EventArgs e)
        {

        }

        private void browse_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Title = "Select an Image";
            openFileDialog.Filter = "Image Files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(openFileDialog.FileName);
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }
    }
    }

