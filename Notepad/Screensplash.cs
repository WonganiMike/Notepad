using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Notepad
{
    public partial class Screensplash : Form
    {
        public Screensplash()
        {
            InitializeComponent();
        }

        private void Screensplash_Load(object sender, EventArgs e)
        {
            this.ControlBox = false;
            tmrScreensplash.Enabled = true;
            tmrScreensplash.Start();
        }

        int start = 0;

        private void tmrScreensplash_Tick(object sender, EventArgs e)
        {
            start += 1;
            pbScreensplash.Value = start;

            if (pbScreensplash.Value == 100)
            {
                Dashboard dashObj = new Dashboard();
                dashObj.Show();
                this.Hide();
                tmrScreensplash.Stop();
                tmrScreensplash.Enabled = false;
            }
        }
    }
}
