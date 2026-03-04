namespace Demo
{
    partial class employeeFrom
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(employeeFrom));
            this.empTypeComboBox = new System.Windows.Forms.ComboBox();
            this.employeeLoadInForm = new System.Windows.Forms.DataGridView();
            this.employeeClearBtn = new System.Windows.Forms.Button();
            this.employeeDeleteBtn = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.employeeInsertBtn = new System.Windows.Forms.Button();
            this.employeeUpdatetBtn = new System.Windows.Forms.Button();
            this.empAllowanceTextBox = new System.Windows.Forms.TextBox();
            this.empEmailTextBox = new System.Windows.Forms.TextBox();
            this.OvertimeRatesHourlyTextBox = new System.Windows.Forms.TextBox();
            this.empAddressTextBox = new System.Windows.Forms.TextBox();
            this.empMonthlySalaryTextBox = new System.Windows.Forms.TextBox();
            this.empLastNameTextBox = new System.Windows.Forms.TextBox();
            this.empMobileNoTextBox = new System.Windows.Forms.TextBox();
            this.empFirstNameTextBox = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.genderGroupBox = new System.Windows.Forms.GroupBox();
            this.feMaleRadioBtn = new System.Windows.Forms.RadioButton();
            this.maleRadioBtn = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.employeeLoadInForm)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.genderGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // empTypeComboBox
            // 
            this.empTypeComboBox.FormattingEnabled = true;
            this.empTypeComboBox.Location = new System.Drawing.Point(211, 219);
            this.empTypeComboBox.Name = "empTypeComboBox";
            this.empTypeComboBox.Size = new System.Drawing.Size(758, 21);
            this.empTypeComboBox.TabIndex = 59;
            // 
            // employeeLoadInForm
            // 
            this.employeeLoadInForm.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(191)))), ((int)(((byte)(208)))));
            this.employeeLoadInForm.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.employeeLoadInForm.Location = new System.Drawing.Point(202, 353);
            this.employeeLoadInForm.Name = "employeeLoadInForm";
            this.employeeLoadInForm.Size = new System.Drawing.Size(778, 165);
            this.employeeLoadInForm.TabIndex = 58;
            this.employeeLoadInForm.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.employeeCellClickArgu);
            // 
            // employeeClearBtn
            // 
            this.employeeClearBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.employeeClearBtn.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.employeeClearBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.employeeClearBtn.Location = new System.Drawing.Point(736, 307);
            this.employeeClearBtn.Name = "employeeClearBtn";
            this.employeeClearBtn.Size = new System.Drawing.Size(75, 32);
            this.employeeClearBtn.TabIndex = 55;
            this.employeeClearBtn.Text = "Clear";
            this.employeeClearBtn.UseVisualStyleBackColor = false;
            // 
            // employeeDeleteBtn
            // 
            this.employeeDeleteBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.employeeDeleteBtn.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.employeeDeleteBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.employeeDeleteBtn.Location = new System.Drawing.Point(591, 307);
            this.employeeDeleteBtn.Name = "employeeDeleteBtn";
            this.employeeDeleteBtn.Size = new System.Drawing.Size(75, 32);
            this.employeeDeleteBtn.TabIndex = 56;
            this.employeeDeleteBtn.Text = "Delete";
            this.employeeDeleteBtn.UseVisualStyleBackColor = false;
            this.employeeDeleteBtn.Click += new System.EventHandler(this.employeeDeleteBtn_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.label2.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.label2.Location = new System.Drawing.Point(69, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 13);
            this.label2.TabIndex = 28;
            this.label2.Text = "Emp_last_name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.label1.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.label1.Location = new System.Drawing.Point(71, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 13);
            this.label1.TabIndex = 27;
            this.label1.Text = "Emp_first_name";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.label5.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.label5.Location = new System.Drawing.Point(69, 139);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(117, 13);
            this.label5.TabIndex = 29;
            this.label5.Text = "Emp_monthly_salary";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.label3.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.label3.Location = new System.Drawing.Point(69, 62);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 13);
            this.label3.TabIndex = 24;
            this.label3.Text = "Emp_address";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.label6.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.label6.Location = new System.Drawing.Point(69, 113);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(90, 13);
            this.label6.TabIndex = 26;
            this.label6.Text = "Emp_mobile_no";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(191)))), ((int)(((byte)(208)))));
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label11);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Location = new System.Drawing.Point(2, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(203, 542);
            this.panel1.TabIndex = 61;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.label8.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.label8.Location = new System.Drawing.Point(71, 191);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(87, 13);
            this.label8.TabIndex = 22;
            this.label8.Text = "Emp_allowance";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.label4.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.label4.Location = new System.Drawing.Point(69, 88);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 13);
            this.label4.TabIndex = 21;
            this.label4.Text = "Emp_email";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.label7.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.label7.Location = new System.Drawing.Point(69, 165);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(126, 13);
            this.label7.TabIndex = 25;
            this.label7.Text = "overtime_rates_hourly";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.label11.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.label11.Location = new System.Drawing.Point(71, 245);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(96, 13);
            this.label11.TabIndex = 23;
            this.label11.Text = "Employee gender";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.label9.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.label9.Location = new System.Drawing.Point(71, 219);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(57, 13);
            this.label9.TabIndex = 23;
            this.label9.Text = "Emp_type";
            // 
            // employeeInsertBtn
            // 
            this.employeeInsertBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.employeeInsertBtn.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.employeeInsertBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.employeeInsertBtn.Location = new System.Drawing.Point(271, 307);
            this.employeeInsertBtn.Name = "employeeInsertBtn";
            this.employeeInsertBtn.Size = new System.Drawing.Size(75, 32);
            this.employeeInsertBtn.TabIndex = 60;
            this.employeeInsertBtn.Text = "Insert";
            this.employeeInsertBtn.UseVisualStyleBackColor = false;
            this.employeeInsertBtn.Click += new System.EventHandler(this.employeeInsertBtn_Click);
            // 
            // employeeUpdatetBtn
            // 
            this.employeeUpdatetBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.employeeUpdatetBtn.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.employeeUpdatetBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.employeeUpdatetBtn.Location = new System.Drawing.Point(418, 307);
            this.employeeUpdatetBtn.Name = "employeeUpdatetBtn";
            this.employeeUpdatetBtn.Size = new System.Drawing.Size(75, 32);
            this.employeeUpdatetBtn.TabIndex = 57;
            this.employeeUpdatetBtn.Text = "Update";
            this.employeeUpdatetBtn.UseVisualStyleBackColor = false;
            this.employeeUpdatetBtn.Click += new System.EventHandler(this.employeeUpdatetBtn_Click);
            // 
            // empAllowanceTextBox
            // 
            this.empAllowanceTextBox.Location = new System.Drawing.Point(211, 191);
            this.empAllowanceTextBox.Name = "empAllowanceTextBox";
            this.empAllowanceTextBox.Size = new System.Drawing.Size(758, 20);
            this.empAllowanceTextBox.TabIndex = 46;
            // 
            // empEmailTextBox
            // 
            this.empEmailTextBox.Location = new System.Drawing.Point(211, 88);
            this.empEmailTextBox.Name = "empEmailTextBox";
            this.empEmailTextBox.Size = new System.Drawing.Size(758, 20);
            this.empEmailTextBox.TabIndex = 48;
            // 
            // OvertimeRatesHourlyTextBox
            // 
            this.OvertimeRatesHourlyTextBox.Location = new System.Drawing.Point(211, 165);
            this.OvertimeRatesHourlyTextBox.Name = "OvertimeRatesHourlyTextBox";
            this.OvertimeRatesHourlyTextBox.Size = new System.Drawing.Size(758, 20);
            this.OvertimeRatesHourlyTextBox.TabIndex = 49;
            // 
            // empAddressTextBox
            // 
            this.empAddressTextBox.Location = new System.Drawing.Point(211, 62);
            this.empAddressTextBox.Name = "empAddressTextBox";
            this.empAddressTextBox.Size = new System.Drawing.Size(758, 20);
            this.empAddressTextBox.TabIndex = 50;
            // 
            // empMonthlySalaryTextBox
            // 
            this.empMonthlySalaryTextBox.Location = new System.Drawing.Point(211, 139);
            this.empMonthlySalaryTextBox.Name = "empMonthlySalaryTextBox";
            this.empMonthlySalaryTextBox.Size = new System.Drawing.Size(758, 20);
            this.empMonthlySalaryTextBox.TabIndex = 52;
            // 
            // empLastNameTextBox
            // 
            this.empLastNameTextBox.Location = new System.Drawing.Point(211, 36);
            this.empLastNameTextBox.Name = "empLastNameTextBox";
            this.empLastNameTextBox.Size = new System.Drawing.Size(758, 20);
            this.empLastNameTextBox.TabIndex = 51;
            // 
            // empMobileNoTextBox
            // 
            this.empMobileNoTextBox.Location = new System.Drawing.Point(211, 113);
            this.empMobileNoTextBox.Name = "empMobileNoTextBox";
            this.empMobileNoTextBox.Size = new System.Drawing.Size(758, 20);
            this.empMobileNoTextBox.TabIndex = 54;
            // 
            // empFirstNameTextBox
            // 
            this.empFirstNameTextBox.Location = new System.Drawing.Point(211, 10);
            this.empFirstNameTextBox.Name = "empFirstNameTextBox";
            this.empFirstNameTextBox.Size = new System.Drawing.Size(758, 20);
            this.empFirstNameTextBox.TabIndex = 53;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(207)))), ((int)(((byte)(214)))));
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(202, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(778, 539);
            this.pictureBox1.TabIndex = 45;
            this.pictureBox1.TabStop = false;
            // 
            // genderGroupBox
            // 
            this.genderGroupBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(191)))), ((int)(((byte)(208)))));
            this.genderGroupBox.Controls.Add(this.feMaleRadioBtn);
            this.genderGroupBox.Controls.Add(this.maleRadioBtn);
            this.genderGroupBox.Location = new System.Drawing.Point(212, 248);
            this.genderGroupBox.Name = "genderGroupBox";
            this.genderGroupBox.Size = new System.Drawing.Size(200, 53);
            this.genderGroupBox.TabIndex = 62;
            this.genderGroupBox.TabStop = false;
            // 
            // feMaleRadioBtn
            // 
            this.feMaleRadioBtn.AutoSize = true;
            this.feMaleRadioBtn.Location = new System.Drawing.Point(7, 27);
            this.feMaleRadioBtn.Name = "feMaleRadioBtn";
            this.feMaleRadioBtn.Size = new System.Drawing.Size(59, 17);
            this.feMaleRadioBtn.TabIndex = 0;
            this.feMaleRadioBtn.Text = "Female";
            this.feMaleRadioBtn.UseVisualStyleBackColor = true;
            // 
            // maleRadioBtn
            // 
            this.maleRadioBtn.AutoSize = true;
            this.maleRadioBtn.Checked = true;
            this.maleRadioBtn.Location = new System.Drawing.Point(7, 4);
            this.maleRadioBtn.Name = "maleRadioBtn";
            this.maleRadioBtn.Size = new System.Drawing.Size(48, 17);
            this.maleRadioBtn.TabIndex = 0;
            this.maleRadioBtn.TabStop = true;
            this.maleRadioBtn.Text = "Male";
            this.maleRadioBtn.UseVisualStyleBackColor = true;
            // 
            // employeeFrom
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(981, 530);
            this.Controls.Add(this.genderGroupBox);
            this.Controls.Add(this.empTypeComboBox);
            this.Controls.Add(this.employeeLoadInForm);
            this.Controls.Add(this.employeeClearBtn);
            this.Controls.Add(this.employeeDeleteBtn);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.employeeInsertBtn);
            this.Controls.Add(this.employeeUpdatetBtn);
            this.Controls.Add(this.empAllowanceTextBox);
            this.Controls.Add(this.empEmailTextBox);
            this.Controls.Add(this.OvertimeRatesHourlyTextBox);
            this.Controls.Add(this.empAddressTextBox);
            this.Controls.Add(this.empMonthlySalaryTextBox);
            this.Controls.Add(this.empLastNameTextBox);
            this.Controls.Add(this.empMobileNoTextBox);
            this.Controls.Add(this.empFirstNameTextBox);
            this.Controls.Add(this.pictureBox1);
            this.Name = "employeeFrom";
            this.Text = "employeeFrom";
            this.Load += new System.EventHandler(this.employeeFrom_Load);
            ((System.ComponentModel.ISupportInitialize)(this.employeeLoadInForm)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.genderGroupBox.ResumeLayout(false);
            this.genderGroupBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox empTypeComboBox;
        private System.Windows.Forms.DataGridView employeeLoadInForm;
        private System.Windows.Forms.Button employeeClearBtn;
        private System.Windows.Forms.Button employeeDeleteBtn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button employeeInsertBtn;
        private System.Windows.Forms.Button employeeUpdatetBtn;
        private System.Windows.Forms.TextBox empAllowanceTextBox;
        private System.Windows.Forms.TextBox empEmailTextBox;
        private System.Windows.Forms.TextBox OvertimeRatesHourlyTextBox;
        private System.Windows.Forms.TextBox empAddressTextBox;
        private System.Windows.Forms.TextBox empMonthlySalaryTextBox;
        private System.Windows.Forms.TextBox empLastNameTextBox;
        private System.Windows.Forms.TextBox empMobileNoTextBox;
        private System.Windows.Forms.TextBox empFirstNameTextBox;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.GroupBox genderGroupBox;
        private System.Windows.Forms.RadioButton feMaleRadioBtn;
        private System.Windows.Forms.RadioButton maleRadioBtn;
    }
}