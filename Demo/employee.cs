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
using Programme_assignment;

using tableForignKeys;


namespace Demo
{
    public partial class employee : Form
    {

        
        
        private static SqlConnection sqlCon = new SqlConnection(@"Data Source=DESKTOP-4IR0J3D\SQLEXPRESS;Initial Catalog=PROGRAMMING;Integrated Security=True");
        private string employeeId = "";

       //string gender;

        public employee()
        {
            InitializeComponent();
        }


        private void employeeSelectQueary()
        {
            string sqlPro = (@"Select Emp_id, Emp_first_name,Emp_last_name,Emp_address,Emp_email,Emp_mobile_no,Emp_monthly_salary,overtime_rates_hourly,Emp_allowance,Emp_type_id_fk  from Employee");

            sqlCommon.exeFormCodeInGridView(sqlPro, employeeLoadInForm);

        }

        private void employeeCellClickArgu(object sender, DataGridViewCellEventArgs e)
        {
            int employeeRowindex = e.RowIndex;
            employeeId = employeeLoadInForm.Rows[employeeRowindex].Cells[0].Value.ToString();
            empFirstNameTextBox.Text = employeeLoadInForm.Rows[employeeRowindex].Cells[1].Value.ToString();
            empLastNameTextBox.Text = employeeLoadInForm.Rows[employeeRowindex].Cells[2].Value.ToString();
            empAddressTextBox.Text = employeeLoadInForm.Rows[employeeRowindex].Cells[3].Value.ToString();
            empEmailTextBox.Text = employeeLoadInForm.Rows[employeeRowindex].Cells[4].Value.ToString();
            empMobileNoTextBox.Text = employeeLoadInForm.Rows[employeeRowindex].Cells[5].Value.ToString();
            empMonthlySalaryTextBox.Text = employeeLoadInForm.Rows[employeeRowindex].Cells[6].Value.ToString();
            OvertimeRatesHourlyTextBox.Text = employeeLoadInForm.Rows[employeeRowindex].Cells[7].Value.ToString();
            empAllowanceTextBox.Text = employeeLoadInForm.Rows[employeeRowindex].Cells[8].Value.ToString();
            empTypeComboBox.SelectedValue = employeeLoadInForm.Rows[employeeRowindex].Cells[9].Value.ToString();
            //if (gender=="Male")
            //{
            //    maleRadioButton.Checked = true;
            //}
            //else
        }
        private void empTypeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
          
        }

        public void emp_fk(ComboBox empTypeComboBox)
        {
            SqlDataAdapter da = new SqlDataAdapter(@"select Emp_type  from  Employee_type", sqlCon);
            DataTable ET = new DataTable();
            empTypeComboBox.DataSource = ET;
            empTypeComboBox.DisplayMember = "@select Emp_type  from  Employee_type";
            empTypeComboBox.ValueMember = "Emp_type_id_fk";
        }

        private void employee_Load(object sender, EventArgs e)
        {
            ForignKey.empTypeFK(empTypeComboBox);
            employeeSelectQueary();
        }

       

       

        

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void employeeInsertBtn_Click(object sender, EventArgs e)
        {
            string sqlPro = (@"INSERT INTO Employee (Emp_first_name,Emp_last_name,Emp_address,Emp_email,Emp_mobile_no,Emp_monthly_salary,overtime_rates_hourly,Emp_allowance,Emp_type_id_fk) VALUES
('" + empFirstNameTextBox.Text + "','" + empLastNameTextBox.Text + "','" + empAddressTextBox.Text + "','" + empEmailTextBox.Text + "','" + empMobileNoTextBox.Text + "'," + empMonthlySalaryTextBox.Text + "," + OvertimeRatesHourlyTextBox.Text + "," + empAllowanceTextBox.Text + ",'" + empTypeComboBox.SelectedValue + "')");

            if (sqlCommon.exeFormInsertFunction(sqlPro))
            {
                employeeSelectQueary();
            }
        }

        private void employeeUpdatetBtn_Click_1(object sender, EventArgs e)
        {
            string sqlPro = (@"	UPDATE Employee SET Emp_first_name='" + empFirstNameTextBox.Text + "',Emp_last_name='" + empLastNameTextBox.Text + "',Emp_address='" + empAddressTextBox.Text + "',Emp_email='" + empEmailTextBox.Text + "',Emp_mobile_no='" + empMobileNoTextBox.Text + "',Emp_monthly_salary=" + empMonthlySalaryTextBox.Text + ",overtime_rates_hourly=" + OvertimeRatesHourlyTextBox.Text + ",Emp_allowance=" + empAllowanceTextBox.Text + ",Emp_type_id_fk='" + empTypeComboBox.SelectedValue + "' WHERE Emp_id='" + employeeId + "';");

            if (sqlCommon.exeFormUpdateFunction(sqlPro))
            {
                employeeSelectQueary();
            }
        }

        private void employeeDeleteBtn_Click_1(object sender, EventArgs e)
        {
            string sqlPro = (@"DELETE FROM Employee WHERE Emp_id='" + employeeId + "'");

            if (sqlCommon.exeFormDeleteFunction(sqlPro))
            {
                employeeSelectQueary();
            }
        }

        private void empTypeComboBox_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void employeeLoadInForm_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void employeeClearBtn_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void empAllowanceTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void empEmailTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void OvertimeRatesHourlyTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void empMonthlySalaryTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void empMobileNoTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

      

        //private void maleRadioButton_CheckedChanged(object sender, EventArgs e)
        //{
        //    gender = "Male";

        //}

        //private void femaleRadioButton_CheckedChanged(object sender, EventArgs e)
        //{
        //    gender = "Female";
        //}

        //private  string empRadioValue()
        //{
        //    if (maleRadioButton.Checked)
        //    {
        //        return "100";
        //    }
        //    else
        //    {
        //        return "200";
        //    }
        
    }

    }  







   