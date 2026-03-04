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
    public partial class systemSetting : UserControl
    {
        private static SqlConnection sqlCon = new SqlConnection(@"  Data Source=TILANIKA\SQLEXPRESS;Initial Catalog=PROGRAMMING;Integrated Security=True");
        private string systemSettingId = "";
        
        
       

        public systemSetting()
        {
            InitializeComponent();
        }

        private void systemSettingSelectQueary()
        {
            string sqlPro = (@"Select Setting_id,Date_range,Salary_cycle_begin_date,Salary_cycle_end_date,Admin_id_fk from Settings");

            sqlCommon.exeFormCodeInGridView(sqlPro, systemSettingLoadInForm);

        }

        

        private void systemSettingCellClickArgu(object sender, DataGridViewCellEventArgs e)
        {
            int systemSettingRowindex = e.RowIndex;
            systemSettingId = systemSettingLoadInForm.Rows[systemSettingRowindex].Cells[0].Value.ToString();
            dayRangeLabel .Text= systemSettingLoadInForm.Rows[systemSettingRowindex].Cells[1].Value.ToString();
            salaryCycleBeginDateDateTimePicker.Value = Convert.ToDateTime(systemSettingLoadInForm.Rows[systemSettingRowindex].Cells[2].Value.ToString());
            salaryCycleEndDateDateTimePicker.Value = Convert.ToDateTime(systemSettingLoadInForm.Rows[systemSettingRowindex].Cells[3].Value.ToString());
            adminnameForSystemSettingComboBox.SelectedValue = systemSettingLoadInForm.Rows[systemSettingRowindex].Cells[4].Value.ToString();
        }

        private void systemSetting_Load(object sender, EventArgs e)
        {
            ForignKey.adminFK(adminnameForSystemSettingComboBox);
            systemSettingSelectQueary();
        }
         
         private void  calculation()
        {
            //DateTime timepickerStartDate = salaryCycleBeginDateDateTimePicker.Value;
            //DateTime timepickerEndDate = salaryCycleEndDateDateTimePicker.Value;
            //string labelRange = dayRangeLabel.Text;

            DateTime beginDate = salaryCycleBeginDateDateTimePicker.Value.Date;
            DateTime endDate = salaryCycleEndDateDateTimePicker.Value.Date;
            int dayRange = ((TimeSpan)(endDate - beginDate)).Days;

            dayRangeLabel.Text = dayRange.ToString();

        }

        

        private void systemSettingInsertBtn_Click(object sender, EventArgs e)
        {
            calculation();

            string sqlPro = (@"INSERT INTO Settings(Date_range,Salary_cycle_begin_date,Salary_cycle_end_date,Admin_id_fk) VALUES('" + dayRangeLabel.Text + "','" + salaryCycleBeginDateDateTimePicker.Value + "','" + salaryCycleEndDateDateTimePicker.Value + "','" + adminnameForSystemSettingComboBox.SelectedValue + "')");

            if (sqlCommon.exeFormInsertFunction(sqlPro))
            {
                systemSettingSelectQueary();
            }
        }

        private void systemSettingUpdatetBtn_Click(object sender, EventArgs e)
        {
            calculation();
            string sqlPro = (@"UPDATE Settings SET Date_range='" + dayRangeLabel.Text + "',Salary_cycle_begin_date='" + salaryCycleBeginDateDateTimePicker.Value + "',Salary_cycle_end_date='" + salaryCycleEndDateDateTimePicker.Value + "',Admin_id_fk='" + adminnameForSystemSettingComboBox.SelectedValue + "' WHERE Setting_id='" + systemSettingId + "';");

            if (sqlCommon.exeFormUpdateFunction(sqlPro))
            {
                systemSettingSelectQueary();
            }
        }

        private void systemSettingDeleteBtn_Click(object sender, EventArgs e)
        {
            string sqlPro = (@"DELETE FROM Settings WHERE Setting_id='" + systemSettingId + "'");

            if (sqlCommon.exeFormDeleteFunction(sqlPro))
            {
                systemSettingSelectQueary();
            }
        }

        private void systemSettingClearBtn_Click(object sender, EventArgs e)
        {
            string sqlPro = (@"TRUNCATE TABLE Taken_leave_range");

            if (sqlCommon.exeFormClearFunction(sqlPro))
            {
                systemSettingSelectQueary();
            }
        }

        private void salaryCycleBeginDateDateTimePicker_ValueChanged(object sender, EventArgs e)
        {
        //    if(salaryCycleBeginDateDateTimePicker.Value==)
        }

        private void systemSettingInsertBtn_Click_1(object sender, EventArgs e)
        {

        }
    }
}
