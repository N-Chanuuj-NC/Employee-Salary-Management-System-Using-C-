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

namespace Demo
{
    public partial class systemAdmin : UserControl
    {
        private static SqlConnection sqlCon = new SqlConnection(@"Data Source=TILANIKA\SQLEXPRESS;Initial Catalog=PROGRAMMING;Integrated Security=True");
        private string adminId = "";
        public systemAdmin()
        {
            InitializeComponent();
        }

        private void systemAdminLoad()
        {
            string sqlPro = (@"Select Admin_id , Sys_User_name,Sys_User_password,Admin_email,Primary_mobile_no from System_Admin");
            
            sqlCommon.exeFormCodeInGridView(sqlPro,adminLoadInForm);
            
        }
        private void adminUserNameTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void adminUserPasswordTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void adminUserEmailTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void adminUserMobileNoTextBox_TextChanged(object sender, EventArgs e)
        {

        }

       

        

       

        private void systemAdminClearBtn_Click(object sender, EventArgs e)
        {

        }

        private void systemAdmin_Load(object sender, EventArgs e)
        {
            systemAdminLoad();
        }

        private void adminLoadInForm_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void adminCellClickArgu(object sender, DataGridViewCellEventArgs e)
        {
            int adminRowindex = e.RowIndex;
            adminId = adminLoadInForm.Rows[adminRowindex].Cells[0].Value.ToString();
            adminUserNameTextBox.Text = adminLoadInForm.Rows[adminRowindex].Cells[1].Value.ToString();
            adminUserPasswordTextBox.Text = adminLoadInForm.Rows[adminRowindex].Cells[2].Value.ToString();
            adminUserEmailTextBox.Text= adminLoadInForm.Rows[adminRowindex].Cells[3].Value.ToString();
            adminUserMobileNoTextBox.Text = adminLoadInForm.Rows[adminRowindex].Cells[4].Value.ToString();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void systemAdminInsertBtn_Click_1(object sender, EventArgs e)
        {
            string sqlPro = (@"INSERT INTO System_Admin(Sys_User_name,Sys_User_password,Admin_email,Primary_mobile_no) VALUES 
            ('" + adminUserNameTextBox.Text + "','" + adminUserPasswordTextBox.Text + "','" + adminUserEmailTextBox.Text + "','" + adminUserMobileNoTextBox.Text + "')");

            if (sqlCommon.exeFormInsertFunction(sqlPro))
            {
                systemAdminLoad();
            }
        }

        private void systemAdminUpdatetBtn_Click_1(object sender, EventArgs e)
        {
            string sqlPro = (@" UPDATE	System_Admin SET Sys_User_name='" + adminUserNameTextBox.Text + "',Sys_User_password='" + adminUserPasswordTextBox.Text + "',Admin_email='" + adminUserEmailTextBox.Text + "',Primary_mobile_no='" + adminUserPasswordTextBox.Text + "' WHERE Admin_id='" + adminId + "';");

            if (sqlCommon.exeFormUpdateFunction(sqlPro))
            {
                systemAdminLoad();
            }
        }

        private void systemAdminDeleteBtn_Click_1(object sender, EventArgs e)
        {
            string sqlPro = (@"DELETE FROM System_Admin WHERE Admin_id='" + adminId + "'");

            if (sqlCommon.exeFormDeleteFunction(sqlPro))
            {
                systemAdminLoad();
            }
        }

        
       

      
    }
}
