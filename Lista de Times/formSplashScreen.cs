using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lista_de_Times
{
    public partial class formSplashScreen : Form
    {
        public formSplashScreen()
        {
            InitializeComponent();
        }

        private void timerSplasher_Tick(object sender, EventArgs e)
        {
            if (++pgb.Value == pgb.Maximum)
            {
                timerSplasher.Stop();
                this.Hide();
                formTimes fT = new formTimes();
                fT.Show();
            }
        }

        private void formSplashScreen_Load(object sender, EventArgs e)
        {

        }
    }
}
