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
    public partial class salary : UserControl
    {
        private static SqlConnection sqlCon = new SqlConnection(@"Data Source=TILANIKA\SQLEXPRESS;Initial Catalog=PROGRAMMING;Integrated Security=True");
        private string salaryId = " ";

        public salary()
        {
            InitializeComponent();
        }

        private void salarySelectQueary()
        {
            string sqlPro = (@" Select Salary_id,Salary_issue_date,Base_pay_value,Started_Date,End_date,Gross_pay_value,No_pay_value,Emp_id_fk,Holiday_fk from Salary");

            sqlCommon.exeFormCodeInGridView(sqlPro, salaryLoadInForm);

        }

        private void employeeSelectCalculatioSelectQueary()
        {
            string sqlPro = (@"SELECT
                            emp.Emp_id,
                            emp.Emp_monthly_salary,
                            emp.Emp_allowance,
                            emp.overtime_rates_hourly,
                            Attendance.No_of_overtime AS 'Total_No_of_overtime' ,
                            Attendance.Attendance_Count AS 'Total No of Attendance',
                            holiday.Holiday_Count AS 'Total No of Holiday',
                            employee_leave.Leave_Count AS 'Total No of Employee_leave',
                            settings.Date_range,
                            settings.Salary_cycle_end_date,
                            G_TAX.Tax_percentage
                        FROM
                            (SELECT Emp_id, Emp_monthly_salary,Emp_allowance,overtime_rates_hourly FROM Employee WHERE Emp_id = '" + empNameForSalaryPayRollComboBox.SelectedValue + "') AS emp," +
                            "(SELECT sum(Over_time_rate)AS No_of_overtime ,COUNT(*) AS Attendance_Count FROM Employee_attendance WHERE Attendance_date BETWEEN '" + monthStartDateDateTimePicker.Value + "' AND '" + monthEndDateDateTimePicker.Value + "' AND Emp_id_fk = '" + empNameForSalaryPayRollComboBox.SelectedValue + "') AS Attendance," +
                            "(SELECT Holiday_Days AS Holiday_Count FROM Holiday WHERE Holiday_Start_Date='" + monthStartDateDateTimePicker.Value + "' AND Holiday_End_Date= '" + monthEndDateDateTimePicker.Value + "') AS holiday," +
                            "(SELECT COUNT(*) AS Leave_Count FROM Employee_leave WHERE Emp_leave_date BETWEEN '" + monthStartDateDateTimePicker.Value + "' AND '" + monthEndDateDateTimePicker.Value + "' AND Emp_id_fk = '" + empNameForSalaryPayRollComboBox.SelectedValue + "') AS employee_leave," +
                            "(SELECT Date_range,Salary_cycle_end_date FROM Settings WHERE Admin_id_fk = '" + adminNameForSalaryPayRollComboBox.SelectedValue + "') AS settings," +
                            "(SELECT Tax_percentage  FROM Government_TAX ) AS G_TAX;");

            sqlCommon.exeFormCodeInGridView(sqlPro, basePayDataLoadInForm);

        }



        

        private void salaryCellClickArgu(object sender, DataGridViewCellEventArgs e)
        {
            int salaryRowindex = e.RowIndex;
            salaryId = salaryLoadInForm.Rows[salaryRowindex].Cells[0].Value.ToString();
            SalaryIsuueDateDateTimePicker.Value = Convert.ToDateTime(salaryLoadInForm.Rows[salaryRowindex].Cells[1].Value.ToString());
            basePayValueLabel.Text = salaryLoadInForm.Rows[salaryRowindex].Cells[2].Value.ToString();
            startedDateTimeLabel.Text = salaryLoadInForm.Rows[salaryRowindex].Cells[3].Value.ToString();
            endDateTimeLabel.Text = salaryLoadInForm.Rows[salaryRowindex].Cells[4].Value.ToString();
            grossPayValueLabel.Text = salaryLoadInForm.Rows[salaryRowindex].Cells[5].Value.ToString();
            noPayValueLabel.Text = salaryLoadInForm.Rows[salaryRowindex].Cells[6].Value.ToString();
            empNameForSalaryPayRollComboBox.SelectedValue = salaryLoadInForm.Rows[salaryRowindex].Cells[7].Value.ToString();
            monthNameForSalaryPayRollComboBox.SelectedValue = salaryLoadInForm.Rows[salaryRowindex].Cells[8].Value.ToString();
            
           
        }

        private void basePayCellClickArgu(object sender, DataGridViewCellEventArgs e)
        {
            int basePayRowindex = e.RowIndex;
            empNameForSalaryPayRollComboBox.SelectedValue = basePayDataLoadInForm.Rows[basePayRowindex].Cells[0].Value.ToString();
            employeeMonthlySalaryLabel.Text = basePayDataLoadInForm.Rows[basePayRowindex].Cells[1].Value.ToString();
            employeeAllowanceLabel.Text = basePayDataLoadInForm.Rows[basePayRowindex].Cells[2].Value.ToString();
            overTimeRatesHourlyLabel.Text = basePayDataLoadInForm.Rows[basePayRowindex].Cells[3].Value.ToString();
            employeeOverTimeLabel.Text = basePayDataLoadInForm.Rows[basePayRowindex].Cells[4].Value.ToString();
            employeeAttendanceLabel.Text = basePayDataLoadInForm.Rows[basePayRowindex].Cells[5].Value.ToString();
            holidaysInMonthLabel.Text = basePayDataLoadInForm.Rows[basePayRowindex].Cells[6].Value.ToString();
            employeeLeaveLabel.Text = basePayDataLoadInForm.Rows[basePayRowindex].Cells[7].Value.ToString();
            rangeOfDateCycleLabel.Text = basePayDataLoadInForm.Rows[basePayRowindex].Cells[8].Value.ToString();
            SalaryIsuueDateDateTimePicker.Value = Convert.ToDateTime(basePayDataLoadInForm.Rows[basePayRowindex].Cells[9].Value.ToString());
            taxPercentageLabel.Text = basePayDataLoadInForm.Rows[basePayRowindex].Cells[10].Value.ToString();

        }
        private void salary_Load(object sender, EventArgs e)
        {
            ForignKey.adminFK(adminNameForSalaryPayRollComboBox);
            ForignKey.empFK(empNameForSalaryPayRollComboBox);
            ForignKey.holidayFK(monthNameForSalaryPayRollComboBox);
            salarySelectQueary();
            
        }

        

        

        

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        

        private void salaryInsertBtn_Click_1(object sender, EventArgs e)
        {
            baseSalaryCalculationProcess();
            noPaySalaryCalculationProcess();
            grossPaySalaryCalculationProcess();


            
           

            //Taken_leave_range
            string sqlPro2 = (@"INSERT INTO Taken_leave_range(Leave_started_date,Leave_end_date,NO_taken_leave,Emp_id_fk) VALUES('" + startedDateTimeLabel.Text + "','" + endDateTimeLabel.Text + "','" + employeeLeaveLabel.Text + "','" + empNameForSalaryPayRollComboBox.SelectedValue + "')");

            sqlCommon.exeFormInsertFunction(sqlPro2);
            MessageBox.Show("Data inserted sucessfully in Taken_leave_range");

            //Taken_absent_range
            string sqlPro3 = (@"INSERT INTO Taken_absent_range(Absent_started_date,Absent_end_date,NO_taken_absent,Emp_id_fk) VALUES('" + startedDateTimeLabel.Text + "','" + endDateTimeLabel.Text + "','" + totalNoOfAbsentLabel.Text+ "','" + empNameForSalaryPayRollComboBox.SelectedValue + "')");

            sqlCommon.exeFormInsertFunction(sqlPro3);
            MessageBox.Show("Data inserted sucessfully in Taken_absent_range");

            //Salary

            string sqlPro = (@"INSERT INTO Salary(Salary_issue_date,Base_pay_value,Started_Date,End_date,Gross_pay_value,No_pay_value,Emp_id_fk,Holiday_fk) VALUES('" + SalaryIsuueDateDateTimePicker.Value + "','" + basePayValueLabel.Text + "','" + startedDateTimeLabel.Text + "','" + endDateTimeLabel.Text + "','" + grossPayValueLabel.Text + "','" + noPayValueLabel.Text + "','" + empNameForSalaryPayRollComboBox.SelectedValue + "','" + monthNameForSalaryPayRollComboBox.SelectedValue + "') ");

            if (sqlCommon.exeFormInsertFunction(sqlPro))
            {
                salarySelectQueary();
            }


        }

       

       


        private void baseSalaryCalculationProcess()
        {
            decimal monthy_Salary = Convert.ToDecimal(employeeMonthlySalaryLabel.Text);
            decimal allowance = Convert.ToDecimal(employeeAllowanceLabel.Text);
            decimal over_Time_Rate = Convert.ToDecimal(overTimeRatesHourlyLabel.Text);
            decimal total_overtimes = Convert.ToDecimal(employeeOverTimeLabel.Text);

            basePayValueLabel.Text = Convert.ToString((monthy_Salary + allowance) + (over_Time_Rate * total_overtimes));
        }

        private void noPaySalaryCalculationProcess()
        {
            decimal monthy_Salary = Convert.ToDecimal(employeeMonthlySalaryLabel.Text);
            decimal salary_Date_Range = Convert.ToDecimal(rangeOfDateCycleLabel.Text);

            decimal no_Working_Days = Convert.ToDecimal(rangeOfDateCycleLabel.Text);
            decimal employee_Worked_Days = Convert.ToDecimal(employeeAttendanceLabel.Text);
            decimal no_Holidays = Convert.ToDecimal(holidaysInMonthLabel.Text);
            decimal no_Of_Employee_Leave = Convert.ToDecimal(employeeLeaveLabel.Text);

            decimal no_Of_absent = no_Working_Days - (employee_Worked_Days + no_Holidays + no_Of_Employee_Leave);

            MessageBox.Show(no_Of_absent.ToString());

            noPayValueLabel.Text = Convert.ToString((monthy_Salary / salary_Date_Range) * no_Of_absent);
            totalNoOfAbsentLabel.Text = (no_Of_absent).ToString();
        }

        private void grossPaySalaryCalculationProcess()
        {

            decimal bass_pay = Convert.ToDecimal(basePayValueLabel.Text);
            decimal no_pay = Convert.ToDecimal(noPayValueLabel.Text);
            decimal tax = Convert.ToDecimal(taxPercentageLabel.Text);

            MessageBox.Show(tax.ToString());
            grossPayValueLabel.Text = Convert.ToString(bass_pay - (no_pay + (bass_pay * (tax / 100))));
        }

        private void salaryLoadInForm_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void findEmployeeDetailsForBasePayBtn_Click(object sender, EventArgs e)
        {
            employeeSelectCalculatioSelectQueary();
            startedDateTimeLabel.Text = monthStartDateDateTimePicker.Value.ToString();
            endDateTimeLabel.Text = monthEndDateDateTimePicker.Value.ToString();
        }

        private void salaryDeleteBtn_Click_1(object sender, EventArgs e)
        {
            string sqlPro = (@" DELETE FROM Salary WHERE Salary_id='" + salaryId + "'");

            if (sqlCommon.exeFormDeleteFunction(sqlPro))
            {
                salarySelectQueary();
            }
        }

        private void salaryUpdatetBtn_Click(object sender, EventArgs e)
        {
            string sqlPro = (@" UPDATE Salary SET Salary_issue_date='" + salaryIssueDateLabel.Text + "' ,Base_pay_value='" + basePayValueLabel.Text + "',Started_Date='" + startedDateTimeLabel.Text + "',End_date='" + endDateTimeLabel.Text + "' ,Gross_pay_value='" + grossPayValueLabel.Text + "',No_pay_value='" + noPayValueLabel.Text + "',Emp_id_fk='" + empNameForSalaryPayRollComboBox.SelectedValue + "',Holiday_fk='" + monthNameForSalaryPayRollComboBox.SelectedValue + "' WHERE Salary_id='" + salaryId + "';");

            if (sqlCommon.exeFormUpdateFunction(sqlPro))
            {
                salarySelectQueary();
            } 
        }

        private void label12_Click_1(object sender, EventArgs e)
        {

        }
    }
}

