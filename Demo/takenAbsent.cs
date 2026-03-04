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
    public partial class takenAbsent : UserControl
    {
        private static SqlConnection sqlCon = new SqlConnection(@"Data Source=TILANIKA\SQLEXPRESS;Initial Catalog=PROGRAMMING;Integrated Security=True");
        private string takenAbsentId = "";

        public takenAbsent()
        {
            InitializeComponent();
        }

        private void takenAbsentSelectQueary()
        {
            string sqlPro = (@"Select Taken_absent_range_id,Absent_started_date,Absent_end_date,NO_taken_absent,Emp_id_fk from Taken_absent_range");

            sqlCommon.exeFormCodeInGridView(sqlPro, takenAbsentLoadInForm);

        }


        private void takenAbsentCellClickArgu(object sender, DataGridViewCellEventArgs e)
        {
            int takenAbsentRowindex = e.RowIndex;
            takenAbsentId = takenAbsentLoadInForm.Rows[takenAbsentRowindex].Cells[0].Value.ToString();
            absentStartedDateDateTimePicker.Value = Convert.ToDateTime(takenAbsentLoadInForm.Rows[takenAbsentRowindex].Cells[1].Value.ToString());
            absentEndDateDateTimePicker.Value = Convert.ToDateTime(takenAbsentLoadInForm.Rows[takenAbsentRowindex].Cells[2].Value.ToString());
            nOTakenAbsentLabel.Text = takenAbsentLoadInForm.Rows[takenAbsentRowindex].Cells[3].Value.ToString();
            employeeNameForTakenAbsentComboBox.SelectedValue = takenAbsentLoadInForm.Rows[takenAbsentRowindex].Cells[4].Value.ToString();
        }

        private void takenAbsent_Load(object sender, EventArgs e)
        {
            ForignKey.empFK(employeeNameForTakenAbsentComboBox);
            takenAbsentSelectQueary();
        }

        private void calculation()
        {
            //DateTime timepickerStartDate = salaryCycleBeginDateDateTimePicker.Value;
            //DateTime timepickerEndDate = salaryCycleEndDateDateTimePicker.Value;
            //string labelRange = dayRangeLabel.Text;

            DateTime beginDate = absentStartedDateDateTimePicker.Value.Date;
            DateTime endDate = absentEndDateDateTimePicker.Value.Date;
            int dayRange = ((TimeSpan)(endDate - beginDate)).Days;

            nOTakenAbsentLabel.Text = dayRange.ToString();

        }

       

      

      

        private void takenAbsentInsertBtn_Click_1(object sender, EventArgs e)
        {
            calculation();

            string sqlPro = (@"INSERT INTO Taken_absent_range(Absent_started_date,Absent_end_date,NO_taken_absent,Emp_id_fk) VALUES('" + absentStartedDateDateTimePicker.Value + "','" + absentEndDateDateTimePicker.Value + "','" + nOTakenAbsentLabel.Text + "','" + employeeNameForTakenAbsentComboBox.SelectedValue + "')");

            if (sqlCommon.exeFormInsertFunction(sqlPro))
            {
                takenAbsentSelectQueary();
            }
        }

        private void takenAbsentUpdatetBtn_Click_1(object sender, EventArgs e)
        {
            calculation();
            string sqlPro = (@"UPDATE Taken_absent_range SET Absent_started_date='" + absentStartedDateDateTimePicker.Value + "',Absent_end_date='" + absentEndDateDateTimePicker.Value + "',NO_taken_absent='" + nOTakenAbsentLabel.Text + "',Emp_id_fk='" + employeeNameForTakenAbsentComboBox.SelectedValue + "' WHERE Taken_absent_range_id='" + takenAbsentId + "';");

            if (sqlCommon.exeFormUpdateFunction(sqlPro))
            {
                takenAbsentSelectQueary();
            }
        }

        private void takenAbsentDeleteBtn_Click(object sender, EventArgs e)
        {
            string sqlPro = (@"DELETE FROM Taken_absent_range WHERE Taken_absent_range_id='" + takenAbsentId + "';");

            if (sqlCommon.exeFormDeleteFunction(sqlPro))
            {
                takenAbsentSelectQueary();
            }
        }

    }
}
