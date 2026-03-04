using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace Programme_assignment
{
    internal class sqlCommon
    {

        private static SqlConnection sqlCon = new SqlConnection(@"Data Source=TILANIKA\SQLEXPRESS;Initial Catalog=PROGRAMMING;Integrated Security=True");

        public static Boolean exeFormInsertFunction(string sqlPro)
        {
            Boolean formArgu = false;

            sqlCon.Open();
            SqlCommand sqlCode = new SqlCommand(sqlPro, sqlCon);
            int rowsUpdateStatus = sqlCode.ExecuteNonQuery();
            sqlCon.Close();
            if (rowsUpdateStatus > 0)
            {
                MessageBox.Show("Inserted Successfully");
                formArgu = true;
            }
            else
            {
                MessageBox.Show("Contact With your IT department");
            }


            return formArgu;
        }

        public static void exeFormCodeInGridView(string sqlPro, DataGridView dataLoadInForm)
        {

            SqlDataAdapter sqlData = new SqlDataAdapter(sqlPro, sqlCon);
            DataTable sqlDataTable = new DataTable();
            sqlData.Fill(sqlDataTable);
            dataLoadInForm.DataSource = sqlDataTable;

        }


        public static Boolean exeFormUpdateFunction(string sqlPro)
        {
            Boolean formArgu = false;

            if (MessageBox.Show("Do you want to Update ? ", "Update Conformation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                sqlCon.Open();
                SqlCommand sqlCode = new SqlCommand(sqlPro, sqlCon);
                int rowsUpdateStatus = sqlCode.ExecuteNonQuery();
                sqlCon.Close();
                if (rowsUpdateStatus > 0)
                {
                    MessageBox.Show("Updated Successfully");
                    formArgu = true;
                }
                else
                {
                    MessageBox.Show("Contact With your IT department");
                }
            }

            return formArgu;
        }

        public static Boolean exeFormDeleteFunction(string sqlPro)
        {
            Boolean formArgu = false;
            if (MessageBox.Show("Do you want to Delete ? ", "Delete Conformation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {

                sqlCon.Open();
                SqlCommand sqlCode = new SqlCommand(sqlPro, sqlCon);
                int rowsUpdateStatus = sqlCode.ExecuteNonQuery();
                sqlCon.Close();
                if (rowsUpdateStatus > 0)
                {
                    MessageBox.Show("Deleted Successfully");
                    formArgu = true;
                }
                else
                {
                    MessageBox.Show("Contact With your IT department");
                }
            }

            return formArgu;
        }

        public static Boolean exeFormClearFunction(string sqlPro)
        {
            Boolean formArgu = false;
            if (MessageBox.Show("Do you want to Clear ? ", "Delete Conformation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {

                sqlCon.Open();
                SqlCommand sqlCode = new SqlCommand(sqlPro, sqlCon);
                int rowsUpdateStatus = sqlCode.ExecuteNonQuery();
                sqlCon.Close();
                if (rowsUpdateStatus > 0)
                {
                    MessageBox.Show("Clear Successfully");
                    formArgu = true;
                }
                else
                {
                    MessageBox.Show("Contact With your IT department");
                }
            }

            return formArgu;
        }


        public static void exeFormComboBoxFunction(string sqlPro, ComboBox formComboBox, string tableColoumnId, string tableColoumnName)
        {
            SqlDataAdapter sqlData = new SqlDataAdapter(sqlPro, sqlCon);
            DataTable sqlDataTable = new DataTable();
            sqlData.Fill(sqlDataTable);

            formComboBox.DataSource = sqlDataTable;
            formComboBox.DisplayMember = tableColoumnName;
            formComboBox.ValueMember = tableColoumnId;
        }

        //public static void exeFormRadioFunction(string sqlPro, RadioButton formRadiBtn, string tableColoumnId, string tableColoumnName)
        //{
        //    SqlDataAdapter sqlData = new SqlDataAdapter(sqlPro, sqlCon);
        //    DataTable sqlDataTable = new DataTable();
        //    sqlData.Fill(sqlDataTable);


        //    formRadiBtn.Text();
            
        //}


        //public static void calculation(DateTimePicker timepickerStartDate, DateTimePicker timepickerEndDate,Label labelRange)
        //{
        //    DateTime beginDate = timepickerStartDate.Value.Date;
        //    DateTime endDate = timepickerEndDate.Value.Date;
        //    Label LRange = labelRange.Text;
        //    int dayRange = ((TimeSpan)(endDate - beginDate)).Days;


        //    LRange = dayRange.ToString()
           
        //} 
    }

}
