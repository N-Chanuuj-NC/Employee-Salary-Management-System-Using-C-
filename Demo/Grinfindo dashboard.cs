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
using System.Windows.Forms.DataVisualization.Charting;

namespace Demo
{
    public partial class Grinfindo_dashboard : UserControl
    {
        private static SqlConnection sqlCon = new SqlConnection(@"Data Source=TILANIKA\SQLEXPRESS;Initial Catalog=PROGRAMMING;Integrated Security=True");

        public Grinfindo_dashboard()
        {
            InitializeComponent();
        }
        public List<KeyValuePair<string,int>>overtimeList {  get; private set; }
        public List<KeyValuePair<string, int>> attendanceCountList { get; private set; }
        public List<KeyValuePair<string, int>> LeaveCountList { get; private set; }

        private void TotalCount(DateTime StartDate, DateTime EndDate)
        {
            string maletotalcount = (@"SELECT COUNT(*) FROM EMPLOYEE WHERE EMPLOYEE_GENDER ='Male'");
            int male = 0;
            labelFun(maletotalcount, male, dashMaleLabel);

            string femaletotalcount = (@"SELECT COUNT(*) FROM EMPLOYEE WHERE EMPLOYEE_GENDER ='Female'");
            int female = 0;
            labelFun(femaletotalcount, female, dashFemaleLabel);

            string admintotalcount = (@"SELECT COUNT(*) FROM System_Admin");
            int admin = 0;
            labelFun(admintotalcount, admin, dashAdminLabel);

            string holidaytotalcount = (@"SELECT Holiday_Days FROM Holiday WHERE Holiday_Start_Date ='"+ StartDate + "' AND Holiday_End_Date ='" + EndDate+"'");
            int holiday = 0;
            labelFun(holidaytotalcount, holiday, dashHolidaysLabel);
        }

