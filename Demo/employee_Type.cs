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
    public partial class employee_Type : UserControl
    {
        private static SqlConnection sqlCon = new SqlConnection(@"Data Source=TILANIKA\SQLEXPRESS;Initial Catalog=PROGRAMMING;Integrated Security=True");
        private string employeeTypeId = "";
        public employee_Type()
        {
            InitializeComponent();
        }

        private void employeeTypeLoad()
        {
            string sqlPro = (@"select Emp_type_id,Emp_type  from  Employee_type");

            sqlCommon.exeFormCodeInGridView(sqlPro, employeeTypeLoadInForm);

        }

        private void employeeTypeCellClickArgu(object sender, DataGridViewCellEventArgs e)
        {
            int employeeTypeRowindex = e.RowIndex;
            employeeTypeId = employeeTypeLoadInForm.Rows[employeeTypeRowindex].Cells[0].Value.ToString();
            empTypeNameTextBox.Text = employeeTypeLoadInForm.Rows[employeeTypeRowindex].Cells[1].Value.ToString();
           
        }

        private void employeeTypeInsertBtn_Click(object sender, EventArgs e)
        {
            
        }

        private void employeeTypeLoadInForm_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void employee_Type_Load(object sender, EventArgs e)
        {
            employeeTypeLoad();
        }

       
       

        private void employeeTypeInsertBtn_Click_1(object sender, EventArgs e)
        {
            string sqlPro = (@"INSERT INTO Employee_type(Emp_type) VALUES ('" + empTypeNameTextBox.Text + "')");

            if (sqlCommon.exeFormInsertFunction(sqlPro))
            {
                employeeTypeLoad();
            }
        }

        private void employeeTypeUpdatetBtn_Click_1(object sender, EventArgs e)
        {
            string sqlPro = (@" UPDATE	Employee_type SET Emp_type='" + empTypeNameTextBox.Text + "' WHERE Admin_id='" + employeeTypeId + "';");

            if (sqlCommon.exeFormUpdateFunction(sqlPro))
            {
                employeeTypeLoad();
            }
        }

        private void employeeTypeDeleteBtn_Click_1(object sender, EventArgs e)
        {
            string sqlPro = (@"DELETE FROM Employee_type WHERE Admin_id='" + employeeTypeId + "'");

            if (sqlCommon.exeFormDeleteFunction(sqlPro))
            {
                employeeTypeLoad();
            }
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void employeeLeaveLoadInForm_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void employeeTypeLoadInForm_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void employeeTypeClearBtn_Click(object sender, EventArgs e)
        {

        }

        private void fileSystemWatcher1_Changed(object sender, System.IO.FileSystemEventArgs e)
        {

        }

        private void empTypeNameTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        
    }
}
