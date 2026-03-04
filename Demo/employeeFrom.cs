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
    public partial class employeeFrom : UserControl
    {
        private static SqlConnection sqlCon = new SqlConnection(@"Data Source=TILANIKA\SQLEXPRESS;Initial Catalog=PROGRAMMING;Integrated Security=True");
        private string employeeId = "";
        public employeeFrom()
        {
            InitializeComponent();
        }

        private void employeeSelectQueary()
        {
            string sqlPro = (@"Select Emp_id, Emp_first_name,Emp_last_name,Emp_address,Emp_email,Emp_mobile_no,Emp_monthly_salary,overtime_rates_hourly,Emp_allowance,Emp_type_id_fk ,Employee_gender from Employee");

            sqlCommon.exeFormCodeInGridView(sqlPro, employeeLoadInForm);

        }
        private void employeeGenderFind()
        {
            if(maleRadioBtn.Checked)
            {
                genderGroupBox.Text = "Male";
            }
            else if (feMaleRadioBtn.Checked) 
            {
                genderGroupBox.Text = "Female";

            }
        }

        private void employeegender()
        {
            if (genderGroupBox.Text== "Male")
            {
                maleRadioBtn.Checked=true;
            }
            else
            {
                feMaleRadioBtn.Checked = true;
            }
        }
        private void employeeCellClickArgu(object sender, DataGridViewCellEventArgs e)
        {
            employeegender();
            employeeGenderFind();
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
            genderGroupBox.Text= employeeLoadInForm.Rows[employeeRowindex].Cells[10].Value.ToString();
        }
       

        //public void emp_fk(ComboBox empTypeComboBox)
        //{
        //    SqlDataAdapter da = new SqlDataAdapter(@"select Emp_type  from  Employee_type", sqlCon);
        //    DataTable ET = new DataTable();
        //    empTypeComboBox.DataSource = ET;
        //    empTypeComboBox.DisplayMember = "@select Emp_type  from  Employee_type";
        //    empTypeComboBox.ValueMember = "Emp_type_id_fk";
        //}

        






        
        private void employeeInsertBtn_Click(object sender, EventArgs e)
        {
            employeegender();
            employeeGenderFind();
            string sqlPro = (@"INSERT INTO Employee (Emp_first_name,Emp_last_name,Emp_address,Emp_email,Emp_mobile_no,Emp_monthly_salary,overtime_rates_hourly,Emp_allowance,Emp_type_id_fk,Employee_gender) VALUES
('" + empFirstNameTextBox.Text + "','" + empLastNameTextBox.Text + "','" + empAddressTextBox.Text + "','" + empEmailTextBox.Text + "','" + empMobileNoTextBox.Text + "'," + empMonthlySalaryTextBox.Text + "," + OvertimeRatesHourlyTextBox.Text + "," + empAllowanceTextBox.Text + ",'" + empTypeComboBox.SelectedValue + "','" + genderGroupBox.Text + "')");

            if (sqlCommon.exeFormInsertFunction(sqlPro))
            {
                employeeSelectQueary();
            }
        }

       

      
        private void employeeFrom_Load(object sender, EventArgs e)
        {
            employeegender();
            employeeGenderFind();
            ForignKey.empTypeFK(empTypeComboBox);
            employeeSelectQueary();
        }

        private void employeeUpdatetBtn_Click(object sender, EventArgs e)
        {
            employeegender();
            employeeGenderFind();
            string sqlPro = (@"	UPDATE Employee SET Emp_first_name='" + empFirstNameTextBox.Text + "',Emp_last_name='" + empLastNameTextBox.Text + "',Emp_address='" + empAddressTextBox.Text + "',Emp_email='" + empEmailTextBox.Text + "',Emp_mobile_no='" + empMobileNoTextBox.Text + "',Emp_monthly_salary=" + empMonthlySalaryTextBox.Text + ",overtime_rates_hourly=" + OvertimeRatesHourlyTextBox.Text + ",Emp_allowance=" + empAllowanceTextBox.Text + ",Emp_type_id_fk='" + empTypeComboBox.SelectedValue + "',Employee_gender='" + genderGroupBox.Text + "' WHERE Emp_id='" + employeeId + "';");

            if (sqlCommon.exeFormUpdateFunction(sqlPro))
            {
                employeeSelectQueary();
            }
        }

        private void employeeDeleteBtn_Click(object sender, EventArgs e)
        {
            employeegender();
            employeeGenderFind();
            string sqlPro = (@"DELETE FROM Employee WHERE Emp_id='" + employeeId + "'");

            if (sqlCommon.exeFormDeleteFunction(sqlPro))
            {
                employeeSelectQueary();
            }
        }
    }
}
