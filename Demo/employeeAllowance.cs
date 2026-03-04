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
    public partial class employeeAllowance : Form
    {
        private static SqlConnection sqlCon = new SqlConnection(@"Data Source=DESKTOP-4IR0J3D\SQLEXPRESS;Initial Catalog=PROGRAMMING;Integrated Security=True");
        private string employeeAllowanceId = "";

        public employeeAllowance()
        {
            InitializeComponent();
        }
        private void employeeAllowanceSelectQueary()
        {
            string sqlPro = (@"Select Allowance_id,Allowance_amount, Emp_id_fk from Allowance ");

            sqlCommon.exeFormCodeInGridView(sqlPro, employeeAllowanceLoadInForm);

        }

        private void employeeAllowanceCellClickArgu(object sender, DataGridViewCellEventArgs e)
        {
            int employeeAllowanceRowindex = e.RowIndex;
            employeeAllowanceId = employeeAllowanceLoadInForm.Rows[employeeAllowanceRowindex].Cells[0].Value.ToString();
            allowanceAmountTextBox.Text = employeeAllowanceLoadInForm.Rows[employeeAllowanceRowindex].Cells[1].Value.ToString();
            empNameForAllowanceComboBox.SelectedValue = employeeAllowanceLoadInForm.Rows[employeeAllowanceRowindex].Cells[2].Value.ToString();
        }

        private void employeeAllowance_Load(object sender, EventArgs e)
        {
            ForignKey.empFK(empNameForAllowanceComboBox);
            employeeAllowanceSelectQueary();
        }

        private void employeeAllowanceInsertBtn_Click(object sender, EventArgs e)
        {
            string sqlPro = (@"INSERT INTO Allowance(Allowance_amount,Emp_id_fk) VALUES("+allowanceAmountTextBox.Text+",'"+empNameForAllowanceComboBox.SelectedValue+"');");

            if (sqlCommon.exeFormInsertFunction(sqlPro))
            {
                employeeAllowanceSelectQueary();
            }
        }

        private void employeeAllowanceUpdatetBtn_Click(object sender, EventArgs e)
        {
            string sqlPro = (@"UPDATE Allowance SET Allowance_amount='"+allowanceAmountTextBox.Text+"',Emp_id_fk='"+empNameForAllowanceComboBox.SelectedValue+"' WHERE Allowance_id='"+ employeeAllowanceId+"';");

            if (sqlCommon.exeFormUpdateFunction(sqlPro))
            {
                employeeAllowanceSelectQueary();
            }   
        }

        private void employeeAllowanceDeleteBtn_Click(object sender, EventArgs e)
        {
            string sqlPro = (@"DELETE FROM Allowance WHERE Allowance_id='" + employeeAllowanceId + "'");

            if (sqlCommon.exeFormDeleteFunction(sqlPro))
            {
                employeeAllowanceSelectQueary();
            }
        }
    }
}
