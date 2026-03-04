namespace Demo
{
    partial class employeeAllowance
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
            this.employeeAllowanceLoadInForm = new System.Windows.Forms.DataGridView();
            this.empNameForAllowanceComboBox = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.employeeAllowanceClearBtn = new System.Windows.Forms.Button();
            this.employeeAllowanceDeleteBtn = new System.Windows.Forms.Button();
            this.employeeAllowanceUpdatetBtn = new System.Windows.Forms.Button();
            this.employeeAllowanceInsertBtn = new System.Windows.Forms.Button();
            this.allowanceAmountTextBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.employeeAllowanceLoadInForm)).BeginInit();
            this.SuspendLayout();
            // 
            // employeeAllowanceLoadInForm
            // 
            this.employeeAllowanceLoadInForm.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.employeeAllowanceLoadInForm.Location = new System.Drawing.Point(146, 231);
            this.employeeAllowanceLoadInForm.Name = "employeeAllowanceLoadInForm";
            this.employeeAllowanceLoadInForm.Size = new System.Drawing.Size(559, 165);
            this.employeeAllowanceLoadInForm.TabIndex = 31;
            this.employeeAllowanceLoadInForm.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.employeeAllowanceCellClickArgu);
            // 
            // empNameForAllowanceComboBox
            // 
            this.empNameForAllowanceComboBox.FormattingEnabled = true;
            this.empNameForAllowanceComboBox.Location = new System.Drawing.Point(383, 141);
            this.empNameForAllowanceComboBox.Name = "empNameForAllowanceComboBox";
            this.empNameForAllowanceComboBox.Size = new System.Drawing.Size(284, 21);
            this.empNameForAllowanceComboBox.TabIndex = 30;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(177, 144);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(62, 13);
            this.label9.TabIndex = 29;
            this.label9.Text = "Emp_Name";
            // 
            // employeeAllowanceClearBtn
            // 
            this.employeeAllowanceClearBtn.Location = new System.Drawing.Point(609, 182);
            this.employeeAllowanceClearBtn.Name = "employeeAllowanceClearBtn";
            this.employeeAllowanceClearBtn.Size = new System.Drawing.Size(75, 23);
            this.employeeAllowanceClearBtn.TabIndex = 25;
            this.employeeAllowanceClearBtn.Text = "Clear";
            this.employeeAllowanceClearBtn.UseVisualStyleBackColor = true;
            // 
            // employeeAllowanceDeleteBtn
            // 
            this.employeeAllowanceDeleteBtn.Location = new System.Drawing.Point(464, 182);
            this.employeeAllowanceDeleteBtn.Name = "employeeAllowanceDeleteBtn";
            this.employeeAllowanceDeleteBtn.Size = new System.Drawing.Size(75, 23);
            this.employeeAllowanceDeleteBtn.TabIndex = 26;
            this.employeeAllowanceDeleteBtn.Text = "Delete";
            this.employeeAllowanceDeleteBtn.UseVisualStyleBackColor = true;
            this.employeeAllowanceDeleteBtn.Click += new System.EventHandler(this.employeeAllowanceDeleteBtn_Click);
            // 
            // employeeAllowanceUpdatetBtn
            // 
            this.employeeAllowanceUpdatetBtn.Location = new System.Drawing.Point(291, 182);
            this.employeeAllowanceUpdatetBtn.Name = "employeeAllowanceUpdatetBtn";
            this.employeeAllowanceUpdatetBtn.Size = new System.Drawing.Size(75, 23);
            this.employeeAllowanceUpdatetBtn.TabIndex = 27;
            this.employeeAllowanceUpdatetBtn.Text = "Update";
            this.employeeAllowanceUpdatetBtn.UseVisualStyleBackColor = true;
            this.employeeAllowanceUpdatetBtn.Click += new System.EventHandler(this.employeeAllowanceUpdatetBtn_Click);
            // 
            // employeeAllowanceInsertBtn
            // 
            this.employeeAllowanceInsertBtn.Location = new System.Drawing.Point(146, 182);
            this.employeeAllowanceInsertBtn.Name = "employeeAllowanceInsertBtn";
            this.employeeAllowanceInsertBtn.Size = new System.Drawing.Size(75, 23);
            this.employeeAllowanceInsertBtn.TabIndex = 28;
            this.employeeAllowanceInsertBtn.Text = "Insert";
            this.employeeAllowanceInsertBtn.UseVisualStyleBackColor = true;
            this.employeeAllowanceInsertBtn.Click += new System.EventHandler(this.employeeAllowanceInsertBtn_Click);
            // 
            // allowanceAmountTextBox
            // 
            this.allowanceAmountTextBox.Location = new System.Drawing.Point(381, 108);
            this.allowanceAmountTextBox.Name = "allowanceAmountTextBox";
            this.allowanceAmountTextBox.Size = new System.Drawing.Size(284, 20);
            this.allowanceAmountTextBox.TabIndex = 24;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(171, 111);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 13);
            this.label4.TabIndex = 23;
            this.label4.Text = "Allowance_amount";
            // 
            // employeeAllowance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(851, 505);
            this.Controls.Add(this.employeeAllowanceLoadInForm);
            this.Controls.Add(this.empNameForAllowanceComboBox);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.employeeAllowanceClearBtn);
            this.Controls.Add(this.employeeAllowanceDeleteBtn);
            this.Controls.Add(this.employeeAllowanceUpdatetBtn);
            this.Controls.Add(this.employeeAllowanceInsertBtn);
            this.Controls.Add(this.allowanceAmountTextBox);
            this.Controls.Add(this.label4);
            this.Name = "employeeAllowance";
            this.Text = "employeeAllowance";
            this.Load += new System.EventHandler(this.employeeAllowance_Load);
            ((System.ComponentModel.ISupportInitialize)(this.employeeAllowanceLoadInForm)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView employeeAllowanceLoadInForm;
        private System.Windows.Forms.ComboBox empNameForAllowanceComboBox;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button employeeAllowanceClearBtn;
        private System.Windows.Forms.Button employeeAllowanceDeleteBtn;
        private System.Windows.Forms.Button employeeAllowanceUpdatetBtn;
        private System.Windows.Forms.Button employeeAllowanceInsertBtn;
        private System.Windows.Forms.TextBox allowanceAmountTextBox;
        private System.Windows.Forms.Label label4;
    }
}