//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;




//using System.Data.SqlClient;
//using Programme_assignment;

//using tableForignKeys;


//namespace Demo
//{
//    public partial class salaryPayRoll : Form
//    {
//        private static SqlConnection sqlCon = new SqlConnection(@"Data Source=DESKTOP-4IR0J3D\SQLEXPRESS;Initial Catalog=PROGRAMMING;Integrated Security=True");
//        //private string employeeId = "";

//        public salaryPayRoll()
//        {
//            InitializeComponent();
//        }

//        private void basePaySelectQueary()
//        {
//            string sqlPro = (@"SELECT
//                            emp.Emp_id,
//                            emp.Emp_monthly_salary,
//                            emp.Emp_allowance,
//                            emp.overtime_rates_hourly,
//                            Attendance.No_of_overtime AS 'Total_No_of_overtime' ,
//                            Attendance.Attendance_Count AS 'Total No of Attendance',
//                            holiday.Holiday_Count AS 'Total No of Holiday',
//                            employee_leave.Leave_Count AS 'Total No of Employee_leave',
//                            settings.Date_range,
//                            G_TAX.Tax_percentage
//                        FROM
//                            (SELECT Emp_id, Emp_monthly_salary,Emp_allowance,overtime_rates_hourly FROM Employee WHERE Emp_id = '" + empNameForSalaryPayRollComboBox.SelectedValue +"') AS emp,"+
//                            "(SELECT sum(Over_time_rate)AS No_of_overtime ,COUNT(*) AS Attendance_Count FROM Employee_attendance WHERE Attendance_date BETWEEN '"+monthStartDateDateTimePicker.Value+"' AND '"+ monthEndDateDateTimePicker.Value+"' AND Emp_id_fk = '"+empNameForSalaryPayRollComboBox.SelectedValue +"') AS Attendance,"+
//                            "(SELECT Sum(Holiday_Days) AS Holiday_Count FROM Holiday WHERE Holiday_Date BETWEEN '"+monthStartDateDateTimePicker.Value+"' AND '"+ monthEndDateDateTimePicker.Value+"') AS holiday,"+
//                            "(SELECT COUNT(*) AS Leave_Count FROM Employee_leave WHERE Emp_leave_date BETWEEN '"+monthStartDateDateTimePicker.Value+"' AND '"+ monthEndDateDateTimePicker.Value+"' AND Emp_id_fk = '"+empNameForSalaryPayRollComboBox.SelectedValue +"') AS employee_leave,"+
//                            "(SELECT Date_range FROM Settings) AS settings,"+
//                            "(SELECT Tax_percentage  FROM Government_TAX ) AS G_TAX;;  ");

