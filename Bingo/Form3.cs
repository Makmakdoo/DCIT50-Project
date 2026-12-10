using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bingo
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();

            video.uiMode = "none";
            video.settings.autoStart = true;

            video.URL =
                @"C:\Users\NEW USER\Downloads\Royal_BINGO_Club.mp4";

            video.settings.setMode("loop", true);
        }

        private void axWindowsMediaPlayer1_Enter(object sender, EventArgs e)
        {

        }

        private void play_Click(object sender, EventArgs e)
        {
            Form1 main = new Form1();
            main.Show();
        }

        private void exit_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show("Are you sure you want to Exit?", "Thank you for playing!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }
    }
}
