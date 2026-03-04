namespace Demo
{
    partial class employeeMobile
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(employeeMobile));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label12 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.employeeMobileLoadInForm = new System.Windows.Forms.DataGridView();
            this.empNameForEmpMobileNoComboBox = new System.Windows.Forms.ComboBox();
            this.employeeMobileClearBtn = new System.Windows.Forms.Button();
            this.employeeMobileDeleteBtn = new System.Windows.Forms.Button();
            this.employeeMobileUpdatetBtn = new System.Windows.Forms.Button();
            this.employeeMobileInsertBtn = new System.Windows.Forms.Button();
            this.empMobileNoTextBox = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.employeeMobileLoadInForm)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(191)))), ((int)(((byte)(208)))));
            this.panel1.Controls.Add(this.label12);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Location = new System.Drawing.Point(1, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(203, 540);
            this.panel1.TabIndex = 132;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.label12.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.label12.Location = new System.Drawing.Point(76, 93);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(65, 13);
            this.label12.TabIndex = 27;
            this.label12.Text = "Emp_Name";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.label6.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(120)))), ((int)(((byte)(165)))));
            this.label6.Location = new System.Drawing.Point(76, 66);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(90, 13);
            this.label6.TabIndex = 27;
            this.label6.Text = "Emp_mobile_no";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(339, 333);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(0, 13);
            this.label8.TabIndex = 136;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(340, 336);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(0, 13);
            this.label11.TabIndex = 135;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(1201, -217);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(62, 13);
            this.label7.TabIndex = 129;
            this.label7.Text = "Emp_Name";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(207)))), ((int)(((byte)(214)))));
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(201, -1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(781, 539);
            this.pictureBox1.TabIndex = 130;
            this.pictureBox1.TabStop = false;
            // 
            // employeeMobileLoadInForm
            // 
            this.employeeMobileLoadInForm.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(191)))), ((int)(((byte)(208)))));
            this.employeeMobileLoadInForm.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.employeeMobileLoadInForm.Location = new System.Drawing.Point(201, 352);
            this.employeeMobileLoadInForm.Name = "employeeMobileLoadInForm";
            this.employeeMobileLoadInForm.Size = new System.Drawing.Size(781, 174);
            this.employeeMobileLoadInForm.TabIndex = 145;
            this.employeeMobileLoadInForm.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.employeeMobileCellClickArgu);
            // 
            // empNameForEmpMobileNoComboBox
            // 
            this.empNameForEmpMobileNoComboBox.FormattingEnabled = true;
            this.empNameForEmpMobileNoComboBox.Location = new System.Drawing.Point(201, 94);
            this.empNameForEmpMobileNoComboBox.Name = "empNameForEmpMobileNoComboBox";
            this.empNameForEmpMobileNoComboBox.Size = new System.Drawing.Size(758, 21);
            this.empNameForEmpMobileNoComboBox.TabIndex = 144;
            // 
            // employeeMobileClearBtn
            // 
            this.employeeMobileClearBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.employeeMobileClearBtn.Location = new System.Drawing.Point(678, 263);
            this.employeeMobileClearBtn.Name = "employeeMobileClearBtn";
            this.employeeMobileClearBtn.Size = new System.Drawing.Size(75, 32);
            this.employeeMobileClearBtn.TabIndex = 139;
            this.employeeMobileClearBtn.Text = "Clear";
            this.employeeMobileClearBtn.UseVisualStyleBackColor = false;
            // 
            // employeeMobileDeleteBtn
            // 
            this.employeeMobileDeleteBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.employeeMobileDeleteBtn.Location = new System.Drawing.Point(533, 263);
            this.employeeMobileDeleteBtn.Name = "employeeMobileDeleteBtn";
            this.employeeMobileDeleteBtn.Size = new System.Drawing.Size(75, 32);
            this.employeeMobileDeleteBtn.TabIndex = 140;
            this.employeeMobileDeleteBtn.Text = "Delete";
            this.employeeMobileDeleteBtn.UseVisualStyleBackColor = false;
            this.employeeMobileDeleteBtn.Click += new System.EventHandler(this.employeeMobileDeleteBtn_Click_1);
            // 
            // employeeMobileUpdatetBtn
            // 
            this.employeeMobileUpdatetBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.employeeMobileUpdatetBtn.Location = new System.Drawing.Point(360, 263);
            this.employeeMobileUpdatetBtn.Name = "employeeMobileUpdatetBtn";
            this.employeeMobileUpdatetBtn.Size = new System.Drawing.Size(75, 32);
            this.employeeMobileUpdatetBtn.TabIndex = 141;
            this.employeeMobileUpdatetBtn.Text = "Update";
            this.employeeMobileUpdatetBtn.UseVisualStyleBackColor = false;
            this.employeeMobileUpdatetBtn.Click += new System.EventHandler(this.employeeMobileUpdatetBtn_Click_1);
            // 
            // employeeMobileInsertBtn
            // 
            this.employeeMobileInsertBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(198)))), ((int)(((byte)(213)))));
            this.employeeMobileInsertBtn.Location = new System.Drawing.Point(215, 263);
            this.employeeMobileInsertBtn.Name = "employeeMobileInsertBtn";
            this.employeeMobileInsertBtn.Size = new System.Drawing.Size(75, 32);
            this.employeeMobileInsertBtn.TabIndex = 142;
            this.employeeMobileInsertBtn.Text = "Insert";
            this.employeeMobileInsertBtn.UseVisualStyleBackColor = false;
            this.employeeMobileInsertBtn.Click += new System.EventHandler(this.employeeMobileInsertBtn_Click_1);
            // 
            // empMobileNoTextBox
            // 
            this.empMobileNoTextBox.Location = new System.Drawing.Point(201, 67);
            this.empMobileNoTextBox.Name = "empMobileNoTextBox";
            this.empMobileNoTextBox.Size = new System.Drawing.Size(758, 20);
            this.empMobileNoTextBox.TabIndex = 138;
            // 
            // employeeMobile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(981, 530);
            this.Controls.Add(this.employeeMobileLoadInForm);
            this.Controls.Add(this.empNameForEmpMobileNoComboBox);
            this.Controls.Add(this.employeeMobileClearBtn);
            this.Controls.Add(this.employeeMobileDeleteBtn);
            this.Controls.Add(this.employeeMobileUpdatetBtn);
            this.Controls.Add(this.employeeMobileInsertBtn);
            this.Controls.Add(this.empMobileNoTextBox);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.pictureBox1);
            this.Name = "employeeMobile";
            this.Text = "employeeMobile";
            this.Load += new System.EventHandler(this.employeeMobile_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.employeeMobileLoadInForm)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DataGridView employeeMobileLoadInForm;
        private System.Windows.Forms.ComboBox empNameForEmpMobileNoComboBox;
        private System.Windows.Forms.Button employeeMobileClearBtn;
        private System.Windows.Forms.Button employeeMobileDeleteBtn;
        private System.Windows.Forms.Button employeeMobileUpdatetBtn;
        private System.Windows.Forms.Button employeeMobileInsertBtn;
        private System.Windows.Forms.TextBox empMobileNoTextBox;

    }
}