//            sqlCommon.exeFormCodeInGridView(sqlPro, basePayDataLoadInForm);

//        }



//        private void basePayCellClickArgu(object sender, DataGridViewCellEventArgs e)
//        {
//            int basePayRowindex = e.RowIndex;
//            empNameForSalaryPayRollComboBox.SelectedValue = basePayDataLoadInForm.Rows[basePayRowindex].Cells[0].Value.ToString();
//            employeeMonthlySalaryLabel.Text = basePayDataLoadInForm.Rows[basePayRowindex].Cells[1].Value.ToString();
//            employeeAllowanceLabel.Text = basePayDataLoadInForm.Rows[basePayRowindex].Cells[2].Value.ToString();
//            overTimeRatesHourlyLabel.Text = basePayDataLoadInForm.Rows[basePayRowindex].Cells[3].Value.ToString();
//            employeeOverTimeLabel.Text = basePayDataLoadInForm.Rows[basePayRowindex].Cells[4].Value.ToString();
//            employeeAttendanceLabel.Text = basePayDataLoadInForm.Rows[basePayRowindex].Cells[5].Value.ToString();
//            holidaysInMonthLabel.Text = basePayDataLoadInForm.Rows[basePayRowindex].Cells[6].Value.ToString();
//            employeeLeaveLabel.Text = basePayDataLoadInForm.Rows[basePayRowindex].Cells[7].Value.ToString();
//            rangeOfDateCycleLabel.Text = basePayDataLoadInForm.Rows[basePayRowindex].Cells[8].Value.ToString();
//            taxPercentageLabel.Text = basePayDataLoadInForm.Rows[basePayRowindex].Cells[9].Value.ToString();

