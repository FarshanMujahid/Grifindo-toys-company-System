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
    public partial class Employee : Form
    {
        SqlConnection con = null;
        public Employee()
        {
            con = new SqlConnection("Data Source=LAPTOP-N4G9NKTU\\SQLEXPRESS;Initial Catalog=Grifindo toy comany 1;Integrated Security=True;");
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Home employee = new Home();
            employee .Show ();
            this.Hide ();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                con.Open();
                //label4.Text = "Connection Successfull!";
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                string Employee_name = textBoxEmployee_name.Text;
                int Employee_age = Convert.ToInt32(textBoxEmployee_age.Text);
                int Contect_no = Convert.ToInt32(textBoxContect_no.Text);
                string NIC = textBoxNIC.Text;
                string Job_possition = textBoxJob_possition.Text;
                int Allowances = Convert.ToInt32(textBoxAllowances.Text);
                int Monthly_salary = Convert.ToInt32(textBoxMonthly_salary.Text);
                int Overtime_rate = Convert.ToInt32(textBoxOvertime_rate.Text);

                cmd.CommandText = "insert into Employee (Employee_name,Employee_age,Contect_no,NIC,Job_possition,Allowances,Monthly_salary,Overtime_rate) values ('" + Employee_name + "', '" + Employee_age + "', '" + Contect_no + "', '" + NIC + "', '" + Job_possition + "', '" + Allowances + "', '" + Monthly_salary + "', '" + Overtime_rate + "' )";
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Record has been inserted!");

                textBoxEmployee_id.Clear();
                textBoxEmployee_name.Clear();
                textBoxEmployee_age.Clear();
                textBoxContect_no.Clear();
                textBoxNIC.Clear();
                textBoxJob_possition.Clear();
                textBoxAllowances.Clear();
                textBoxMonthly_salary.Clear();
                textBoxOvertime_rate.Clear();

                con.Close() ;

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
                cmd.CommandText = "select * from Employee";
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

        private void Employee_Load(object sender, EventArgs e)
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

                    int Employee_id = Convert.ToInt32(textBoxEmployee_id.Text);
                    string Employee_name = textBoxEmployee_name.Text;
                    int Employee_age = Convert.ToInt32(textBoxEmployee_age.Text);
                    int Contect_no = Convert.ToInt32(textBoxContect_no.Text);
                    string NIC = textBoxNIC.Text;
                    string Job_possition = textBoxJob_possition.Text;
                    int Allowances = Convert.ToInt32(textBoxAllowances.Text);
                    int Monthly_salary = Convert.ToInt32(textBoxMonthly_salary.Text);
                    int Overtime_rate = Convert.ToInt32(textBoxOvertime_rate.Text);

                    cmd.CommandText = "update Employee set Employee_name= '" + Employee_name + "',Employee_age ='" + Employee_age + "',Contect_no ='" + Contect_no + "',NIC ='" + NIC + "',Job_possition ='" + Job_possition + "',Allowances ='" + Allowances + "',Monthly_salary ='" + Monthly_salary + "',Overtime_rate ='" + Overtime_rate + "' where Employee_id = '" + Employee_id + "' ";
                    //cmd.Parameters.Add(new OleDbParameter { Value = name });
                    //cmd.Parameters.Add(new OleDbParameter { Value = address });
                    //cmd.Parameters.Add(new OleDbParameter { Value = tp });
                    //cmd.Parameters.Add(new OleDbParameter { Value = id });
                    cmd.ExecuteNonQuery();

                    con.Close();

                    MessageBox.Show("Record has been Updated!");
                    textBoxEmployee_id.Clear();
                    textBoxEmployee_name.Clear();
                    textBoxEmployee_age.Clear();
                    textBoxContect_no.Clear();
                    textBoxNIC.Clear();
                    textBoxJob_possition.Clear();
                    textBoxAllowances.Clear();
                    textBoxMonthly_salary.Clear();
                    textBoxOvertime_rate.Clear();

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
                textBoxEmployee_id.Text = dataGridView1.Rows[e.RowIndex].Cells["Employee_id"].FormattedValue.ToString();
                textBoxEmployee_name.Text = dataGridView1.Rows[e.RowIndex].Cells["Employee_name"].FormattedValue.ToString();
                textBoxEmployee_age.Text = dataGridView1.Rows[e.RowIndex].Cells["Employee_age"].FormattedValue.ToString();
                textBoxContect_no.Text = dataGridView1.Rows[e.RowIndex].Cells["Contect_no"].FormattedValue.ToString();
                textBoxNIC.Text = dataGridView1.Rows[e.RowIndex].Cells["NIC"].FormattedValue.ToString();
                textBoxJob_possition.Text = dataGridView1.Rows[e.RowIndex].Cells["Job_possition"].FormattedValue.ToString();
                textBoxAllowances.Text = dataGridView1.Rows[e.RowIndex].Cells["Allowances"].FormattedValue.ToString();
                textBoxMonthly_salary.Text = dataGridView1.Rows[e.RowIndex].Cells["Monthly_salary"].FormattedValue.ToString();
                textBoxOvertime_rate.Text = dataGridView1.Rows[e.RowIndex].Cells["Overtime_rate"].FormattedValue.ToString();

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {

                if (MessageBox.Show("Are you sure to delete?", "Delete Record", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    con.Open();
                    //   label3.Text = "Connection Successfull!";
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;

                    int Employee_id = Convert.ToInt32(textBoxEmployee_id .Text);
                    string Employee_name = textBoxEmployee_name .Text;
                    int Employee_age = Convert.ToInt32(textBoxEmployee_age .Text);
                    int Contect_no = Convert.ToInt32(textBoxContect_no .Text);
                    string NIC = textBoxNIC .Text;
                    string Job_possition = textBoxJob_possition .Text;
                    int Allowances = Convert.ToInt32(textBoxAllowances .Text);
                    int Monthly_salary = Convert.ToInt32(textBoxMonthly_salary .Text);
                    int Overtime_rate = Convert.ToInt32(textBoxOvertime_rate .Text);

                    cmd.CommandText = "delete from Employee where Employee_id = '" + Employee_id  + "' ";
                    // cmd.Parameters.Add(new OleDbParameter { Value = id });


                    cmd.ExecuteNonQuery();

                    con.Close();

                    MessageBox.Show("Record has been deleted!");
                    textBoxEmployee_id.Clear();
                    textBoxEmployee_name .Clear();
                    textBoxEmployee_age .Clear();
                    textBoxContect_no .Clear();
                    textBoxNIC .Clear();
                    textBoxJob_possition .Clear();
                    textBoxAllowances .Clear();
                    textBoxMonthly_salary .Clear();
                    textBoxOvertime_rate .Clear();
                    loadtable();
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error" + ex);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button8_Click(object sender, EventArgs e)
        {
             try
            {
                int count = 0;
                con.Open();
                // label3.Text = "Connection Successfull!";

                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                int Employee_id = Convert. ToInt32(textBoxEmployee_id.Text);
                cmd.CommandText = "select * from Employee where  Employee_id like  '%" + Employee_id  + "%' ";
                cmd.ExecuteNonQuery();
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                count = Convert.ToInt32(dt.Rows.Count.ToString());
                dataGridView1.DataSource = dt;

                con.Close();

                if (count == 0)
                {
                    MessageBox.Show("Record not found!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error" + ex);
            }
        }
    }
}
