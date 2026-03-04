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
    public partial class employeeAttendance : UserControl
    {
        private static SqlConnection sqlCon = new SqlConnection(@"Data Source=TILANIKA\SQLEXPRESS;Initial Catalog=PROGRAMMING;Integrated Security=True");
        private string employeeAttendanceId = "";

        public employeeAttendance()
        {
            InitializeComponent();
        }

        private void employeeAttendanceSelectQueary()
        {
            string sqlPro = (@"Select Attendance_id,Time_in,Time_out,Attendance_date,Emp_id_fk,Over_time_rate from Employee_attendance");

            sqlCommon.exeFormCodeInGridView(sqlPro, employeeAttendanceLoadInForm);

        }

        private void employeeAttendanceCellClickArgu(object sender, DataGridViewCellEventArgs e)
        {
            int employeeAttendanceRowindex = e.RowIndex;
            employeeAttendanceId = employeeAttendanceLoadInForm.Rows[employeeAttendanceRowindex].Cells[0].Value.ToString();
            employeeTimeInDateTimePicker.Value = Convert.ToDateTime(employeeAttendanceLoadInForm.Rows[employeeAttendanceRowindex].Cells[1].Value.ToString());
            employeeTimeOutDateTimePicker.Value = Convert.ToDateTime(employeeAttendanceLoadInForm.Rows[employeeAttendanceRowindex].Cells[2].Value.ToString());
            attendanceDateDateTimePicker.Value = Convert.ToDateTime(employeeAttendanceLoadInForm.Rows[employeeAttendanceRowindex].Cells[3].Value.ToString());
            empNameForAttendanceComboBox.SelectedValue= employeeAttendanceLoadInForm.Rows[employeeAttendanceRowindex].Cells[4].Value.ToString();
            overTimeHoursLabel.Text = employeeAttendanceLoadInForm.Rows[employeeAttendanceRowindex].Cells[5].Value.ToString();
        }

        private void employeeAttendance_Load(object sender, EventArgs e)
        {
            ForignKey.empFK(empNameForAttendanceComboBox);
            employeeAttendanceSelectQueary();
        }

        private void calculation()
        {
            //DateTime timepickerStartDate = salaryCycleBeginDateDateTimePicker.Value;
            //DateTime timepickerEndDate = salaryCycleEndDateDateTimePicker.Value;
            //string labelRange = dayRangeLabel.Text;

            DateTime beginDate = employeeTimeInDateTimePicker.Value;
            DateTime endDate = employeeTimeOutDateTimePicker.Value;

            if ((((TimeSpan)(endDate - beginDate)).Hours) > 8)
            {
                int hoursRange = ((TimeSpan)(endDate - beginDate)).Hours;
                
                overTimeHoursLabel.Text = (hoursRange - 8).ToString();

                //string sqlPro = (@"INSERT INTO Employee_over_time(Hourly_worked,OT_date,Emp_id_fk) VALUES(" + overTimeHoursLabel.Text + ",'" + attendanceDateDateTimePicker.Value + "','" + empNameForAttendanceComboBox.SelectedValue + "')");

                //sqlCommon.exeFormInsertFunction(sqlPro);
                //MessageBox.Show("OverTimeAdded");
                
            }
            else
            {
                overTimeHoursLabel.Text = Convert.ToString(0);
            }

        }

        

        private void employeeAttendanceInsertBtn_Click_1(object sender, EventArgs e)
        {
            calculation();
            string sqlPro = (@"INSERT INTO Employee_attendance(Time_in,Time_out,Attendance_date,Emp_id_fk,Over_time_rate) VALUES('" + employeeTimeInDateTimePicker.Value + "','" + employeeTimeOutDateTimePicker.Value + "','" + attendanceDateDateTimePicker.Value + "','" + empNameForAttendanceComboBox.SelectedValue + "','" + overTimeHoursLabel.Text + "')");

            if (sqlCommon.exeFormInsertFunction(sqlPro))
            {
                employeeAttendanceSelectQueary();
            }
            int over = Convert.ToInt32(overTimeHoursLabel.Text);
            if(over>0)
            {
                string sqlPro2 = (@"INSERT INTO Employee_over_time(Hourly_worked,OT_date,Emp_id_fk) VALUES(" + overTimeHoursLabel.Text + ",'" + attendanceDateDateTimePicker.Value + "','" + empNameForAttendanceComboBox.SelectedValue + "')");
                sqlCommon.exeFormInsertFunction(sqlPro2);
            }

        }

        private void employeeAttendanceUpdatetBtn_Click_1(object sender, EventArgs e)
        {
            calculation();
            string sqlPro = (@"UPDATE Employee_attendance SET Time_in='" + employeeTimeInDateTimePicker.Value + "',Time_out='" + employeeTimeOutDateTimePicker.Value + "' ,Attendance_date='" + attendanceDateDateTimePicker.Value + "' ,Emp_id_fk='" + empNameForAttendanceComboBox.SelectedValue + "' ,Over_time_rate='" + overTimeHoursLabel.Text + "'WHERE Attendance_id='" + employeeAttendanceId + "';");

            if (sqlCommon.exeFormUpdateFunction(sqlPro))
            {
                employeeAttendanceSelectQueary();
            }   
        }

        private void employeeAttendanceDeleteBtn_Click_1(object sender, EventArgs e)
        {
            string sqlPro = (@"DELETE FROM Employee_attendance WHERE Attendance_id='" + employeeAttendanceId + "'");

            if (sqlCommon.exeFormDeleteFunction(sqlPro))
            {
                employeeAttendanceSelectQueary();
            }
        }

        
    }
}