//        }


//        private void salaryPayRoll_Load(object sender, EventArgs e)
//        {
//            ForignKey.empFK(empNameForSalaryPayRollComboBox);
//            a
//        }

//        private void calculationForBasePayBtn_Click(object sender, EventArgs e)
//        {

//            //string monthlySalary = (@"select  Emp_monthly_salary  from Employee where Emp_id ='" + empNameForSalaryPayRollComboBox.SelectedValue + "'");
//            //string allowances = (@"select Emp_allowance  from Employee where Emp_id ='" + empNameForSalaryPayRollComboBox.SelectedValue + "'");
//            //string overTimeRate = (@"select overtime_rates_hourly  from Employee where Emp_id ='" + empNameForSalaryPayRollComboBox.SelectedValue + "'");
//            //string overTimeHours = (@"select sum(Over_time_rate) from Employee_attendance where Attendance_date between '6/1/2023' and '6/30/2023' and Emp_id_fk='" + empNameForSalaryPayRollComboBox.SelectedValue + "'");

//            //SqlCommand sqlCode1 = new SqlCommand(monthlySalary, sqlCon);
//            ////SqlCommand sqlCode2 = new SqlCommand(allowances, sqlCon);
//            ////SqlCommand sqlCode3 = new SqlCommand(overTimeRate, sqlCon);
//            ////SqlCommand sqlCode4 = new SqlCommand(overTimeHours, sqlCon);

