namespace Demo
{
    partial class employee_Type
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(employee_Type));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.employeeTypeLoadInForm = new System.Windows.Forms.DataGridView();
            this.employeeTypeClearBtn = new System.Windows.Forms.Button();
            this.employeeTypeDeleteBtn = new System.Windows.Forms.Button();
            this.employeeTypeUpdatetBtn = new System.Windows.Forms.Button();
            this.employeeTypeInsertBtn = new System.Windows.Forms.Button();
            this.empTypeNameTextBox = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.fileSystemWatcher1 = new System.IO.FileSystemWatcher();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.employeeTypeLoadInForm)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(207)))), ((int)(((byte)(214)))));
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(197, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(786, 539);
            this.pictureBox1.TabIndex = 96;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(1207, -183);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(62, 13);
            this.label7.TabIndex = 95;
            this.label7.Text = "Emp_Name";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(255, 292);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 13);
            this.label2.TabIndex = 102;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(256, 295);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 13);
            this.label3.TabIndex = 101;
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // employeeTypeLoadInForm
            // 
            this.employeeTypeLoadInForm.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(191)))), ((int)(((byte)(208)))));
            this.employeeTypeLoadInForm.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.employeeTypeLoadInForm.Location = new System.Drawing.Point(197, 357);
            this.employeeTypeLoadInForm.Name = "employeeTypeLoadInForm";
            this.employeeTypeLoadInForm.Size = new System.Drawing.Size(786, 180);
            this.employeeTypeLoadInForm.TabIndex = 109;
            this.employeeTypeLoadInForm.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.employeeTypeCellClickArgu);
            this.employeeTypeLoadInForm.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.employeeTypeLoadInForm_CellContentClick_1);
            // 
            // employeeTypeClearBtn
            // 
            this.employeeTypeClearBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(191)))), ((int)(((byte)(208)))));
            this.employeeTypeClearBtn.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.employeeTypeClearBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.employeeTypeClearBtn.Location = new System.Drawing.Point(690, 283);
            this.employeeTypeClearBtn.Name = "employeeTypeClearBtn";
            this.employeeTypeClearBtn.Size = new System.Drawing.Size(75, 32);
            this.employeeTypeClearBtn.TabIndex = 105;
            this.employeeTypeClearBtn.Text = "Clear";
            this.employeeTypeClearBtn.UseVisualStyleBackColor = false;
            this.employeeTypeClearBtn.Click += new System.EventHandler(this.employeeTypeClearBtn_Click);
            // 
            // employeeTypeDeleteBtn
            // 
            this.employeeTypeDeleteBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(191)))), ((int)(((byte)(208)))));
            this.employeeTypeDeleteBtn.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.employeeTypeDeleteBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.employeeTypeDeleteBtn.Location = new System.Drawing.Point(521, 283);
            this.employeeTypeDeleteBtn.Name = "employeeTypeDeleteBtn";
            this.employeeTypeDeleteBtn.Size = new System.Drawing.Size(75, 32);
            this.employeeTypeDeleteBtn.TabIndex = 106;
            this.employeeTypeDeleteBtn.Text = "Delete";
            this.employeeTypeDeleteBtn.UseVisualStyleBackColor = false;
            this.employeeTypeDeleteBtn.Click += new System.EventHandler(this.employeeTypeDeleteBtn_Click_1);
            // 
            // employeeTypeUpdatetBtn
            // 
            this.employeeTypeUpdatetBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(191)))), ((int)(((byte)(208)))));
            this.employeeTypeUpdatetBtn.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.employeeTypeUpdatetBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.employeeTypeUpdatetBtn.Location = new System.Drawing.Point(371, 282);
            this.employeeTypeUpdatetBtn.Name = "employeeTypeUpdatetBtn";
            this.employeeTypeUpdatetBtn.Size = new System.Drawing.Size(75, 32);
            this.employeeTypeUpdatetBtn.TabIndex = 107;
            this.employeeTypeUpdatetBtn.Text = "Update";
            this.employeeTypeUpdatetBtn.UseVisualStyleBackColor = false;
            this.employeeTypeUpdatetBtn.Click += new System.EventHandler(this.employeeTypeUpdatetBtn_Click_1);
            // 
            // employeeTypeInsertBtn
            // 
            this.employeeTypeInsertBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(191)))), ((int)(((byte)(208)))));
            this.employeeTypeInsertBtn.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.employeeTypeInsertBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.employeeTypeInsertBtn.Location = new System.Drawing.Point(211, 283);
            this.employeeTypeInsertBtn.Name = "employeeTypeInsertBtn";
            this.employeeTypeInsertBtn.Size = new System.Drawing.Size(75, 32);
            this.employeeTypeInsertBtn.TabIndex = 108;
            this.employeeTypeInsertBtn.Text = "Insert";
            this.employeeTypeInsertBtn.UseVisualStyleBackColor = false;
            this.employeeTypeInsertBtn.Click += new System.EventHandler(this.employeeTypeInsertBtn_Click_1);
            // 
            // empTypeNameTextBox
            // 
            this.empTypeNameTextBox.Location = new System.Drawing.Point(197, 96);
            this.empTypeNameTextBox.Name = "empTypeNameTextBox";
            this.empTypeNameTextBox.Size = new System.Drawing.Size(786, 20);
            this.empTypeNameTextBox.TabIndex = 104;
            this.empTypeNameTextBox.TextChanged += new System.EventHandler(this.empTypeNameTextBox_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.label6.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.label6.Location = new System.Drawing.Point(74, 96);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(92, 13);
            this.label6.TabIndex = 27;
            this.label6.Text = "Emp_type_name";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(191)))), ((int)(((byte)(208)))));
            this.panel1.Controls.Add(this.label6);
            this.panel1.Location = new System.Drawing.Point(-3, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(203, 540);
            this.panel1.TabIndex = 98;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // fileSystemWatcher1
            // 
            this.fileSystemWatcher1.EnableRaisingEvents = true;
            this.fileSystemWatcher1.SynchronizingObject = this;
            this.fileSystemWatcher1.Changed += new System.IO.FileSystemEventHandler(this.fileSystemWatcher1_Changed);
            // 
            // employee_Type
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(981, 530);
            this.Controls.Add(this.employeeTypeLoadInForm);
            this.Controls.Add(this.employeeTypeClearBtn);
            this.Controls.Add(this.employeeTypeDeleteBtn);
            this.Controls.Add(this.employeeTypeUpdatetBtn);
            this.Controls.Add(this.employeeTypeInsertBtn);
            this.Controls.Add(this.empTypeNameTextBox);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Name = "employee_Type";
            this.Load += new System.EventHandler(this.employee_Type_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.employeeTypeLoadInForm)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView employeeTypeLoadInForm;
        private System.Windows.Forms.Button employeeTypeClearBtn;
        private System.Windows.Forms.Button employeeTypeDeleteBtn;
        private System.Windows.Forms.Button employeeTypeUpdatetBtn;
        private System.Windows.Forms.Button employeeTypeInsertBtn;
        private System.Windows.Forms.TextBox empTypeNameTextBox;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel1;
        private System.IO.FileSystemWatcher fileSystemWatcher1;

    }
}