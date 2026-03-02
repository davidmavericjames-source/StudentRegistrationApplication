using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace StudentRegistrationApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            {
                
                for (int dAy = 1; dAy <= 31; dAy++)
                {
                    cmbBox1.Items.Add(dAy);
                }

               
                for (int mONTh = 1; mONTh <= 12; mONTh++)
                {
                    cmbBox2.Items.Add(mONTh);
                }

                
                int presentYear = DateTime.Now.Year;

                for (int yeAr = 1900; yeAr <= presentYear; yeAr++)
                {
                    cmbBox3.Items.Add(yeAr);
                }
            }
        }

        private void but1_Click(object sender, EventArgs e)
        {
            {
                string lstName = txtBox1.Text;
                string frstName = txtBox2.Text;
                string midName = txtBox3.Text;

                string gen = "";

                if (rdButton1.Checked)
                {
                    gen = "Male";
                }
                else if (rdButton2.Checked)
                {
                    gen = "Female";
                }
                else
                {
                    gen = "Not specified";
                }

                string dAy = cmbBox1.Text;
                string moNth = cmbBox2.Text;
                string yeAr = cmbBox3.Text;

                MessageBox.Show(
                    "Student name: " + frstName + " " + midName + " " + lstName +
                    "\nGender: " + gen +
                    "\nDate of birth: " + dAy + "/" + moNth + "/" + yeAr,
                    "Student Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
    
