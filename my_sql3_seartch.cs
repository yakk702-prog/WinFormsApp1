using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class my_sql3_seartch : Form
    {
        SqlConnection con = new SqlConnection("Data Source=YASMIN\\SQLEXPRESS;Initial Catalog=master;Integrated Security=True;TrustServerCertificate=True");
        public SqlCommand cmd = new SqlCommand();
        DataTable dt = new DataTable();
        DataTable dtcombo = new DataTable();
        SqlDataAdapter da;
        SqlDataReader dr;
        public string txt1, txt2, txt3;
        public my_sql3_seartch()
        {
            InitializeComponent();
        }

        private void my_sql3_seartch_Load(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                cmd.Connection = con;
                cmd.CommandText = "select * from Employees";
                dr = cmd.ExecuteReader();
                dt.Load(dr);
                dataGridView1.DataSource = dt;

                da = new SqlDataAdapter("select * from Employees", con);
                da.Fill(dtcombo);
                comboBox1.DataSource = dtcombo;
                comboBox1.DisplayMember = "FirstName";
                comboBox1.ValueMember = "EmployeeID";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            /*try
            {
                con.Open();
                cmd.Connection = con;
                cmd.CommandText = "select * from Employees where EmployeeID = '" + textBox1.Text + "' ";
                dr = cmd.ExecuteReader();
                dr.Read();
                textBox1.Text = dr["EmployeeID"].ToString();
                textBox2.Text = dr["FirstName"].ToString();
                textBox3.Text = dr["LastName"].ToString();
                textBox4.Text = dr["Address"].ToString();
                textBox5.Text = dr["City"].ToString();
                MessageBox.Show("Data Search Successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }*/
            try
            {
                if (dtcombo.Rows.Count == 0)
                {
                    MessageBox.Show("اختر عنصراً أولاً");
                    return;
                }
                my_sql3_comboBox my_Sql3_ComboBox = new my_sql3_comboBox(dtcombo);
                my_Sql3_ComboBox.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            /*try
            {
                con.Open();
                cmd.Connection = con;
                cmd.CommandText = "select * from Employees";
                dr = cmd.ExecuteReader();
                dt.Load(dr);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }*/
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string id = comboBox1.SelectedValue?.ToString();
                if (string.IsNullOrEmpty(id) || id == "System.Data.DataRowView")
                    return;

                dtcombo.Clear();
                da = new SqlDataAdapter("select * from Employees where EmployeeID = '" + id + "'", con);
                da.Fill(dtcombo);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
