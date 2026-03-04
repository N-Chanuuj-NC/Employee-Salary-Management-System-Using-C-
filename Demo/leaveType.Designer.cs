namespace Demo
{
    partial class leaveType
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(leaveType));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.leaveTypeNameTextBox = new System.Windows.Forms.TextBox();
            this.leaveTypeLoadInForm = new System.Windows.Forms.DataGridView();
            this.adminNameForLeaveTypeComboBox = new System.Windows.Forms.ComboBox();
            this.leaveTypeClearBtn = new System.Windows.Forms.Button();
            this.leaveTypeDeleteBtn = new System.Windows.Forms.Button();
            this.leaveTypeUpdatetBtn = new System.Windows.Forms.Button();
            this.leaveTypeInsertBtn = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.leaveTypeLoadInForm)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(191)))), ((int)(((byte)(208)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Location = new System.Drawing.Point(2, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(203, 540);
            this.panel1.TabIndex = 98;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.label1.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.label1.Location = new System.Drawing.Point(70, 85);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 13);
            this.label1.TabIndex = 28;
            this.label1.Text = "Admin_Name";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.label6.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.label6.Location = new System.Drawing.Point(72, 59);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(100, 13);
            this.label6.TabIndex = 27;
            this.label6.Text = "Leave_type_name";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(1168, -403);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(62, 13);
            this.label7.TabIndex = 95;
            this.label7.Text = "Emp_Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(216, 72);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 13);
            this.label3.TabIndex = 100;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(217, 75);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(0, 13);
            this.label8.TabIndex = 99;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(207)))), ((int)(((byte)(214)))));
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(202, 1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(783, 539);
            this.pictureBox1.TabIndex = 96;
            this.pictureBox1.TabStop = false;
            // 
            // leaveTypeNameTextBox
            // 
            this.leaveTypeNameTextBox.Location = new System.Drawing.Point(202, 57);
            this.leaveTypeNameTextBox.Name = "leaveTypeNameTextBox";
            this.leaveTypeNameTextBox.Size = new System.Drawing.Size(758, 20);
            this.leaveTypeNameTextBox.TabIndex = 108;
            // 
            // leaveTypeLoadInForm
            // 
            this.leaveTypeLoadInForm.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(191)))), ((int)(((byte)(208)))));
            this.leaveTypeLoadInForm.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.leaveTypeLoadInForm.GridColor = System.Drawing.SystemColors.Control;
            this.leaveTypeLoadInForm.Location = new System.Drawing.Point(202, 333);
            this.leaveTypeLoadInForm.Name = "leaveTypeLoadInForm";
            this.leaveTypeLoadInForm.Size = new System.Drawing.Size(783, 186);
            this.leaveTypeLoadInForm.TabIndex = 107;
            this.leaveTypeLoadInForm.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.leaveTypeCellClickArgu);
            // 
            // adminNameForLeaveTypeComboBox
            // 
            this.adminNameForLeaveTypeComboBox.FormattingEnabled = true;
            this.adminNameForLeaveTypeComboBox.Location = new System.Drawing.Point(202, 83);
            this.adminNameForLeaveTypeComboBox.Name = "adminNameForLeaveTypeComboBox";
            this.adminNameForLeaveTypeComboBox.Size = new System.Drawing.Size(758, 21);
            this.adminNameForLeaveTypeComboBox.TabIndex = 106;
            // 
            // leaveTypeClearBtn
            // 
            this.leaveTypeClearBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(191)))), ((int)(((byte)(208)))));
            this.leaveTypeClearBtn.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.leaveTypeClearBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.leaveTypeClearBtn.Location = new System.Drawing.Point(690, 295);
            this.leaveTypeClearBtn.Name = "leaveTypeClearBtn";
            this.leaveTypeClearBtn.Size = new System.Drawing.Size(75, 32);
            this.leaveTypeClearBtn.TabIndex = 101;
            this.leaveTypeClearBtn.Text = "Clear";
            this.leaveTypeClearBtn.UseVisualStyleBackColor = false;
            // 
            // leaveTypeDeleteBtn
            // 
            this.leaveTypeDeleteBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(191)))), ((int)(((byte)(208)))));
            this.leaveTypeDeleteBtn.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.leaveTypeDeleteBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.leaveTypeDeleteBtn.Location = new System.Drawing.Point(545, 295);
            this.leaveTypeDeleteBtn.Name = "leaveTypeDeleteBtn";
            this.leaveTypeDeleteBtn.Size = new System.Drawing.Size(75, 32);
            this.leaveTypeDeleteBtn.TabIndex = 102;
            this.leaveTypeDeleteBtn.Text = "Delete";
            this.leaveTypeDeleteBtn.UseVisualStyleBackColor = false;
            // 
            // leaveTypeUpdatetBtn
            // 
            this.leaveTypeUpdatetBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(191)))), ((int)(((byte)(208)))));
            this.leaveTypeUpdatetBtn.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.leaveTypeUpdatetBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.leaveTypeUpdatetBtn.Location = new System.Drawing.Point(372, 295);
            this.leaveTypeUpdatetBtn.Name = "leaveTypeUpdatetBtn";
            this.leaveTypeUpdatetBtn.Size = new System.Drawing.Size(75, 32);
            this.leaveTypeUpdatetBtn.TabIndex = 103;
            this.leaveTypeUpdatetBtn.Text = "Update";
            this.leaveTypeUpdatetBtn.UseVisualStyleBackColor = false;
            // 
            // leaveTypeInsertBtn
            // 
            this.leaveTypeInsertBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(191)))), ((int)(((byte)(208)))));
            this.leaveTypeInsertBtn.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.leaveTypeInsertBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.leaveTypeInsertBtn.Location = new System.Drawing.Point(227, 295);
            this.leaveTypeInsertBtn.Name = "leaveTypeInsertBtn";
            this.leaveTypeInsertBtn.Size = new System.Drawing.Size(75, 32);
            this.leaveTypeInsertBtn.TabIndex = 104;
            this.leaveTypeInsertBtn.Text = "Insert";
            this.leaveTypeInsertBtn.UseVisualStyleBackColor = false;
            this.leaveTypeInsertBtn.Click += new System.EventHandler(this.leaveTypeInsertBtn_Click_1);
            // 
            // leaveType
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(981, 530);
            this.Controls.Add(this.leaveTypeNameTextBox);
            this.Controls.Add(this.leaveTypeLoadInForm);
            this.Controls.Add(this.adminNameForLeaveTypeComboBox);
            this.Controls.Add(this.leaveTypeClearBtn);
            this.Controls.Add(this.leaveTypeDeleteBtn);
            this.Controls.Add(this.leaveTypeUpdatetBtn);
            this.Controls.Add(this.leaveTypeInsertBtn);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.pictureBox1);
            this.Name = "leaveType";
            this.Text = "leaveType";
            this.Load += new System.EventHandler(this.leaveType_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.leaveTypeLoadInForm)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox leaveTypeNameTextBox;
        private System.Windows.Forms.DataGridView leaveTypeLoadInForm;
        private System.Windows.Forms.ComboBox adminNameForLeaveTypeComboBox;
        private System.Windows.Forms.Button leaveTypeClearBtn;
        private System.Windows.Forms.Button leaveTypeDeleteBtn;
        private System.Windows.Forms.Button leaveTypeUpdatetBtn;
        private System.Windows.Forms.Button leaveTypeInsertBtn;

    }
}