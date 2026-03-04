namespace Demo
{
    partial class employeeAbsent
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
            this.employeeAbsentClearBtn = new System.Windows.Forms.Button();
            this.employeeAbsentDeleteBtn = new System.Windows.Forms.Button();
            this.employeeAbsentUpdatetBtn = new System.Windows.Forms.Button();
            this.employeeAbsentInsertBtn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.empNameForAbsentComboBox = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.absentDayDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.employeeAbsentLoadInForm = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.employeeAbsentLoadInForm)).BeginInit();
            this.SuspendLayout();
            // 
            // employeeAbsentClearBtn
            // 
            this.employeeAbsentClearBtn.Location = new System.Drawing.Point(581, 149);
            this.employeeAbsentClearBtn.Name = "employeeAbsentClearBtn";
            this.employeeAbsentClearBtn.Size = new System.Drawing.Size(75, 23);
            this.employeeAbsentClearBtn.TabIndex = 9;
            this.employeeAbsentClearBtn.Text = "Clear";
            this.employeeAbsentClearBtn.UseVisualStyleBackColor = true;
            this.employeeAbsentClearBtn.Click += new System.EventHandler(this.employeeAbsentClearBtn_Click);
            // 
            // employeeAbsentDeleteBtn
            // 
            this.employeeAbsentDeleteBtn.Location = new System.Drawing.Point(436, 149);
            this.employeeAbsentDeleteBtn.Name = "employeeAbsentDeleteBtn";
            this.employeeAbsentDeleteBtn.Size = new System.Drawing.Size(75, 23);
            this.employeeAbsentDeleteBtn.TabIndex = 10;
            this.employeeAbsentDeleteBtn.Text = "Delete";
            this.employeeAbsentDeleteBtn.UseVisualStyleBackColor = true;
            this.employeeAbsentDeleteBtn.Click += new System.EventHandler(this.employeeAbsentDeleteBtn_Click);
            // 
            // employeeAbsentUpdatetBtn
            // 
            this.employeeAbsentUpdatetBtn.Location = new System.Drawing.Point(263, 149);
            this.employeeAbsentUpdatetBtn.Name = "employeeAbsentUpdatetBtn";
            this.employeeAbsentUpdatetBtn.Size = new System.Drawing.Size(75, 23);
            this.employeeAbsentUpdatetBtn.TabIndex = 11;
            this.employeeAbsentUpdatetBtn.Text = "Update";
            this.employeeAbsentUpdatetBtn.UseVisualStyleBackColor = true;
            this.employeeAbsentUpdatetBtn.Click += new System.EventHandler(this.employeeAbsentUpdatetBtn_Click);
            // 
            // employeeAbsentInsertBtn
            // 
            this.employeeAbsentInsertBtn.Location = new System.Drawing.Point(118, 149);
            this.employeeAbsentInsertBtn.Name = "employeeAbsentInsertBtn";
            this.employeeAbsentInsertBtn.Size = new System.Drawing.Size(75, 23);
            this.employeeAbsentInsertBtn.TabIndex = 12;
            this.employeeAbsentInsertBtn.Text = "Insert";
            this.employeeAbsentInsertBtn.UseVisualStyleBackColor = true;
            this.employeeAbsentInsertBtn.Click += new System.EventHandler(this.employeeAbsentInsertBtn_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(160, 71);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Absent_day";
            // 
            // empNameForAbsentComboBox
            // 
            this.empNameForAbsentComboBox.FormattingEnabled = true;
            this.empNameForAbsentComboBox.Location = new System.Drawing.Point(355, 108);
            this.empNameForAbsentComboBox.Name = "empNameForAbsentComboBox";
            this.empNameForAbsentComboBox.Size = new System.Drawing.Size(284, 21);
            this.empNameForAbsentComboBox.TabIndex = 20;
            this.empNameForAbsentComboBox.SelectedIndexChanged += new System.EventHandler(this.empNameForAbsentComboBox_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(149, 111);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(62, 13);
            this.label9.TabIndex = 19;
            this.label9.Text = "Emp_Name";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // absentDayDateTimePicker
            // 
            this.absentDayDateTimePicker.Location = new System.Drawing.Point(372, 64);
            this.absentDayDateTimePicker.Name = "absentDayDateTimePicker";
            this.absentDayDateTimePicker.Size = new System.Drawing.Size(200, 20);
            this.absentDayDateTimePicker.TabIndex = 21;
            this.absentDayDateTimePicker.Value = new System.DateTime(2023, 6, 1, 0, 0, 0, 0);
            this.absentDayDateTimePicker.ValueChanged += new System.EventHandler(this.absentDayDateTimePicker_ValueChanged);
            // 
            // employeeAbsentLoadInForm
            // 
            this.employeeAbsentLoadInForm.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.employeeAbsentLoadInForm.Location = new System.Drawing.Point(118, 198);
            this.employeeAbsentLoadInForm.Name = "employeeAbsentLoadInForm";
            this.employeeAbsentLoadInForm.Size = new System.Drawing.Size(559, 165);
            this.employeeAbsentLoadInForm.TabIndex = 22;
            this.employeeAbsentLoadInForm.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.employeeAbsentCellClickArgu);
            this.employeeAbsentLoadInForm.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.employeeAbsentLoadInForm_CellContentClick);
            // 
            // employeeAbsent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(866, 375);
            this.Controls.Add(this.employeeAbsentLoadInForm);
            this.Controls.Add(this.absentDayDateTimePicker);
            this.Controls.Add(this.empNameForAbsentComboBox);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.employeeAbsentClearBtn);
            this.Controls.Add(this.employeeAbsentDeleteBtn);
            this.Controls.Add(this.employeeAbsentUpdatetBtn);
            this.Controls.Add(this.employeeAbsentInsertBtn);
            this.Controls.Add(this.label3);
            this.Name = "employeeAbsent";
            this.Text = "employeeAbsent";
            this.Load += new System.EventHandler(this.employeeAbsent_Load);
            ((System.ComponentModel.ISupportInitialize)(this.employeeAbsentLoadInForm)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button employeeAbsentClearBtn;
        private System.Windows.Forms.Button employeeAbsentDeleteBtn;
        private System.Windows.Forms.Button employeeAbsentUpdatetBtn;
        private System.Windows.Forms.Button employeeAbsentInsertBtn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox empNameForAbsentComboBox;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DateTimePicker absentDayDateTimePicker;
        private System.Windows.Forms.DataGridView employeeAbsentLoadInForm;
    }
}