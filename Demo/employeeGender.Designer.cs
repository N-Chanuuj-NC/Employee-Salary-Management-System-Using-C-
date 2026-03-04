namespace Demo
{
    partial class employeeGender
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
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.genderNameTextBox = new System.Windows.Forms.TextBox();
            this.employeeGenderLoadInForm = new System.Windows.Forms.DataGridView();
            this.employeeGenderClearBtn = new System.Windows.Forms.Button();
            this.employeeGenderDeleteBtn = new System.Windows.Forms.Button();
            this.employeeGenderUpdatetBtn = new System.Windows.Forms.Button();
            this.employeeGenderInsertBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.employeeGenderLoadInForm)).BeginInit();
            this.SuspendLayout();
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(144, 75);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(74, 13);
            this.label11.TabIndex = 83;
            this.label11.Text = "Gender_name";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(136, 73);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(0, 13);
            this.label10.TabIndex = 82;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(137, 76);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(0, 13);
            this.label8.TabIndex = 81;
            // 
            // genderNameTextBox
            // 
            this.genderNameTextBox.Location = new System.Drawing.Point(349, 72);
            this.genderNameTextBox.Name = "genderNameTextBox";
            this.genderNameTextBox.Size = new System.Drawing.Size(267, 20);
            this.genderNameTextBox.TabIndex = 80;
            // 
            // employeeGenderLoadInForm
            // 
            this.employeeGenderLoadInForm.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.employeeGenderLoadInForm.Location = new System.Drawing.Point(104, 170);
            this.employeeGenderLoadInForm.Name = "employeeGenderLoadInForm";
            this.employeeGenderLoadInForm.Size = new System.Drawing.Size(559, 165);
            this.employeeGenderLoadInForm.TabIndex = 79;
            this.employeeGenderLoadInForm.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.employeeGenderCellClickArgu);
            // 
            // employeeGenderClearBtn
            // 
            this.employeeGenderClearBtn.Location = new System.Drawing.Point(571, 141);
            this.employeeGenderClearBtn.Name = "employeeGenderClearBtn";
            this.employeeGenderClearBtn.Size = new System.Drawing.Size(75, 23);
            this.employeeGenderClearBtn.TabIndex = 71;
            this.employeeGenderClearBtn.Text = "Clear";
            this.employeeGenderClearBtn.UseVisualStyleBackColor = true;
            // 
            // employeeGenderDeleteBtn
            // 
            this.employeeGenderDeleteBtn.Location = new System.Drawing.Point(426, 141);
            this.employeeGenderDeleteBtn.Name = "employeeGenderDeleteBtn";
            this.employeeGenderDeleteBtn.Size = new System.Drawing.Size(75, 23);
            this.employeeGenderDeleteBtn.TabIndex = 72;
            this.employeeGenderDeleteBtn.Text = "Delete";
            this.employeeGenderDeleteBtn.UseVisualStyleBackColor = true;
            this.employeeGenderDeleteBtn.Click += new System.EventHandler(this.employeeGenderDeleteBtn_Click);
            // 
            // employeeGenderUpdatetBtn
            // 
            this.employeeGenderUpdatetBtn.Location = new System.Drawing.Point(253, 141);
            this.employeeGenderUpdatetBtn.Name = "employeeGenderUpdatetBtn";
            this.employeeGenderUpdatetBtn.Size = new System.Drawing.Size(75, 23);
            this.employeeGenderUpdatetBtn.TabIndex = 73;
            this.employeeGenderUpdatetBtn.Text = "Update";
            this.employeeGenderUpdatetBtn.UseVisualStyleBackColor = true;
            this.employeeGenderUpdatetBtn.Click += new System.EventHandler(this.employeeGenderUpdatetBtn_Click);
            // 
            // employeeGenderInsertBtn
            // 
            this.employeeGenderInsertBtn.Location = new System.Drawing.Point(108, 141);
            this.employeeGenderInsertBtn.Name = "employeeGenderInsertBtn";
            this.employeeGenderInsertBtn.Size = new System.Drawing.Size(75, 23);
            this.employeeGenderInsertBtn.TabIndex = 74;
            this.employeeGenderInsertBtn.Text = "Insert";
            this.employeeGenderInsertBtn.UseVisualStyleBackColor = true;
            this.employeeGenderInsertBtn.Click += new System.EventHandler(this.employeeGenderInsertBtn_Click);
            // 
            // employeeGender
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(767, 387);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.genderNameTextBox);
            this.Controls.Add(this.employeeGenderLoadInForm);
            this.Controls.Add(this.employeeGenderClearBtn);
            this.Controls.Add(this.employeeGenderDeleteBtn);
            this.Controls.Add(this.employeeGenderUpdatetBtn);
            this.Controls.Add(this.employeeGenderInsertBtn);
            this.Name = "employeeGender";
            this.Text = "employeeGender";
            this.Load += new System.EventHandler(this.employeeGender_Load);
            ((System.ComponentModel.ISupportInitialize)(this.employeeGenderLoadInForm)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox genderNameTextBox;
        private System.Windows.Forms.DataGridView employeeGenderLoadInForm;
        private System.Windows.Forms.Button employeeGenderClearBtn;
        private System.Windows.Forms.Button employeeGenderDeleteBtn;
        private System.Windows.Forms.Button employeeGenderUpdatetBtn;
        private System.Windows.Forms.Button employeeGenderInsertBtn;
    }
}