        private void graphcodesforEmpOvertime(DateTime StartDate, DateTime EndDate)
        {
            overtimeList = new List<KeyValuePair<string,int>>();

            string overtimeStr = (@"SELECT Employee.Emp_first_name, Sum(Employee_attendance.Over_time_rate) AS[Total No Of Over Time] From Employee_attendance INNER JOIN Employee ON Employee.Emp_id = Employee_attendance.Emp_id_fk
            where Attendance_date between '"+ StartDate + "' AND '"+ EndDate + "' Group by  Employee.Emp_first_name");

            chartFun(overtimeStr, pieChartForEmployeeOverTime, overtimeList);
        }

        private void graphcodesforEmpAttendance(DateTime StartDate, DateTime EndDate)
        {
            attendanceCountList = new List<KeyValuePair<string, int>>();

            string attendanceStr = (@"SELECT Attendance_date,COUNT(Attendance_id) From Employee_attendance where Attendance_date between '"+ StartDate + "' AND '"+ EndDate + "' Group by Attendance_date");

            chartFun(attendanceStr, totalAttendanceChart, attendanceCountList);
        }

        private void graphcodesforEmpLeave(DateTime StartDate, DateTime EndDate)
        {
            LeaveCountList = new List<KeyValuePair<string, int>>();

            string leaveStr = (@"SELECT Emp_leave_date,COUNT(Leave_id) From Employee_leave where Emp_leave_date between '"+ StartDate + "' AND '"+ EndDate + "' Group by Emp_leave_date");

            chartFun(leaveStr, totalLeaveChart, LeaveCountList);
        }
        private void dashCustomBtn_Click(object sender, EventArgs e)
        {
            dashStartDate.Enabled = true;
            dashEndDate.Enabled = true;
            dashOKBtn.Visible = true;
        }
        private void dashOKBtn_Click(object sender, EventArgs e)
        {

            TotalCount(dashStartDate.Value, dashEndDate.Value);
            graphcodesforEmpOvertime(dashStartDate.Value, dashEndDate.Value);
            graphcodesforEmpAttendance(dashStartDate.Value, dashEndDate.Value);
            graphcodesforEmpLeave(dashStartDate.Value, dashEndDate.Value);

        }
        private void DiaableCustomDates()
        {
            dashStartDate.Enabled = false;
            dashEndDate.Enabled = false;
            dashOKBtn.Visible = false;

        }
        private void Grinfindo_dashboard_Load(object sender, EventArgs e)
        {
            DiaableCustomDates();
            dashStartDate.Value = DateTime.Today.AddDays(-7);
            dashEndDate.Value = DateTime.Now;
            TotalCount(dashStartDate.Value, dashEndDate.Value);
            graphcodesforEmpOvertime(dashStartDate.Value, dashEndDate.Value);
            graphcodesforEmpAttendance(dashStartDate.Value, dashEndDate.Value);
            graphcodesforEmpLeave(dashStartDate.Value, dashEndDate.Value);

        }
      
        private void dashTodatBtn_Click(object sender, EventArgs e)
        {
            DiaableCustomDates();
            dashStartDate.Value = DateTime.Today;
            dashEndDate.Value = DateTime.Now;
            TotalCount(dashStartDate.Value, dashEndDate.Value);
            graphcodesforEmpOvertime(dashStartDate.Value, dashEndDate.Value);
            graphcodesforEmpAttendance(dashStartDate.Value, dashEndDate.Value);
            graphcodesforEmpLeave(dashStartDate.Value, dashEndDate.Value);
        }

        private void dashLast7DaysBtn_Click(object sender, EventArgs e)
        {
            DiaableCustomDates();
            dashStartDate.Value = DateTime.Today.AddDays(-7);
            dashEndDate.Value = DateTime.Now;
            TotalCount(dashStartDate.Value, dashEndDate.Value);
            graphcodesforEmpOvertime(dashStartDate.Value, dashEndDate.Value);
            graphcodesforEmpAttendance(dashStartDate.Value, dashEndDate.Value);
            graphcodesforEmpLeave(dashStartDate.Value, dashEndDate.Value);
        }

        private void dashLast30DaysBtn_Click(object sender, EventArgs e)
        {
            DiaableCustomDates();
            dashStartDate.Value = DateTime.Today.AddDays(-30);
            dashEndDate.Value = DateTime.Now;
            TotalCount(dashStartDate.Value, dashEndDate.Value);
            graphcodesforEmpOvertime(dashStartDate.Value, dashEndDate.Value);
            graphcodesforEmpAttendance(dashStartDate.Value, dashEndDate.Value);
            graphcodesforEmpLeave(dashStartDate.Value, dashEndDate.Value);
        }

        private void dashLastMonthBtn_Click(object sender, EventArgs e)
        {
            DiaableCustomDates();
            dashStartDate.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dashEndDate.Value = DateTime.Now;
            TotalCount(dashStartDate.Value, dashEndDate.Value);
            graphcodesforEmpOvertime(dashStartDate.Value, dashEndDate.Value);
            graphcodesforEmpAttendance(dashStartDate.Value, dashEndDate.Value);
            graphcodesforEmpLeave(dashStartDate.Value, dashEndDate.Value);
        }

        
        public static void chartFun(string sql, Chart grifindochart, List<KeyValuePair<string,int>> chartList)
        {
            SqlDataReader reader;
            sqlCon.Open();
            string cmd = sql;

            SqlCommand countcmd = new SqlCommand(cmd, sqlCon);
            reader = countcmd.ExecuteReader();
            while (reader.Read())
            {
                chartList.Add(new KeyValuePair<string, int>());

            }
            reader.Close();

            grifindochart.DataSource = chartList;
            grifindochart.Series[0].XValueMember = "Key";
            grifindochart.Series[0].YValueMembers = "Value";
            grifindochart.DataBind();
            sqlCon.Close();
        }
        public static void labelFun(string sqlQuery, int exeInt,Label labelForValue)
        {
            sqlCon.Open();

            SqlCommand command = new SqlCommand(sqlQuery, sqlCon);

            if (command.ExecuteScalar() == null )
            {
                exeInt = 0;
            }

            else
            {
                exeInt =(int)command.ExecuteScalar();
            }
            labelForValue.Text = exeInt.ToString();

            sqlCon.Close();
           
        }

        
    }
}
