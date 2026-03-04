using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Demo
{
    public partial class introForPayRollSystem : Form
    {
        public introForPayRollSystem()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        int startPoint = 0;
        private void infoTimer_Tick(object sender, EventArgs e)
        {
            startPoint += 1;
            infoProgressBar.Value = startPoint;
            if(infoProgressBar.Value == 100)
            {
                infoProgressBar.Value = 0;
                infoTimer.Stop();
                this.Hide();
                loginPageForPayRollSystem login = new loginPageForPayRollSystem();
                login.Show();

            }
        }

        private void introForPayRollSystem_Load(object sender, EventArgs e)
        {
            infoTimer.Start();
        }

        
    }
}
