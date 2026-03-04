namespace Demo
{
    partial class Grinfindo_dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title2 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title3 = new System.Windows.Forms.DataVisualization.Charting.Title();
            this.totalAttendanceChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.totalLeaveChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pieChartForEmployeeOverTime = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dashFemaleLabel = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dashMaleLabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dashAdminLabel = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.dashHolidaysLabel = new System.Windows.Forms.Label();
            this.dashOKBtn = new System.Windows.Forms.Button();
            this.dashCustomBtn = new System.Windows.Forms.Button();
            this.dashTodatBtn = new System.Windows.Forms.Button();
            this.dashLast7DaysBtn = new System.Windows.Forms.Button();
            this.dashLast30DaysBtn = new System.Windows.Forms.Button();
            this.dashLastMonthBtn = new System.Windows.Forms.Button();
            this.dashStartDate = new System.Windows.Forms.DateTimePicker();
            this.dashEndDate = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.totalAttendanceChart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.totalLeaveChart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pieChartForEmployeeOverTime)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // totalAttendanceChart
            // 
            chartArea1.Name = "ChartArea1";
            this.totalAttendanceChart.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.totalAttendanceChart.Legends.Add(legend1);
            this.totalAttendanceChart.Location = new System.Drawing.Point(15, 181);
            this.totalAttendanceChart.Name = "totalAttendanceChart";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Attendance Count";
            series1.XValueMember = "Key";
            series1.YValueMembers = "Value";
            this.totalAttendanceChart.Series.Add(series1);
            this.totalAttendanceChart.Size = new System.Drawing.Size(373, 143);
            this.totalAttendanceChart.TabIndex = 0;
            this.totalAttendanceChart.Text = "chart1";
            title1.Name = "Attendance";
            title1.Text = "Attendance";
            this.totalAttendanceChart.Titles.Add(title1);
            // 
            // totalLeaveChart
            // 
            chartArea2.Name = "ChartArea1";
            this.totalLeaveChart.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.totalLeaveChart.Legends.Add(legend2);
            this.totalLeaveChart.Location = new System.Drawing.Point(577, 181);
            this.totalLeaveChart.Name = "totalLeaveChart";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Leave Count";
            series2.XValueMember = "Key";
            series2.YValueMembers = "Value";
            this.totalLeaveChart.Series.Add(series2);
            this.totalLeaveChart.Size = new System.Drawing.Size(342, 143);
            this.totalLeaveChart.TabIndex = 0;
            this.totalLeaveChart.Text = "chart1";
            title2.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            title2.Name = "Title1";
            title2.Text = "Employee Leave";
            this.totalLeaveChart.Titles.Add(title2);
            // 
            // pieChartForEmployeeOverTime
            // 
            chartArea3.Name = "ChartArea1";
            this.pieChartForEmployeeOverTime.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.pieChartForEmployeeOverTime.Legends.Add(legend3);
            this.pieChartForEmployeeOverTime.Location = new System.Drawing.Point(318, 330);
            this.pieChartForEmployeeOverTime.Name = "pieChartForEmployeeOverTime";
            series3.ChartArea = "ChartArea1";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Doughnut;
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            series3.XValueMember = "Key";
            series3.YValueMembers = "Value";
            this.pieChartForEmployeeOverTime.Series.Add(series3);
            this.pieChartForEmployeeOverTime.Size = new System.Drawing.Size(300, 188);
            this.pieChartForEmployeeOverTime.TabIndex = 0;
            this.pieChartForEmployeeOverTime.Text = "chart1";
            title3.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            title3.Name = "Title1";
            title3.Text = "Overtime By Employee";
            this.pieChartForEmployeeOverTime.Titles.Add(title3);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dashFemaleLabel);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.dashMaleLabel);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(15, 104);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 71);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Number of Employees";
            // 
            // dashFemaleLabel
            // 
            this.dashFemaleLabel.AutoSize = true;
            this.dashFemaleLabel.Location = new System.Drawing.Point(89, 51);
            this.dashFemaleLabel.Name = "dashFemaleLabel";
            this.dashFemaleLabel.Size = new System.Drawing.Size(13, 13);
            this.dashFemaleLabel.TabIndex = 0;
            this.dashFemaleLabel.Text = "_";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(5, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Female";
            // 
            // dashMaleLabel
            // 
            this.dashMaleLabel.AutoSize = true;
            this.dashMaleLabel.Location = new System.Drawing.Point(90, 16);
            this.dashMaleLabel.Name = "dashMaleLabel";
            this.dashMaleLabel.Size = new System.Drawing.Size(13, 13);
            this.dashMaleLabel.TabIndex = 0;
            this.dashMaleLabel.Text = "_";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(30, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Male";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dashAdminLabel);
            this.groupBox2.Location = new System.Drawing.Point(292, 104);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(200, 71);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Number of Admin";
            // 
            // dashAdminLabel
            // 
            this.dashAdminLabel.AutoSize = true;
            this.dashAdminLabel.Location = new System.Drawing.Point(6, 20);
            this.dashAdminLabel.Name = "dashAdminLabel";
            this.dashAdminLabel.Size = new System.Drawing.Size(13, 13);
            this.dashAdminLabel.TabIndex = 0;
            this.dashAdminLabel.Text = "_";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.dashHolidaysLabel);
            this.groupBox3.Location = new System.Drawing.Point(568, 104);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(200, 71);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Number of Hoidays";
            // 
            // dashHolidaysLabel
            // 
            this.dashHolidaysLabel.AutoSize = true;
            this.dashHolidaysLabel.Location = new System.Drawing.Point(6, 20);
            this.dashHolidaysLabel.Name = "dashHolidaysLabel";
            this.dashHolidaysLabel.Size = new System.Drawing.Size(13, 13);
            this.dashHolidaysLabel.TabIndex = 0;
            this.dashHolidaysLabel.Text = "_";
            // 
            // dashOKBtn
            // 
            this.dashOKBtn.Location = new System.Drawing.Point(13, 45);
            this.dashOKBtn.Name = "dashOKBtn";
            this.dashOKBtn.Size = new System.Drawing.Size(75, 23);
            this.dashOKBtn.TabIndex = 2;
            this.dashOKBtn.Text = "OK";
            this.dashOKBtn.UseVisualStyleBackColor = true;
            this.dashOKBtn.Click += new System.EventHandler(this.dashOKBtn_Click);
            // 
            // dashCustomBtn
            // 
            this.dashCustomBtn.Location = new System.Drawing.Point(107, 45);
            this.dashCustomBtn.Name = "dashCustomBtn";
            this.dashCustomBtn.Size = new System.Drawing.Size(75, 23);
            this.dashCustomBtn.TabIndex = 2;
            this.dashCustomBtn.Text = "Custom";
            this.dashCustomBtn.UseVisualStyleBackColor = true;
            this.dashCustomBtn.Click += new System.EventHandler(this.dashCustomBtn_Click);
            // 
            // dashTodatBtn
            // 
            this.dashTodatBtn.Location = new System.Drawing.Point(188, 45);
            this.dashTodatBtn.Name = "dashTodatBtn";
            this.dashTodatBtn.Size = new System.Drawing.Size(75, 23);
            this.dashTodatBtn.TabIndex = 2;
            this.dashTodatBtn.Text = "Today";
            this.dashTodatBtn.UseVisualStyleBackColor = true;
            this.dashTodatBtn.Click += new System.EventHandler(this.dashTodatBtn_Click);
            // 
            // dashLast7DaysBtn
            // 
            this.dashLast7DaysBtn.Location = new System.Drawing.Point(268, 45);
            this.dashLast7DaysBtn.Name = "dashLast7DaysBtn";
            this.dashLast7DaysBtn.Size = new System.Drawing.Size(75, 23);
            this.dashLast7DaysBtn.TabIndex = 2;
            this.dashLast7DaysBtn.Text = "Last 7 days";
            this.dashLast7DaysBtn.UseVisualStyleBackColor = true;
            this.dashLast7DaysBtn.Click += new System.EventHandler(this.dashLast7DaysBtn_Click);
            // 
            // dashLast30DaysBtn
            // 
            this.dashLast30DaysBtn.Location = new System.Drawing.Point(362, 45);
            this.dashLast30DaysBtn.Name = "dashLast30DaysBtn";
            this.dashLast30DaysBtn.Size = new System.Drawing.Size(75, 23);
            this.dashLast30DaysBtn.TabIndex = 2;
            this.dashLast30DaysBtn.Text = "Last 30 days";
            this.dashLast30DaysBtn.UseVisualStyleBackColor = true;
            this.dashLast30DaysBtn.Click += new System.EventHandler(this.dashLast30DaysBtn_Click);
            // 
            // dashLastMonthBtn
            // 
            this.dashLastMonthBtn.Location = new System.Drawing.Point(443, 45);
            this.dashLastMonthBtn.Name = "dashLastMonthBtn";
            this.dashLastMonthBtn.Size = new System.Drawing.Size(75, 23);
            this.dashLastMonthBtn.TabIndex = 2;
            this.dashLastMonthBtn.Text = "Last Month";
            this.dashLastMonthBtn.UseVisualStyleBackColor = true;
            this.dashLastMonthBtn.Click += new System.EventHandler(this.dashLastMonthBtn_Click);
            // 
            // dashStartDate
            // 
            this.dashStartDate.Location = new System.Drawing.Point(418, 12);
            this.dashStartDate.Name = "dashStartDate";
            this.dashStartDate.Size = new System.Drawing.Size(200, 20);
            this.dashStartDate.TabIndex = 3;
            // 
            // dashEndDate
            // 
            this.dashEndDate.Location = new System.Drawing.Point(637, 12);
            this.dashEndDate.Name = "dashEndDate";
            this.dashEndDate.Size = new System.Drawing.Size(200, 20);
            this.dashEndDate.TabIndex = 3;
            // 
            // Grinfindo_dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(191)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(981, 515);
            this.Controls.Add(this.dashEndDate);
            this.Controls.Add(this.dashStartDate);
            this.Controls.Add(this.dashLastMonthBtn);
            this.Controls.Add(this.dashLast30DaysBtn);
            this.Controls.Add(this.dashTodatBtn);
            this.Controls.Add(this.dashLast7DaysBtn);
            this.Controls.Add(this.dashCustomBtn);
            this.Controls.Add(this.dashOKBtn);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.pieChartForEmployeeOverTime);
            this.Controls.Add(this.totalLeaveChart);
            this.Controls.Add(this.totalAttendanceChart);
            this.Name = "Grinfindo_dashboard";
            this.Text = "Grinfindo_dashboard";
            this.Load += new System.EventHandler(this.Grinfindo_dashboard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.totalAttendanceChart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.totalLeaveChart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pieChartForEmployeeOverTime)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart totalAttendanceChart;
        private System.Windows.Forms.DataVisualization.Charting.Chart totalLeaveChart;
        private System.Windows.Forms.DataVisualization.Charting.Chart pieChartForEmployeeOverTime;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label dashFemaleLabel;
        private System.Windows.Forms.Label dashMaleLabel;
        private System.Windows.Forms.Label dashAdminLabel;
        private System.Windows.Forms.Label dashHolidaysLabel;
        private System.Windows.Forms.Button dashOKBtn;
        private System.Windows.Forms.Button dashCustomBtn;
        private System.Windows.Forms.Button dashTodatBtn;
        private System.Windows.Forms.Button dashLast7DaysBtn;
        private System.Windows.Forms.Button dashLast30DaysBtn;
        private System.Windows.Forms.Button dashLastMonthBtn;
        private System.Windows.Forms.DateTimePicker dashStartDate;
        private System.Windows.Forms.DateTimePicker dashEndDate;
    }
}