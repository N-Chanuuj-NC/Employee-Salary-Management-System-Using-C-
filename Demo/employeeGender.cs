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
    public partial class employeeGender : Form
    {
        private static SqlConnection sqlCon = new SqlConnection(@"Data Source=DESKTOP-4IR0J3D\SQLEXPRESS;Initial Catalog=PROGRAMMING;Integrated Security=True");
        private string employeeGenderId = " ";

        public employeeGender()
        {
            InitializeComponent();
        }

        private void employeeGenderSelectQueary()
        {
            string sqlPro = (@" Select Gender_id,Gender_name from Employee_gender");

            sqlCommon.exeFormCodeInGridView(sqlPro, employeeGenderLoadInForm);

        }


        private void employeeGenderCellClickArgu(object sender, DataGridViewCellEventArgs e)
        {
            int salaryRowindex = e.RowIndex;
            employeeGenderId = employeeGenderLoadInForm.Rows[salaryRowindex].Cells[0].Value.ToString();
            genderNameTextBox.Text = employeeGenderLoadInForm.Rows[salaryRowindex].Cells[1].Value.ToString();
        }

        private void employeeGender_Load(object sender, EventArgs e)
        {
            employeeGenderSelectQueary();
        }

        private void employeeGenderInsertBtn_Click(object sender, EventArgs e)
        {
            string sqlPro = (@"INSERT INTO Employee_gender(Gender_name) VALUES('" + genderNameTextBox.Text + "')");

            if (sqlCommon.exeFormInsertFunction(sqlPro))
            {
                employeeGenderSelectQueary();
            }
        }

        private void employeeGenderUpdatetBtn_Click(object sender, EventArgs e)
        {
            string sqlPro = (@" UPDATE Employee_gender SET Gender_name='" + genderNameTextBox.Text + "' WHERE Gender_id='" + employeeGenderId + "';");

            if (sqlCommon.exeFormUpdateFunction(sqlPro))
            {
                employeeGenderSelectQueary();
            } 
        }

        private void employeeGenderDeleteBtn_Click(object sender, EventArgs e)
        {
            string sqlPro = (@" DELETE FROM Employee_gender WHERE Gender_id='" + employeeGenderId + "'");

            if (sqlCommon.exeFormDeleteFunction(sqlPro))
            {
                employeeGenderSelectQueary();
            }
        }
    }
}
