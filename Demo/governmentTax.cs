using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Data.SqlClient;
using Programme_assignment;

using tableForignKeys;


namespace Demo
{
    public partial class governmentTax : UserControl
    {
        private static SqlConnection sqlCon = new SqlConnection(@"Data Source=TILANIKA\SQLEXPRESS;Initial Catalog=PROGRAMMING;Integrated Security=True");
        private string governmentTaxId = " ";
        public governmentTax()
        {
            InitializeComponent();
        }

        private void governmentTaxSelectQueary()
        {
            string sqlPro = (@"Select Tax_id,Tax_name,Tax_percentage from Government_TAX ");

            sqlCommon.exeFormCodeInGridView(sqlPro, governmentTaxLoadInForm);

        }

        private void governmentTax_Load(object sender, EventArgs e)
        {
            //ForignKey.salaryFK(salaryForGovernmentTaxComboBox);
            governmentTaxSelectQueary();
        }

        private void governmentTaxCellClickArgu(object sender, DataGridViewCellEventArgs e)
        {
            int governmentTaxRowindex = e.RowIndex;
            governmentTaxId = governmentTaxLoadInForm.Rows[governmentTaxRowindex].Cells[0].Value.ToString();
            taxNameTextBox.Text = governmentTaxLoadInForm.Rows[governmentTaxRowindex].Cells[1].Value.ToString();
            taxPercentageTextBox.Text= governmentTaxLoadInForm.Rows[governmentTaxRowindex].Cells[2].Value.ToString();
            //salaryForGovernmentTaxComboBox.SelectedValue = governmentTaxLoadInForm.Rows[governmentTaxRowindex].Cells[3].Value.ToString();
        }

       

       

        private void salaryForGovernmentTaxComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        

        private void governmentTaxInsertBtn_Click_1(object sender, EventArgs e)
        {
            string sqlPro = (@"INSERT INTO Government_TAX(Tax_name,Tax_percentage) VALUES('" + taxNameTextBox.Text + "','" + taxPercentageTextBox.Text + "')");//,'" + salaryForGovernmentTaxComboBox.SelectedValue + "'

            if (sqlCommon.exeFormInsertFunction(sqlPro))
            {
                governmentTaxSelectQueary();
            }
        }

        private void governmentTaxUpdatetBtn_Click_1(object sender, EventArgs e)
        {
            string sqlPro = (@"UPDATE Government_TAX SET Tax_name='" + taxNameTextBox.Text + "',Tax_percentage='" + taxPercentageTextBox.Text + "' WHERE Tax_id='" + governmentTaxId + "';");//',Salary_id_fk ='" + salaryForGovernmentTaxComboBox.SelectedValue + "'

            if (sqlCommon.exeFormUpdateFunction(sqlPro))
            {
                governmentTaxSelectQueary();
            } 
        }

        private void governmentTaxDeleteBtn_Click_1(object sender, EventArgs e)
        {
            string sqlPro = (@" DELETE FROM Government_TAX WHERE Tax_id='" + governmentTaxId + "'");

            if (sqlCommon.exeFormDeleteFunction(sqlPro))
            {
                governmentTaxSelectQueary();
            }
        }

    }
}
