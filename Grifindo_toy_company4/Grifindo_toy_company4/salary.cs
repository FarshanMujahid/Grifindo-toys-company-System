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
    public partial class salary : Form
    {
        SqlConnection con = null;
        public salary()
        {
            con = new SqlConnection("Data Source=LAPTOP-N4G9NKTU\\SQLEXPRESS;Initial Catalog=Grifindo toy comany 1;Integrated Security=True;");
            InitializeComponent();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Home salary = new Home();
            salary.Show ();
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
                int Employee_id = Convert.ToInt32(textBoxemployee_id.Text);
                string Month = textBoxmonth.Text;
                DateTime Salary_cycle_begin_date = dateTimePickersalary_cycle_begin_date.Value;
                DateTime Salary_cycle_end_date = dateTimePickersalary_cyle_end_date.Value;
                int No_of_holidays = Convert.ToInt32(textBoxno_of_holidays.Text);
                int No_of_absent_days = Convert.ToInt32(textBoxno_of_absent_days.Text);
                int Overtime_hours = Convert.ToInt32(textBoxover_time_hours.Text);
                int Gourment_tax_rate = Convert.ToInt32(textBoxgoverment_tax.Text);
                int Overtime_rate = Convert.ToInt32(textBoxovertime_rate.Text);
                int Monthly_salary = Convert.ToInt32(textBoxmothly_salary.Text);
                int Allowances = Convert.ToInt32(textBoxallowances.Text);
                int No_pay_value = Convert.ToInt32(textBoxno_pay_value.Text);
                int Base_pay_value = Convert.ToInt32(textBoxbase_pay_value.Text);
                string  Gross_pay_value = textBoxgross_pay_value.Text;

                cmd.CommandText = "insert into Salary (Employee_id,Month,Salary_cycle_begin_date,Salary_cycle_end_date,No_of_holidays,No_of_absent_days,Overtime_hours,Gourment_tax_rate,Overtime_rate,Monthly_salary,Allowances,No_pay_value,Base_pay_value,Gross_pay_value) values ('" + Employee_id + "', '" + Month + "', '" + Salary_cycle_begin_date + "', '" + Salary_cycle_end_date + "', '" + No_of_holidays + "', '" + No_of_absent_days + "', '" + Overtime_hours + "', '" + Gourment_tax_rate + "', '" + Overtime_rate + "', '" + Monthly_salary + "', '" + Allowances + "', '" + No_pay_value + "', '" + Base_pay_value + "', '" + Gross_pay_value + "' )";
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Record has been inserted!");

                textBoxemployee_id.Clear();
                textBoxmonth.Clear();
                textBoxno_of_holidays .Clear();
                textBoxno_of_absent_days .Clear();
                textBoxover_time_hours .Clear();
                textBoxgoverment_tax.Clear();
                textBoxovertime_rate.Clear();
                textBoxmothly_salary .Clear();
                textBoxallowances.Clear();
                textBoxno_pay_value .Clear();
                textBoxbase_pay_value .Clear();
                textBoxgross_pay_value .Clear();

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
                cmd.CommandText = "select * from Salary";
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

        private void salary_Load(object sender, EventArgs e)
        {
            loadtable();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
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

                    int Salary_id = Convert.ToInt32(textBoxsalary_id.Text);
                    int Employee_id = Convert.ToInt32(textBoxemployee_id.Text);
                    string Month = textBoxmonth.Text;
                    DateTime Salary_cycle_begin_date = dateTimePickersalary_cycle_begin_date.Value;
                    DateTime Salary_cycle_end_date = dateTimePickersalary_cyle_end_date.Value;
                    int No_of_holidays = Convert.ToInt32(textBoxno_of_holidays.Text);
                    int No_of_absent_days = Convert.ToInt32(textBoxno_of_absent_days.Text);
                    int Overtime_hours = Convert.ToInt32(textBoxover_time_hours.Text);
                    int Gourment_tax_rate = Convert.ToInt32(textBoxgoverment_tax.Text);
                    int Overtime_rate = Convert.ToInt32(textBoxovertime_rate.Text);
                    int Monthly_salary = Convert.ToInt32(textBoxmothly_salary.Text);
                    int Allowances = Convert.ToInt32(textBoxallowances.Text);
                    int No_pay_value = Convert.ToInt32(textBoxno_pay_value.Text);
                    int Base_pay_value = Convert.ToInt32(textBoxbase_pay_value.Text);
                    int Gross_pay_value = Convert.ToInt32(textBoxgross_pay_value.Text);

                    cmd.CommandText = "update Salary  set Employee_id = '" + Employee_id + "', Month ='" + Month + "', Salary_cycle_begin_date ='" + Salary_cycle_begin_date + "', Salary_cycle_end_date ='" + Salary_cycle_end_date + "', No_of_holidays ='" + No_of_holidays + "', No_of_absent_days ='" + No_of_absent_days + "', Overtime_hours ='" + Overtime_hours + "', Gourment_tax_rate ='" + Gourment_tax_rate + "', Overtime_rate ='" + Overtime_rate + "', Monthly_salary ='" + Monthly_salary + "', Allowances ='" + Allowances + "', No_pay_value ='" + No_pay_value + "', Base_pay_value ='" + Base_pay_value + "', Gross_pay_value ='" + Gross_pay_value + "' where Salary_id = '" + Salary_id + "' ";
                    //cmd.Parameters.Add(new OleDbParameter { Value = name });
                    //cmd.Parameters.Add(new OleDbParameter { Value = address });
                    //cmd.Parameters.Add(new OleDbParameter { Value = tp });
                    //cmd.Parameters.Add(new OleDbParameter { Value = id });
                    cmd.ExecuteNonQuery();

                    con.Close();

                    MessageBox.Show("Record has been Updated!");
                    textBoxsalary_id .Clear();
                    textBoxemployee_id.Clear();
                    textBoxmonth.Clear();
                    textBoxno_of_holidays.Clear();
                    textBoxno_of_absent_days.Clear();
                    textBoxover_time_hours.Clear();
                    textBoxgoverment_tax.Clear();
                    textBoxovertime_rate.Clear();
                    textBoxmothly_salary.Clear();
                    textBoxallowances.Clear();
                    textBoxno_pay_value.Clear();
                    textBoxbase_pay_value.Clear();
                    textBoxgross_pay_value.Clear();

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
                textBoxsalary_id.Text = dataGridView1.Rows[e.RowIndex].Cells["Salary_id"].FormattedValue.ToString();
                textBoxemployee_id.Text = dataGridView1.Rows[e.RowIndex].Cells["Employee_id"].FormattedValue.ToString();
                textBoxmonth.Text = dataGridView1.Rows[e.RowIndex].Cells["Month"].FormattedValue.ToString();
                textBoxno_of_holidays.Text = dataGridView1.Rows[e.RowIndex].Cells["No_of_holidays"].FormattedValue.ToString();
                textBoxno_of_absent_days.Text = dataGridView1.Rows[e.RowIndex].Cells["No_of_absent_days"].FormattedValue.ToString();
                textBoxover_time_hours.Text = dataGridView1.Rows[e.RowIndex].Cells["Overtime_hours"].FormattedValue.ToString();
                textBoxgoverment_tax.Text = dataGridView1.Rows[e.RowIndex].Cells["Gourment_tax_rate"].FormattedValue.ToString();
                textBoxovertime_rate.Text = dataGridView1.Rows[e.RowIndex].Cells["Overtime_rate"].FormattedValue.ToString();
                textBoxmothly_salary.Text = dataGridView1.Rows[e.RowIndex].Cells["Monthly_salary"].FormattedValue.ToString();
                textBoxallowances.Text = dataGridView1.Rows[e.RowIndex].Cells["Allowances"].FormattedValue.ToString();
                textBoxno_pay_value.Text = dataGridView1.Rows[e.RowIndex].Cells["No_pay_value"].FormattedValue.ToString();
                textBoxbase_pay_value.Text = dataGridView1.Rows[e.RowIndex].Cells["Base_pay_value"].FormattedValue.ToString();
                textBoxgross_pay_value.Text = dataGridView1.Rows[e.RowIndex].Cells["Gross_pay_value"].FormattedValue.ToString();

            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {

                if (MessageBox.Show("Are you sure to delete?", "Delete Record", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    con.Open();
                    //   label3.Text = "Connection Successfull!";
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;

                    int Salary_id = Convert.ToInt32(textBoxsalary_id.Text);
                    int Employee_id = Convert.ToInt32(textBoxemployee_id.Text);
                    string Month = textBoxmonth.Text;
                    DateTime Salary_cycle_begin_date = dateTimePickersalary_cycle_begin_date.Value;
                    DateTime Salary_cycle_end_date = dateTimePickersalary_cyle_end_date.Value;
                    int No_of_holidays = Convert.ToInt32(textBoxno_of_holidays.Text);
                    int No_of_absent_days = Convert.ToInt32(textBoxno_of_absent_days.Text);
                    int Overtime_hours = Convert.ToInt32(textBoxover_time_hours.Text);
                    int  Gourment_tax_rate = Convert.ToInt32 (textBoxgoverment_tax.Text);
                    int  Overtime_rate = Convert.ToInt32 (textBoxovertime_rate.Text);
                    int Monthly_salary = Convert.ToInt32 (textBoxmothly_salary.Text);
                    int Allowances = Convert.ToInt32 (textBoxallowances.Text);
                    int No_pay_value = Convert.ToInt32 (textBoxno_pay_value.Text);
                    int Base_pay_value = Convert.ToInt32 (textBoxbase_pay_value.Text);
                    int Gross_pay_value = Convert.ToInt32 (textBoxgross_pay_value.Text);

                    cmd.CommandText = "delete from Salary where Salary_id = '" + Salary_id + "' ";
                    // cmd.Parameters.Add(new OleDbParameter { Value = id });


                    cmd.ExecuteNonQuery();

                    con.Close();

                    MessageBox.Show("Record has been deleted!");
                    textBoxsalary_id.Clear();
                    textBoxemployee_id.Clear();
                    textBoxmonth.Clear();
                    textBoxno_of_holidays.Clear();
                    textBoxno_of_absent_days.Clear();
                    textBoxover_time_hours.Clear();
                    textBoxgoverment_tax.Clear();
                    textBoxovertime_rate.Clear();
                    textBoxmothly_salary.Clear();
                    textBoxallowances.Clear();
                    textBoxno_pay_value.Clear();
                    textBoxbase_pay_value.Clear();
                    textBoxgross_pay_value.Clear();
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error" + ex);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Get input values from text boxes
            int employee_id = Convert.ToInt32(textBoxemployee_id.Text);
            if (!int .TryParse(textBoxmothly_salary .Text, out int  monthlySalary) ||
                !int .TryParse(textBoxallowances  .Text, out int  allowances) ||
                !int .TryParse(textBoxovertime_rate .Text, out int  overtimeRate) ||
                !int.TryParse(textBoxover_time_hours .Text, out int overtimeHours) ||
                !int.TryParse(textBoxno_of_absent_days .Text, out int absentDays))
            {
                MessageBox.Show("Invalid input! Please enter valid numbers.");
                return;
            }

            // Assuming a constant of 30 days in a month
            int salaryCycleDateRange = 30;

            // Calculate No-pay value
            decimal noPayValue = (monthlySalary / salaryCycleDateRange) * absentDays;

            // Calculate Base Pay value
            decimal basePayValue = monthlySalary + allowances + (overtimeRate * overtimeHours);

            // Assuming Government Tax Rate is 10%
            decimal governmentTaxRate = 0.10m;

            // Calculate Gross Pay value
            decimal grossPay = basePayValue - (noPayValue + basePayValue * governmentTaxRate);

            // Display the calculated values
            textBoxgross_pay_value .Text = "RS." + grossPay;
            textBoxbase_pay_value .Text = "RS." + basePayValue;
            textBoxno_pay_value .Text = "RS." + noPayValue;
        }
    }
}