//            //int rowsUpdateStatus1 = sqlCode1.ExecuteNonQuery();
//            ////int rowsUpdateStatus2 = sqlCode2.ExecuteNonQuery();
//            ////int rowsUpdateStatus3 = sqlCode3.ExecuteNonQuery();
//            ////int rowsUpdateStatus4 = sqlCode4.ExecuteNonQuery();

//            //DataView sqlDataTable1 = new DataView();

//            baseSalaryCalculationProcess();
//            noPaySalaryCalculationProcess();
//            grossPaySalaryCalculationProcess();


//            //Salary
//           // string sqlPro = (@"INSERT INTO Salary(Salary_issue_date,Base_pay_value,Started_Date,End_date,Gross_pay_value,No_pay_value,Emp_id_fk,Total_no_of_Holidays) VALUES('" + monthEndDateDateTimePicker.Value + "','" + basePayValueLabel.Text + "','" + monthStartDateDateTimePicker.Value + "','" + monthEndDateDateTimePicker.Value + "','" + grossPayValueLabel.Text + "','" + noPayValueLabel.Text + "','" + empNameForSalaryPayRollComboBox.SelectedValue + "','" + holidaysInMonthLabel.Text + "') ");

//            //sqlCommon.exeFormInsertFunction(sqlPro);
//            //MessageBox.Show("Data inserted sucessfully in Salary");

