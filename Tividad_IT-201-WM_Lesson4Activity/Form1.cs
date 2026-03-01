using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tividad_IT_201_WM_Lesson4Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void calculate_button_Click(object sender, EventArgs e)
        {
            //Entire Section C//
            try 
            {
                int basic_ratehour = Convert.ToInt32(ratehour_basic_textBox.Text); //Section A//
                int basic_cutoff = Convert.ToInt32(hourcutoff_basic_textBox.Text);

                int honor_ratehour = Convert.ToInt32(ratehour_honor_textBox.Text); //Section B//
                int honor_cutoff = Convert.ToInt32(hourcutoff_honor_textBox.Text);

                int other_ratehour = Convert.ToInt32(ratehour_other_textBox.Text);
                int other_cutoff = Convert.ToInt32(hourcutoff_other_textBox.Text);

                string employeeNumber = employeenumber_textBox.Text;
                string firstName = firstname_textBox.Text;
                string middleName = middlename_textBox.Text;
                string surName = surname_textBox.Text;
                string civilStatus = civilstatus_textBox.Text;
                string desigNation = designate_textBox.Text;
                string employeeStatus = employstat_textBox.Text;
                string department = dept_textBox.Text;

            }
            catch (FormatException)
            {
                MessageBox.Show("A textbox cannot be empty, and you can only use numerical characters.","Oops!");
            }
            catch (OverflowException)
            {
                MessageBox.Show("The number entered is too large!","Oops!");
            }
        }

        //This is just a precaution on closing the forms//
        private void exit_button_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
