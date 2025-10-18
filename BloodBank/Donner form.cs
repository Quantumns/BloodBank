using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BloodBank
{
    public partial class Donner_form : Form
    {
        public Donner_form()
        {
            InitializeComponent();
            Timer timer = new Timer();
            timer.Interval = 1000; // Update every second
            timer.Tick += timer1_Tick;
            timer.Start();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form1= new Form1();
            form1.Show();
            this.Hide();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Labeldate.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }
    

        private void LabelDate_Click(object sender, EventArgs e)
        {

        }

        private void buttonphoto_Click(object sender, EventArgs e)
        {

        }

        private void textBoxname_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxsurname_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxsocialid_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxphonenumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxbloodtype_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void labelname_Click(object sender, EventArgs e)
        {

        }

        private void labelsurname_Click(object sender, EventArgs e)
        {

        }

        private void labelsocialid_Click(object sender, EventArgs e)
        {

        }

        private void labelphonenumber_Click(object sender, EventArgs e)
        {

        }

        private void labelemail_Click(object sender, EventArgs e)
        {

        }

        private void labelbloodtype_Click(object sender, EventArgs e)
        {

        }

        private void Donner_form_Load(object sender, EventArgs e)
        {

        }

        private void labeldateofdonation_Click(object sender, EventArgs e)
        {

        }

        private void buttonsave_Click(object sender, EventArgs e)
        {
            
        }
    }
}
