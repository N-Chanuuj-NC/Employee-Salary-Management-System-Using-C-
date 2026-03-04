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
    public partial class employeeAbsent : Form
    {
        private static SqlConnection sqlCon = new SqlConnection(@"Data Source=DESKTOP-4IR0J3D\SQLEXPRESS;Initial Catalog=PROGRAMMING;Integrated Security=True");
        private string employeeAbsentId = "";
        public employeeAbsent()
        {
            InitializeComponent();
        }

        private void employeeAbsentSelectQueary()
        {
            string sqlPro = (@"Select Absent_id,Absent_day,Emp_id_fk  from Emp_Absent");

            sqlCommon.exeFormCodeInGridView(sqlPro, employeeAbsentLoadInForm);

        }

        private void employeeAbsent_Load(object sender, EventArgs e)
        {
            ForignKey.empFK(empNameForAbsentComboBox);
            employeeAbsentSelectQueary();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void employeeAbsentCellClickArgu(object sender, DataGridViewCellEventArgs e)
        {
            int employeeAbentRowindex = e.RowIndex; 
            employeeAbsentId = employeeAbsentLoadInForm.Rows[employeeAbentRowindex].Cells[0].Value.ToString();
            absentDayDateTimePicker.Value = Convert.ToDateTime(employeeAbsentLoadInForm.Rows[employeeAbentRowindex].Cells[1].Value.ToString());
            //noOfAbsentTextBox.Text = employeeAbsentLoadInForm.Rows[employeeAbentRowindex].Cells[2].Value.ToString();
            empNameForAbsentComboBox.SelectedValue = employeeAbsentLoadInForm.Rows[employeeAbentRowindex].Cells[2].Value.ToString();

        }

        private void employeeAbsentInsertBtn_Click(object sender, EventArgs e)
        {
            string sqlPro = (@"INSERT INTO Emp_Absent(Absent_day,Emp_id_fk) VALUES('"+absentDayDateTimePicker.Value+"','"+empNameForAbsentComboBox.SelectedValue+"')");

            if (sqlCommon.exeFormInsertFunction(sqlPro))
            {
                employeeAbsentSelectQueary();
            }
        }

        private void employeeAbsentLoadInForm_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void employeeAbsentUpdatetBtn_Click(object sender, EventArgs e)
        {
            string sqlPro = (@"UPDATE Emp_Absent SET Absent_day='" + absentDayDateTimePicker.Value + /*"', NO_of_absent='" + noOfAbsentTextBox.Text + */"',Emp_id_fk='" + empNameForAbsentComboBox.SelectedValue + "' WHERE Absent_id='" + employeeAbsentId + "';");

            if (sqlCommon.exeFormUpdateFunction(sqlPro))
            {
                employeeAbsentSelectQueary();
            }
        }

        private void employeeAbsentDeleteBtn_Click(object sender, EventArgs e)
        {
            string sqlPro = (@"DELETE FROM Emp_Absent WHERE Absent_id='" + employeeAbsentId + "'");

            if (sqlCommon.exeFormClearFunction(sqlPro))
            {
                employeeAbsentSelectQueary();
            }
        }

        private void empNameForAbsentComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void employeeAbsentClearBtn_Click(object sender, EventArgs e)
        {

        }

        private void noOfAbsentTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void absentDayDateTimePicker_ValueChanged(object sender, EventArgs e)
        {

        }

       
    }
}
