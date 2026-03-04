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
    public partial class leaveType : UserControl
    {
        private static SqlConnection sqlCon = new SqlConnection(@"Data Source=TILANIKA\SQLEXPRESS;Initial Catalog=PROGRAMMING;Integrated Security=True");
        private string leaveTypeId = "";

        public leaveType()
        {
            InitializeComponent();
        }

        private void leaveTypeSelectQueary()
        {
            string sqlPro = (@"Select Leave_type_id,Leave_type_name,Admin_id_fk from Leave_type");

            sqlCommon.exeFormCodeInGridView(sqlPro, leaveTypeLoadInForm);

        }


        private void leaveTypeCellClickArgu(object sender, DataGridViewCellEventArgs e)
        {
            int employeeOverTimeRowindex = e.RowIndex;
            leaveTypeId = leaveTypeLoadInForm.Rows[employeeOverTimeRowindex].Cells[0].Value.ToString();
            leaveTypeNameTextBox.Text = leaveTypeLoadInForm.Rows[employeeOverTimeRowindex].Cells[1].Value.ToString();
            adminNameForLeaveTypeComboBox.SelectedValue = leaveTypeLoadInForm.Rows[employeeOverTimeRowindex].Cells[2].Value.ToString();
        }

        private void leaveType_Load(object sender, EventArgs e)
        {
            ForignKey.adminFK(adminNameForLeaveTypeComboBox);
            leaveTypeSelectQueary();
        }

        private void leaveTypeInsertBtn_Click(object sender, EventArgs e)
        {
            string sqlPro = (@"INSERT INTO Leave_type(Leave_type_name,Admin_id_fk) VALUES('"+leaveTypeNameTextBox.Text+"','"+adminNameForLeaveTypeComboBox.SelectedValue+"')");

            if (sqlCommon.exeFormInsertFunction(sqlPro))
            {
                leaveTypeSelectQueary();
            }
        }

        private void leaveTypeUpdatetBtn_Click(object sender, EventArgs e)
        {
            string sqlPro = (@"UPDATE Leave_type SET Leave_type_name='" + leaveTypeNameTextBox.Text + "' ,Admin_id_fk='" + adminNameForLeaveTypeComboBox.SelectedValue + "'WHERE Leave_type_id='" + leaveTypeId + "';");

            if (sqlCommon.exeFormUpdateFunction(sqlPro))
            {
                leaveTypeSelectQueary();
            } 
        }

        private void leaveTypeDeleteBtn_Click(object sender, EventArgs e)
        {
            string sqlPro = (@"DELETE FROM Leave_type WHERE Leave_type_id='" + leaveTypeId + "'");

            if (sqlCommon.exeFormDeleteFunction(sqlPro))
            {
                leaveTypeSelectQueary();
            }
        }

        private void leaveTypeInsertBtn_Click_1(object sender, EventArgs e)
        {

        }
    }
}
