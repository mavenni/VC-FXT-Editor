using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Editor
{
    public partial class About : Form
    {
        public About()
        {
            InitializeComponent();
            
            ttAbout.SetToolTip(lnkLblGithub, "View repository on GitHub — leave a star if you like it!");
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://github.com/mavenni/VC-FXT-Editor",
                UseShellExecute = true
            });
        }
    }
}