//            //Taken_leave_range
//            string sqlPro2 = (@"INSERT INTO Taken_leave_range(Leave_started_date,Leave_end_date,NO_taken_leave,Emp_id_fk) VALUES('" + leaveStartedDateDateTimePicker.Value + "','" + leaveEndDateDateTimePicker.Value + "','" + nOTakenLeaveLabel.Text + "','" + employeeNameFortakenLeaveComboBox.SelectedValue + "')");

//            sqlCommon.exeFormInsertFunction(sqlPro2);
//            MessageBox.Show("Data inserted sucessfully in Taken_leave_range");

//            //Taken_absent_range
//            string sqlPro3 = (@"INSERT INTO Taken_absent_range(Absent_started_date,Absent_end_date,NO_taken_absent,Emp_id_fk) VALUES('" + absentStartedDateDateTimePicker.Value + "','" + absentEndDateDateTimePicker.Value + "','" + nOTakenAbsentLabel.Text + "','" + employeeNameForTakenAbsentComboBox.SelectedValue + "')");

//            sqlCommon.exeFormInsertFunction(sqlPro3);
//            MessageBox.Show("Data inserted sucessfully in Taken_absent_range");






//        }

//        private void findEmployeeDetailsForBasePayBtn_Click(object sender, EventArgs e)
//        {
//            basePaySelectQueary();
//        }

//        private void monthStartDateDateTimePicker_ValueChanged(object sender, EventArgs e)
//        {

//        }

//        private void label8_Click(object sender, EventArgs e)
//        {

//        }

//        private void baseSalaryCalculationProcess()
//        {
//            decimal monthy_Salary = Convert.ToDecimal(employeeMonthlySalaryLabel.Text);
//            decimal allowance = Convert.ToDecimal(employeeAllowanceLabel.Text);
//            decimal over_Time_Rate = Convert.ToDecimal(overTimeRatesHourlyLabel.Text);
//            decimal total_overtimes = Convert.ToDecimal(employeeOverTimeLabel.Text);

//            basePayValueLabel.Text = Convert.ToString((monthy_Salary + allowance) + (over_Time_Rate * total_overtimes));
//        }

//        private void noPaySalaryCalculationProcess()
//        {
//            decimal monthy_Salary = Convert.ToDecimal(employeeMonthlySalaryLabel.Text);
//            decimal salary_Date_Range = Convert.ToDecimal(rangeOfDateCycleLabel.Text);

//            decimal no_Working_Days = Convert.ToDecimal(rangeOfDateCycleLabel.Text);
//            decimal employee_Worked_Days =  Convert.ToDecimal(employeeAttendanceLabel.Text);
//            decimal no_Holidays =  Convert.ToDecimal(holidaysInMonthLabel.Text);
//            decimal no_Of_Employee_Leave =  Convert.ToDecimal(employeeLeaveLabel.Text);

//            decimal no_Of_absent = no_Working_Days - (employee_Worked_Days + no_Holidays + no_Of_Employee_Leave);
//            MessageBox.Show(no_Of_absent.ToString());

//            noPayValueLabel.Text = Convert.ToString((monthy_Salary/salary_Date_Range)*no_Of_absent);
//        }

//        private void grossPaySalaryCalculationProcess()
//        {

//            decimal bass_pay = Convert.ToDecimal(basePayValueLabel.Text);
//            decimal no_pay = Convert.ToDecimal(noPayValueLabel.Text);
//            decimal tax = Convert.ToDecimal(taxPercentageLabel.Text);

//            MessageBox.Show(tax.ToString());
//           grossPayValueLabel.Text = Convert.ToString(bass_pay  - (no_pay+(bass_pay * (tax/100))));
//        }



//    }
//}
