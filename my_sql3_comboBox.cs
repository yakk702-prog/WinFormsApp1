using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class my_sql3_comboBox : Form
    {
        DataTable dt;
        public my_sql3_comboBox(DataTable dt)
        {
            this.dt = dt;
            InitializeComponent();
        }

        private void my_sql3_comboBox_Load(object sender, EventArgs e)
        {
            textBox1.Text = dt.Rows[0]["EmployeeID"].ToString();
            textBox2.Text = dt.Rows[0]["FirstName"].ToString();
            textBox3.Text = dt.Rows[0]["LastName"].ToString();
            textBox4.Text = dt.Rows[0]["Address"].ToString();
            textBox5.Text = dt.Rows[0]["City"].ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (Form frm in Application.OpenForms)
            {
                if (frm is my_sql3_seartch)
                {
                    frm.Show();
                    this.Close(); // إغلاق الفورم الثاني نهائياً
                    return;
                }
            }
        }
    }
}
