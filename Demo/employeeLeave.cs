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
    public partial class employeeLeave : UserControl
    {
        private static SqlConnection sqlCon = new SqlConnection(@"Data Source=TILANIKA\SQLEXPRESS;Initial Catalog=PROGRAMMING;Integrated Security=True");
        private string employeeLeaveId = "";

        public employeeLeave()
        {
            InitializeComponent();
        }

        private void employeeLeaveSelectQueary()
        {
            string sqlPro = (@" Select Leave_id,Emp_leave_date,Leave_type_id_fk,Emp_id_fk from Employee_leave ");

            sqlCommon.exeFormCodeInGridView(sqlPro, employeeLeaveLoadInForm);

        }

        private void employeeLeaveCellClickArgu(object sender, DataGridViewCellEventArgs e)
        {
            int employeeLeaveRowindex = e.RowIndex;
            employeeLeaveId = employeeLeaveLoadInForm.Rows[employeeLeaveRowindex].Cells[0].Value.ToString();
            empLeaveDateDateTimePicker.Value = Convert.ToDateTime(employeeLeaveLoadInForm.Rows[employeeLeaveRowindex].Cells[1].Value.ToString());
            leaveTypeNameForEmployeeLeaveComboBox.SelectedValue = employeeLeaveLoadInForm.Rows[employeeLeaveRowindex].Cells[2].Value.ToString();
            empNameForEmployeeLeaveComboBox.SelectedValue = employeeLeaveLoadInForm.Rows[employeeLeaveRowindex].Cells[3].Value.ToString();
           
        }

        private void employeeLeave_Load(object sender, EventArgs e)
        {
            ForignKey.leaveTypeFK(leaveTypeNameForEmployeeLeaveComboBox);
            ForignKey.empFK(empNameForEmployeeLeaveComboBox);
            employeeLeaveSelectQueary();
        }

        

        

        private void employeeLeaveInsertBtn_Click_1(object sender, EventArgs e)
        {
            string sqlPro = (@" INSERT INTO Employee_leave(Emp_leave_date,Leave_type_id_fk,Emp_id_fk) VALUES('" + empLeaveDateDateTimePicker.Value + "','" + leaveTypeNameForEmployeeLeaveComboBox.SelectedValue + "','" + empNameForEmployeeLeaveComboBox.SelectedValue + "')");

            if (sqlCommon.exeFormInsertFunction(sqlPro))
            {
                employeeLeaveSelectQueary();
            }
        }

        private void employeeLeaveUpdatetBtn_Click_1(object sender, EventArgs e)
        {
            string sqlPro = (@" UPDATE Employee_leave SET Emp_leave_date='" + empLeaveDateDateTimePicker.Value + "' ,Leave_type_id_fk='" + leaveTypeNameForEmployeeLeaveComboBox.SelectedValue + "',Emp_id_fk='" + empNameForEmployeeLeaveComboBox.SelectedValue + "' WHERE Leave_id='" + employeeLeaveId + "';");

            if (sqlCommon.exeFormUpdateFunction(sqlPro))
            {
                employeeLeaveSelectQueary();
            } 
        }

        private void employeeLeaveDeleteBtn_Click_1(object sender, EventArgs e)
        {
            string sqlPro = (@" DELETE FROM Employee_leave WHERE Leave_id='" + employeeLeaveId + "'");

            if (sqlCommon.exeFormDeleteFunction(sqlPro))
            {
                employeeLeaveSelectQueary();
            }
        }
    }
}
