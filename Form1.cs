using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace Database_lab1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-IO3MD2T\\SQLEXPRESS;Initial Catalog=netframe;Integrated Security = true");
                conn.Open();
                SqlCommand cmd = new SqlCommand("select * from student where id = @sid and pass=@pass", conn);
                cmd.Parameters.AddWithValue("@sid", textBox1.Text.Trim());
                cmd.Parameters.AddWithValue("@pass", textBox1.Text);
                SqlDataReader rdr = cmd.ExecuteReader();
                rdr.Read();
                string id = rdr["id"].ToString();
                string pass = rdr["pass"].ToString();
                if (textBox1.Text.Trim() == id && textBox2.Text == pass)
                {
                    //MessageBox.Show("Login successful");
                    Form f2 = new Form();
                    f2.Show();
                }
                else
                {
                    MessageBox.Show("Login failed");
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
