using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

using Programme_assignment;


namespace tableForignKeys
{
    internal class ForignKey
    {

        private static SqlConnection sqlCon = new SqlConnection(@"Data Source=TILANIKA\SQLEXPRESS;Initial Catalog=PROGRAMMING;Integrated Security=True");

        public static void empTypeFK(ComboBox empTypeformComboBox)
        {

            string sqlPro = (@"select Emp_type_id,Emp_type  from  Employee_type");
            sqlCommon.exeFormComboBoxFunction(sqlPro, empTypeformComboBox, "Emp_type_id", "Emp_type");

        }

        public static void empFK(ComboBox empformComboBox)
        {

            string sqlPro = (@"select Emp_id,Emp_first_name  from  Employee");
            sqlCommon.exeFormComboBoxFunction(sqlPro, empformComboBox, "Emp_id", "Emp_first_name");

        }

        public static void adminFK(ComboBox empformComboBox)
        {

            string sqlPro = (@"Select Admin_id,Sys_User_name from System_Admin");
            sqlCommon.exeFormComboBoxFunction(sqlPro, empformComboBox, "Admin_id", "Sys_User_name");

        }

        public static void leaveTypeFK(ComboBox empformComboBox)
        {

            string sqlPro = (@"Select Leave_type_id,Leave_type_name from Leave_type");
            sqlCommon.exeFormComboBoxFunction(sqlPro, empformComboBox, "Leave_type_id", "Leave_type_name");

        }

        public static void holidayFK(ComboBox empformComboBox)
        {

            string sqlPro = (@"Select Holiday_id,Hoilday_month from Holiday");
            sqlCommon.exeFormComboBoxFunction(sqlPro, empformComboBox, "Holiday_id", "Hoilday_month");

        }

        public static void salaryFK(ComboBox empformComboBox)
        {

            string sqlPro = (@"Select Salary_id,Base_pay_value from Salary");
            sqlCommon.exeFormComboBoxFunction(sqlPro, empformComboBox, "Salary_id", "Base_pay_value");

        }

        public static void MonthFK(ComboBox empformComboBox)
        {

            string sqlPro = (@"SELECT Months_Id,Months_Name FROM Pay_Roll_Month");
            sqlCommon.exeFormComboBoxFunction(sqlPro, empformComboBox, "Months_Id", "Months_Name");

        }

        public static void employeeGender(ComboBox empformComboBox)
        {

            string sqlPro = (@"SELECT Gender_id,Gender_name FROM Employee_gender");
            sqlCommon.exeFormComboBoxFunction(sqlPro, empformComboBox, "Months_Id", "Months_Name");

        }
    }
        

}

