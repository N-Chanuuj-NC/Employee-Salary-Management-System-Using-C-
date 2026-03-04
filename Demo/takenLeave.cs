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
    public partial class takenLeave : UserControl
    {
        private static SqlConnection sqlCon = new SqlConnection(@"Data Source=TILANIKA\SQLEXPRESS;Initial Catalog=PROGRAMMING;Integrated Security=True");
        private string takenLeaveId = "";

        public takenLeave()
        {
            InitializeComponent();
        }

        private void takenLeaveSelectQueary()
        {
            string sqlPro = (@"Select Taken_leave_range_id,Leave_started_date,Leave_end_date,NO_taken_leave,Emp_id_fk from Taken_leave_range");

            sqlCommon.exeFormCodeInGridView(sqlPro, takenLeaveLoadInForm);

        }


        private void takenLeaveCellClickArgu(object sender, DataGridViewCellEventArgs e)
        {
            int takenLeaveRowindex = e.RowIndex;
            takenLeaveId = takenLeaveLoadInForm.Rows[takenLeaveRowindex].Cells[0].Value.ToString();
            leaveStartedDateDateTimePicker.Value = Convert.ToDateTime(takenLeaveLoadInForm.Rows[takenLeaveRowindex].Cells[1].Value.ToString());
            leaveEndDateDateTimePicker.Value = Convert.ToDateTime(takenLeaveLoadInForm.Rows[takenLeaveRowindex].Cells[2].Value.ToString());
            nOTakenLeaveLabel.Text = takenLeaveLoadInForm.Rows[takenLeaveRowindex].Cells[3].Value.ToString();
            employeeNameFortakenLeaveComboBox.SelectedValue = takenLeaveLoadInForm.Rows[takenLeaveRowindex].Cells[4].Value.ToString();
        }

        private void takenLeave_Load(object sender, EventArgs e)
        {
            ForignKey.empFK(employeeNameFortakenLeaveComboBox);
            takenLeaveSelectQueary();
        }

        private void calculation()
        {
            //DateTime timepickerStartDate = salaryCycleBeginDateDateTimePicker.Value;
            //DateTime timepickerEndDate = salaryCycleEndDateDateTimePicker.Value;
            //string labelRange = dayRangeLabel.Text;

            DateTime beginDate = leaveStartedDateDateTimePicker.Value.Date;
            DateTime endDate = leaveEndDateDateTimePicker.Value.Date;
            int dayRange = ((TimeSpan)(endDate - beginDate)).Days;

            nOTakenLeaveLabel.Text = dayRange.ToString();

        }

       

        

       

        private void takenLeaveInsertBtn_Click_1(object sender, EventArgs e)
        {
            calculation();

            string sqlPro = (@"INSERT INTO Taken_leave_range(Leave_started_date,Leave_end_date,NO_taken_leave,Emp_id_fk) VALUES('" + leaveStartedDateDateTimePicker.Value + "','" + leaveEndDateDateTimePicker.Value + "','" + nOTakenLeaveLabel.Text + "','" + employeeNameFortakenLeaveComboBox.SelectedValue + "')");

            if (sqlCommon.exeFormInsertFunction(sqlPro))
            {
                takenLeaveSelectQueary();
            }

        }

        private void takenLeaveUpdatetBtn_Click_1(object sender, EventArgs e)
        {
            calculation();
            string sqlPro = (@"UPDATE Taken_leave_range SET Leave_started_date='" + leaveStartedDateDateTimePicker.Value + "',Leave_end_date='" + leaveEndDateDateTimePicker.Value + "',NO_taken_leave='" + nOTakenLeaveLabel.Text + "',Emp_id_fk='" + employeeNameFortakenLeaveComboBox.SelectedValue + "' WHERE Taken_leave_range_id='" + takenLeaveId + "';");

            if (sqlCommon.exeFormUpdateFunction(sqlPro))
            {
                takenLeaveSelectQueary();
            }
        }

        private void a(object sender, EventArgs e)
        {

        }

    }
}
