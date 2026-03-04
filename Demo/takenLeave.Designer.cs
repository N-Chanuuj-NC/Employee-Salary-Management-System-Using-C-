namespace Demo
{
    partial class takenLeave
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(takenLeave));
            this.label11 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.employeeLeaveClearBtn = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.takenLeaveLoadInForm = new System.Windows.Forms.DataGridView();
            this.employeeNameFortakenLeaveComboBox = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.nOTakenLeaveLabel = new System.Windows.Forms.Label();
            this.takenLeaveClearBtn = new System.Windows.Forms.Button();
            this.takenLeaveDeleteBtn = new System.Windows.Forms.Button();
            this.takenLeaveUpdatetBtn = new System.Windows.Forms.Button();
            this.takenLeaveInsertBtn = new System.Windows.Forms.Button();
            this.leaveEndDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.leaveStartedDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.takenLeaveLoadInForm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(295, 246);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(0, 13);
            this.label11.TabIndex = 146;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(1156, -307);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 13);
            this.label5.TabIndex = 129;
            this.label5.Text = "Emp_Name";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.label14.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold);
            this.label14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.label14.Location = new System.Drawing.Point(77, 165);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(93, 13);
            this.label14.TabIndex = 27;
            this.label14.Text = "Employee_Name";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.label13.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold);
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.label13.Location = new System.Drawing.Point(76, 130);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(94, 13);
            this.label13.TabIndex = 27;
            this.label13.Text = "NO_taken_leave";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.label12.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.label12.Location = new System.Drawing.Point(76, 91);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(90, 13);
            this.label12.TabIndex = 27;
            this.label12.Text = "Leave_end_date";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.label6.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.label6.Location = new System.Drawing.Point(76, 66);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(107, 13);
            this.label6.TabIndex = 27;
            this.label6.Text = "Leave_started_date";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(191)))), ((int)(((byte)(208)))));
            this.panel1.Controls.Add(this.label14);
            this.panel1.Controls.Add(this.label13);
            this.panel1.Controls.Add(this.label12);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Location = new System.Drawing.Point(0, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(203, 540);
            this.panel1.TabIndex = 132;
            // 
            // employeeLeaveClearBtn
            // 
            this.employeeLeaveClearBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.employeeLeaveClearBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.employeeLeaveClearBtn.Location = new System.Drawing.Point(639, 156);
            this.employeeLeaveClearBtn.Name = "employeeLeaveClearBtn";
            this.employeeLeaveClearBtn.Size = new System.Drawing.Size(75, 256);
            this.employeeLeaveClearBtn.TabIndex = 133;
            this.employeeLeaveClearBtn.Text = "Clear";
            this.employeeLeaveClearBtn.UseVisualStyleBackColor = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(294, 243);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(0, 13);
            this.label8.TabIndex = 147;
            // 
            // takenLeaveLoadInForm
            // 
            this.takenLeaveLoadInForm.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(191)))), ((int)(((byte)(208)))));
            this.takenLeaveLoadInForm.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.takenLeaveLoadInForm.Location = new System.Drawing.Point(202, 347);
            this.takenLeaveLoadInForm.Name = "takenLeaveLoadInForm";
            this.takenLeaveLoadInForm.Size = new System.Drawing.Size(785, 171);
            this.takenLeaveLoadInForm.TabIndex = 161;
            this.takenLeaveLoadInForm.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.takenLeaveCellClickArgu);
            // 
            // employeeNameFortakenLeaveComboBox
            // 
            this.employeeNameFortakenLeaveComboBox.FormattingEnabled = true;
            this.employeeNameFortakenLeaveComboBox.Location = new System.Drawing.Point(204, 166);
            this.employeeNameFortakenLeaveComboBox.Name = "employeeNameFortakenLeaveComboBox";
            this.employeeNameFortakenLeaveComboBox.Size = new System.Drawing.Size(758, 21);
            this.employeeNameFortakenLeaveComboBox.TabIndex = 160;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(238, 132);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(31, 13);
            this.label4.TabIndex = 156;
            this.label4.Text = "Days";
            // 
            // nOTakenLeaveLabel
            // 
            this.nOTakenLeaveLabel.AutoSize = true;
            this.nOTakenLeaveLabel.Location = new System.Drawing.Point(213, 132);
            this.nOTakenLeaveLabel.Name = "nOTakenLeaveLabel";
            this.nOTakenLeaveLabel.Size = new System.Drawing.Size(19, 13);
            this.nOTakenLeaveLabel.TabIndex = 157;
            this.nOTakenLeaveLabel.Text = "__";
            // 
            // takenLeaveClearBtn
            // 
            this.takenLeaveClearBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(191)))), ((int)(((byte)(208)))));
            this.takenLeaveClearBtn.Location = new System.Drawing.Point(731, 296);
            this.takenLeaveClearBtn.Name = "takenLeaveClearBtn";
            this.takenLeaveClearBtn.Size = new System.Drawing.Size(75, 32);
            this.takenLeaveClearBtn.TabIndex = 152;
            this.takenLeaveClearBtn.Text = "Clear";
            this.takenLeaveClearBtn.UseVisualStyleBackColor = false;
            // 
            // takenLeaveDeleteBtn
            // 
            this.takenLeaveDeleteBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(191)))), ((int)(((byte)(208)))));
            this.takenLeaveDeleteBtn.Location = new System.Drawing.Point(586, 296);
            this.takenLeaveDeleteBtn.Name = "takenLeaveDeleteBtn";
            this.takenLeaveDeleteBtn.Size = new System.Drawing.Size(75, 32);
            this.takenLeaveDeleteBtn.TabIndex = 153;
            this.takenLeaveDeleteBtn.Text = "Delete";
            this.takenLeaveDeleteBtn.UseVisualStyleBackColor = false;
            this.takenLeaveDeleteBtn.Click += new System.EventHandler(this.a);
            // 
            // takenLeaveUpdatetBtn
            // 
            this.takenLeaveUpdatetBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(191)))), ((int)(((byte)(208)))));
            this.takenLeaveUpdatetBtn.Location = new System.Drawing.Point(413, 296);
            this.takenLeaveUpdatetBtn.Name = "takenLeaveUpdatetBtn";
            this.takenLeaveUpdatetBtn.Size = new System.Drawing.Size(75, 32);
            this.takenLeaveUpdatetBtn.TabIndex = 154;
            this.takenLeaveUpdatetBtn.Text = "Update";
            this.takenLeaveUpdatetBtn.UseVisualStyleBackColor = false;
            this.takenLeaveUpdatetBtn.Click += new System.EventHandler(this.takenLeaveUpdatetBtn_Click_1);
            // 
            // takenLeaveInsertBtn
            // 
            this.takenLeaveInsertBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(191)))), ((int)(((byte)(208)))));
            this.takenLeaveInsertBtn.Location = new System.Drawing.Point(268, 296);
            this.takenLeaveInsertBtn.Name = "takenLeaveInsertBtn";
            this.takenLeaveInsertBtn.Size = new System.Drawing.Size(75, 32);
            this.takenLeaveInsertBtn.TabIndex = 155;
            this.takenLeaveInsertBtn.Text = "Insert";
            this.takenLeaveInsertBtn.UseVisualStyleBackColor = false;
            this.takenLeaveInsertBtn.Click += new System.EventHandler(this.takenLeaveInsertBtn_Click_1);
            // 
            // leaveEndDateDateTimePicker
            // 
            this.leaveEndDateDateTimePicker.Location = new System.Drawing.Point(202, 92);
            this.leaveEndDateDateTimePicker.Name = "leaveEndDateDateTimePicker";
            this.leaveEndDateDateTimePicker.Size = new System.Drawing.Size(758, 20);
            this.leaveEndDateDateTimePicker.TabIndex = 150;
            this.leaveEndDateDateTimePicker.Value = new System.DateTime(2023, 6, 1, 0, 0, 0, 0);
            // 
            // leaveStartedDateDateTimePicker
            // 
            this.leaveStartedDateDateTimePicker.Location = new System.Drawing.Point(202, 67);
            this.leaveStartedDateDateTimePicker.Name = "leaveStartedDateDateTimePicker";
            this.leaveStartedDateDateTimePicker.Size = new System.Drawing.Size(758, 20);
            this.leaveStartedDateDateTimePicker.TabIndex = 151;
            this.leaveStartedDateDateTimePicker.Value = new System.DateTime(2023, 6, 1, 0, 0, 0, 0);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(207)))), ((int)(((byte)(214)))));
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(200, -1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(787, 539);
            this.pictureBox1.TabIndex = 130;
            this.pictureBox1.TabStop = false;
            // 
            // takenLeave
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(981, 530);
            this.Controls.Add(this.takenLeaveLoadInForm);
            this.Controls.Add(this.employeeNameFortakenLeaveComboBox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.nOTakenLeaveLabel);
            this.Controls.Add(this.takenLeaveClearBtn);
            this.Controls.Add(this.takenLeaveDeleteBtn);
            this.Controls.Add(this.takenLeaveUpdatetBtn);
            this.Controls.Add(this.takenLeaveInsertBtn);
            this.Controls.Add(this.leaveEndDateDateTimePicker);
            this.Controls.Add(this.leaveStartedDateDateTimePicker);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.employeeLeaveClearBtn);
            this.Name = "takenLeave";
            this.Text = "takenLeave";
            this.Load += new System.EventHandler(this.takenLeave_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.takenLeaveLoadInForm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button employeeLeaveClearBtn;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView takenLeaveLoadInForm;
        private System.Windows.Forms.ComboBox employeeNameFortakenLeaveComboBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label nOTakenLeaveLabel;
        private System.Windows.Forms.Button takenLeaveClearBtn;
        private System.Windows.Forms.Button takenLeaveDeleteBtn;
        private System.Windows.Forms.Button takenLeaveUpdatetBtn;
        private System.Windows.Forms.Button takenLeaveInsertBtn;
        private System.Windows.Forms.DateTimePicker leaveEndDateDateTimePicker;
        private System.Windows.Forms.DateTimePicker leaveStartedDateDateTimePicker;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}