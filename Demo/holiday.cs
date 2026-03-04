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
    public partial class holiday : UserControl
    {
        private static SqlConnection sqlCon = new SqlConnection(@"Data Source=TILANIKA\SQLEXPRESS;Initial Catalog=PROGRAMMING;Integrated Security=True");
        private string holidayId = " ";
        public holiday()
        {
            InitializeComponent();
        }

        private void holidaySelectQueary()
        {
            string sqlPro = (@" Select Holiday_id,Holiday_Start_Date,Holiday_End_Date,Holiday_Days,Hoilday_month from Holiday");

            sqlCommon.exeFormCodeInGridView(sqlPro, holidayLoadInForm);

        }

        private void holidayCellClickArgu(object sender, DataGridViewCellEventArgs e)
        {
            int holidayRowindex = e.RowIndex;
           holidayId = holidayLoadInForm.Rows[holidayRowindex].Cells[0].Value.ToString();
           holidayMonthStartDateTimePicker.Value = Convert.ToDateTime(holidayLoadInForm.Rows[holidayRowindex].Cells[1].Value.ToString());
           holidayMonthEndDateTimePicker.Value = Convert.ToDateTime(holidayLoadInForm.Rows[holidayRowindex].Cells[2].Value.ToString());
           holidayDaysTextBox.Text = holidayLoadInForm.Rows[holidayRowindex].Cells[3].Value.ToString();
           holidayMonthTextBox.Text = holidayLoadInForm.Rows[holidayRowindex].Cells[4].Value.ToString();



        }

        private void holidayLoadInForm_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void holiday_Load(object sender, EventArgs e)
        {
            
            holidaySelectQueary();
        }

       

       

        

        private void holidayInsertBtn_Click_1(object sender, EventArgs e)
        {
            string sqlPro = (@"INSERT INTO Holiday(Holiday_Start_Date,Holiday_End_Date,Holiday_Days,Hoilday_month) VALUES('" + holidayMonthStartDateTimePicker.Value + "','" + holidayMonthEndDateTimePicker.Value+ "','" + holidayDaysTextBox.Text + "','" + holidayMonthTextBox.Text + "') ");

            if (sqlCommon.exeFormInsertFunction(sqlPro))
            {
                holidaySelectQueary();
            }
        }

        private void holidayUpdatetBtn_Click(object sender, EventArgs e)
        {
            string sqlPro = (@" UPDATE Holiday SET Holiday_Start_Date='" + holidayMonthStartDateTimePicker.Value + "',Holiday_End_Date='" + holidayMonthEndDateTimePicker.Value + "' ,Holiday_Days='" + holidayDaysTextBox.Text + "',Hoilday_month='" + holidayMonthTextBox.Text + "' WHERE Holiday_id='" + holidayId + "';");

            if (sqlCommon.exeFormUpdateFunction(sqlPro))
            {
                holidaySelectQueary();
            } 
        }

        private void holidayDeleteBtn_Click(object sender, EventArgs e)
        {
            string sqlPro = (@" DELETE FROM Holiday WHERE Holiday_id='" + holidayId + "'");

            if (sqlCommon.exeFormDeleteFunction(sqlPro))
            {
                holidaySelectQueary();
            }
        }

        private void holidayMonthDateTimePicker_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
