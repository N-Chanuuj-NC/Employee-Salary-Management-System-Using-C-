using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Demmform;

namespace Demo
{
    public partial class homePageForPayRollSystem : Form
    {
        public homePageForPayRollSystem()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void homePageForPayRollSystem_Load(object sender, EventArgs e)
        {

        }

       

        private void homeEmployeeBtn_Click(object sender, EventArgs e)
        {
            common_false();
            employeeFrom1.Visible = true;
            homeTopNameLabel.Text = "Employee ";
        }        

        private void homeEmployeeTypeBtn_Click(object sender, EventArgs e)
        {
            common_false();
            employee_Type2.Visible= true;
            homeTopNameLabel.Text = "Employee Type";
        }

        private void homeEmployeeLeaveBtn_Click(object sender, EventArgs e)
        {
            common_false();
            employeeLeave1.Visible= true;
            homeTopNameLabel.Text = "Employee Leave";
        }

        private void homeEmployeeAttendenceBtn_Click(object sender, EventArgs e)
        {
            common_false();
            employeeAttendance1.Visible= true;
            homeTopNameLabel.Text = "Employee Attendance";
        }

        private void homeEmployeeMobileNoBtn_Click(object sender, EventArgs e)
        {
            common_false();
            employeeMobile1.Visible= true;
            homeTopNameLabel.Text = "Employee Mobile";
        }

        private void homeSalaryBtn_Click(object sender, EventArgs e)
        {
            common_false();
            salary1.Visible= true;
            homeTopNameLabel.Text = "Salary";
        }

        

        private void homeHolidayBtn_Click(object sender, EventArgs e)
        {
            common_false();
            holiday1.Visible= true;
            homeTopNameLabel.Text = "Holiday";
        }

        private void homeLeaveTypeBtn_Click(object sender, EventArgs e)
        {
            common_false();
            leaveType1.Visible= true;
            homeTopNameLabel.Text = "Leave Type";
        }

        private void homeGovernmentTaxBtn_Click(object sender, EventArgs e)
        {
            common_false();
            governmentTax1.Visible= true;
            homeTopNameLabel.Text = "Govenment Tax";
        }

        private void homeSettingsBtn_Click(object sender, EventArgs e)
        {
            common_false();
            systemSetting1.Visible= true;
            homeTopNameLabel.Text = "System Settings";
        }       

        private void homeEmployeeOverTimeBtn_Click(object sender, EventArgs e)
        {
            common_false();
            employeeOverTime1.Visible= true;
            homeTopNameLabel.Text = "Employee Overtime";
        }

        private void homeDashBoardBtn_Click(object sender, EventArgs e)
        {
            common_false();
            grinfindo_dashboard1.Visible = true;
            homeTopNameLabel.Text = "SYSTEM DASHBOARD";            
        }

        private void homeAdminBtn_Click(object sender, EventArgs e)
        {
            common_false();
            systemAdmin1.Visible = true;
            homeTopNameLabel.Text = "Admin";
        }
        private void common_false()
        {
            grinfindo_dashboard1.Visible = false;
            systemAdmin1.Visible= false;
            employeeOverTime1.Visible = false;
            systemSetting1.Visible = false;
            governmentTax1.Visible = false;
            leaveType1.Visible = false;
            holiday1.Visible = false;
            salary1.Visible = false;
            employeeMobile1.Visible = false;
            employeeAttendance1.Visible = false;
            employeeLeave1.Visible = false;
            employee_Type2.Visible = false;
            employeeFrom1.Visible = false;
        }

        private void homeLogOutBtn_Click(object sender, EventArgs e)
        {
            homePageForPayRollSystem home = new homePageForPayRollSystem();
            loginPageForPayRollSystem login = new loginPageForPayRollSystem();

            login.Show();
            

        }

        //private void homeSalaryCalculation_Click(object sender, EventArgs e)
        //{
        //    salaryPayRoll HomeEmp = new salaryPayRoll();
        //    HomeEmp.Show();
        //}






    }
}
