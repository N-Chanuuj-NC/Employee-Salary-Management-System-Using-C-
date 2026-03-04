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
    public partial class employeeOverTime : UserControl
    {
        private static SqlConnection sqlCon = new SqlConnection(@"Data Source=TILANIKA\SQLEXPRESS;Initial Catalog=PROGRAMMING;Integrated Security=True");
        private string employeeOverTimeId = "";

        public employeeOverTime()
        {
            InitializeComponent();
        }

        private void employeeOverTimeSelectQueary()
        {
            string sqlPro = (@"Select Over_time_id,Hourly_worked,OT_date,Emp_id_fk from Employee_over_time   ");

            sqlCommon.exeFormCodeInGridView(sqlPro, employeeOverTimeLoadInForm);

        }


        private void employeeOverTimeCellClickArgu(object sender, DataGridViewCellEventArgs e)
        {
            int employeeOverTimeRowindex = e.RowIndex;
            employeeOverTimeId = employeeOverTimeLoadInForm.Rows[employeeOverTimeRowindex].Cells[0].Value.ToString();
            hourlyWorkedTextBox.Text = employeeOverTimeLoadInForm.Rows[employeeOverTimeRowindex].Cells[1].Value.ToString();
            otDateDateTimePicker.Value = Convert.ToDateTime(employeeOverTimeLoadInForm.Rows[employeeOverTimeRowindex].Cells[2].Value.ToString());
           empNameForEmployeeOverTimeComboBox.SelectedValue = employeeOverTimeLoadInForm.Rows[employeeOverTimeRowindex].Cells[3].Value.ToString();
        }

        private void employeeOverTime_Load(object sender, EventArgs e)
        {
            ForignKey.empFK(empNameForEmployeeOverTimeComboBox);
            employeeOverTimeSelectQueary();
        }

        //private void employeeOverTimeInsertBtn_Click(object sender, EventArgs e)
        //{
            //string sqlPro = (@"INSERT INTO Employee_over_time(Hourly_worked,OT_date,Emp_id_fk) VALUES("+hourlyWorkedTextBox.Text+",'"+otDateDateTimePicker.Value+"','"+empNameForEmployeeOverTimeComboBox.SelectedValue+"')");

            //if (sqlCommon.exeFormInsertFunction(sqlPro))
            //{
            //    employeeOverTimeSelectQueary();
            //}
        //}

        

       
       

        private void employeeOverTimeInsertBtn_Click_1(object sender, EventArgs e)
        {
            string sqlPro = (@"INSERT INTO Employee_over_time(Hourly_worked,OT_date,Emp_id_fk) VALUES(" + hourlyWorkedTextBox.Text + ",'" + otDateDateTimePicker.Value + "','" + empNameForEmployeeOverTimeComboBox.SelectedValue + "')");

            if (sqlCommon.exeFormInsertFunction(sqlPro))
            {
                employeeOverTimeSelectQueary();
            }
        }

        private void employeeOverTimeUpdatetBtn_Click_1(object sender, EventArgs e)
        {
            string sqlPro = (@"UPDATE Employee_over_time SET Hourly_worked='" + hourlyWorkedTextBox.Text + "' ,OT_date='" + otDateDateTimePicker.Value + "',Emp_id_fk='" + empNameForEmployeeOverTimeComboBox.SelectedValue + "'WHERE Over_time_id='" + employeeOverTimeId + "';");

            if (sqlCommon.exeFormUpdateFunction(sqlPro))
            {
                employeeOverTimeSelectQueary();
            } 
        }

        private void employeeOverTimeDeleteBtn_Click_1(object sender, EventArgs e)
        {
            string sqlPro = (@" DELETE FROM Employee_over_time WHERE Over_time_id='" + employeeOverTimeId + "'");

            if (sqlCommon.exeFormDeleteFunction(sqlPro))
            {
                employeeOverTimeSelectQueary();
            }
        }
    }
}
