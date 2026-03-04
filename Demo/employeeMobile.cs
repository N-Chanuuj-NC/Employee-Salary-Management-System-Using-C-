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
    public partial class employeeMobile : UserControl
    {
        private static SqlConnection sqlCon = new SqlConnection(@"Data Source=TILANIKA\SQLEXPRESS;Initial Catalog=PROGRAMMING;Integrated Security=True");
        private string employeeMobileId = "";

        public employeeMobile()
        {
            InitializeComponent();
        }

        private void employeeMobileSelectQueary()
        {
            string sqlPro = (@"Select Emp_mobile_id,Emp_mobile_no,Emp_id_fk from Employee_mobile");

            sqlCommon.exeFormCodeInGridView(sqlPro, employeeMobileLoadInForm);

        }

        private void employeeMobileCellClickArgu(object sender, DataGridViewCellEventArgs e)
        {
            int employeeMobileRowindex = e.RowIndex;
            employeeMobileId = employeeMobileLoadInForm.Rows[employeeMobileRowindex].Cells[0].Value.ToString();
            empMobileNoTextBox.Text=employeeMobileLoadInForm.Rows[employeeMobileRowindex].Cells[1].Value.ToString();
            empNameForEmpMobileNoComboBox.SelectedValue = employeeMobileLoadInForm.Rows[employeeMobileRowindex].Cells[2].Value.ToString();
        }

        private void employeeMobile_Load(object sender, EventArgs e)
        {
            ForignKey.empFK(empNameForEmpMobileNoComboBox);
            employeeMobileSelectQueary();
        }

        

        

       

        private void employeeMobileInsertBtn_Click_1(object sender, EventArgs e)
        {
            string sqlPro = (@"INSERT INTO Employee_mobile(Emp_mobile_no,Emp_id_fk) VALUES('" + empMobileNoTextBox.Text + "','" + empNameForEmpMobileNoComboBox.SelectedValue + "')");

            if (sqlCommon.exeFormInsertFunction(sqlPro))
            {
                employeeMobileSelectQueary();
            }
        }

        private void employeeMobileUpdatetBtn_Click_1(object sender, EventArgs e)
        {
            string sqlPro = (@"UPDATE Employee_mobile SET Emp_mobile_no='" + empMobileNoTextBox.Text + "' ,Emp_id_fk='" + empNameForEmpMobileNoComboBox.SelectedValue + "'WHERE Emp_mobile_id='" + employeeMobileId + "';");

            if (sqlCommon.exeFormUpdateFunction(sqlPro))
            {
                employeeMobileSelectQueary();
            } 
        }

        private void employeeMobileDeleteBtn_Click_1(object sender, EventArgs e)
        {
            string sqlPro = (@" DELETE FROM Employee_mobile WHERE Emp_mobile_id='" + employeeMobileId + "'");

            if (sqlCommon.exeFormDeleteFunction(sqlPro))
            {
                employeeMobileSelectQueary();
            }
        }
    }
}
