using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Xml.Linq;

namespace Grifindo_toy_company4
{
    public partial class Setting : Form
    {
        SqlConnection con = null;

        public Setting()
        {
            con = new SqlConnection("Data Source=LAPTOP-N4G9NKTU\\SQLEXPRESS;Initial Catalog=Grifindo toy comany 1;Integrated Security=True;");
            InitializeComponent();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Home setting = new Home();
            setting .Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                con.Open();
                //label4.Text = "Connection Successfull!";
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                string Month = textBoxMonth.Text;
                DateTime Salary_cicle_begin_date = dateTimePickerSalary_cycle_begin_date.Value;
                DateTime Salary_cicle_end_date = dateTimePickerSalary_cycle_end_date.Value;
                int No_of_absent_per_year = Convert.ToInt32(textBoxNo_absent_per_year .Text);

                cmd.CommandText = "insert into Setting (Month,Salary_cicle_begin_date,Salary_cicle_end_date,No_of_absent_per_year) values ( '" + Month + "', '" + Salary_cicle_begin_date + "', '" + Salary_cicle_end_date + "', '" + No_of_absent_per_year + "' )";
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Record has been inserted!");

                textBoxSetting_id .Clear();
                textBoxMonth .Clear();
                textBoxNo_absent_per_year .Clear();

                loadtable();


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error" + ex);
            }
        }

        private void loadtable()
        {
            try
            {

                con.Open();
                // label3.Text = "Connection Successfull!";

                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select * from Setting";
                cmd.ExecuteNonQuery();
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                dataGridView1.DataSource = dt;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error" + ex);
            }
        }

        private void Setting_Load(object sender, EventArgs e)
        {
            loadtable();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you sure to Update?", "Update Record", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    con.Open();

                    //  label3.Text = "Connection Successfull!";
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;

                    int Setting_id = Convert.ToInt32(textBoxSetting_id.Text); 
                    string Month = textBoxMonth.Text;
                    DateTime Salary_cicle_begin_date = dateTimePickerSalary_cycle_begin_date.Value;
                    DateTime Salary_cicle_end_date = dateTimePickerSalary_cycle_end_date.Value;
                    int No_of_absent_per_year = Convert.ToInt32(textBoxNo_absent_per_year.Text);


                    cmd.CommandText = "update Setting Set Month= '" + Month + "', Salary_cicle_begin_date='" + Salary_cicle_begin_date + "', Salary_cicle_end_date='" + Salary_cicle_end_date + "' where Setting_id = '" + Setting_id + "' ";
                    //cmd.Parameters.Add(new OleDbParameter { Value = name });
                    //cmd.Parameters.Add(new OleDbParameter { Value = address });
                    //cmd.Parameters.Add(new OleDbParameter { Value = tp });
                    //cmd.Parameters.Add(new OleDbParameter { Value = id });
                    cmd.ExecuteNonQuery();

                    con.Close();

                    MessageBox.Show("Record has been Updated!");
                    textBoxSetting_id .Clear();
                    textBoxMonth .Clear();
                    textBoxNo_absent_per_year .Clear();

                    loadtable();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error" + ex);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value != null)
            {
                dataGridView1.CurrentRow.Selected = true;
                textBoxSetting_id .Text = dataGridView1.Rows[e.RowIndex].Cells["setting_id"].FormattedValue.ToString();
                textBoxMonth .Text = dataGridView1.Rows[e.RowIndex].Cells["Month"].FormattedValue.ToString();
                textBoxNo_absent_per_year .Text = dataGridView1.Rows[e.RowIndex].Cells["No_of_absent_per_year"].FormattedValue.ToString();



            }
        }
    }
}
