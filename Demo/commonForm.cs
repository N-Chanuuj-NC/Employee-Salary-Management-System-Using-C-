using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Demmform
{
    class CommonForm
    {
        //application close btn click
        public static void AppCloseBtnFunction()
        {
            Application.Exit();
        }
        // Form Close btn click
        public static void FormCloseBtnFunction(Form formName)
        {
            formName.Close();
        }
        //application Minimize Btn fun
        public static void AppsMininizeFunction(Form formName)
        {
            formName.WindowState = FormWindowState.Maximized;
        }
        //application new form open Btn without close Current form
        public static void AppsNewFormOpenBtnWithoutCurrentformCloseFunction(Form formName)
        {
            formName.Show();
        }
        //application new form OPen Btn WITH Close Current Form
        public static void AppsNewFormOpenBtn_WITH_CurrentformCloseFunction(Form formName, Form CurrentForm)
        {
            formName.Show();
            CurrentForm.Hide();
        }
        //Display form inside Panel
        public static void AppsFormLOadInside_Panel(Form formName, Panel panelName)
        {
            // Clear Constrols first
            panelName.Controls.Clear();

            //Add Controls
            formName.TopLevel = false;
            formName.AutoScroll = true;
            panelName.Controls.Add(formName);
            formName.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            formName.Dock = DockStyle.Fill;
            formName.Show();

        }
    }
}
